using System.Text;
using GrammaQuest.Domain.Questions;
using GrammaQuest.Services;

namespace GrammaQuest.Features.Challenge;

public partial class GameForm : Form
{
    private readonly LevelManager _levelManager;
    private readonly ProgressManager _progressManager;

    private readonly Dictionary<string, string?> _answers = new();
    private GameLevel? _currentLevel;
    private int _currentQuestionIndex;
    private int _runningScore;
    private bool _answered;

    public GameForm(LevelManager levelManager, ProgressManager progressManager)
    {
        _levelManager = levelManager ?? throw new ArgumentNullException(nameof(levelManager));
        _progressManager = progressManager ?? throw new ArgumentNullException(nameof(progressManager));

        InitializeComponent();
        ShowLevelSelection();
    }

    private void ShowLevelSelection()
    {
        _levelManager.SyncWithProgress();

        pnlGameplay.Visible = false;
        pnlResult.Visible = false;
        pnlLevelSelect.Visible = true;

        flpLevelButtons.SuspendLayout();
        foreach (Control old in flpLevelButtons.Controls.Cast<Control>().ToList())
        {
            flpLevelButtons.Controls.Remove(old);
            old.Dispose();
        }

        foreach (GameLevel level in _levelManager.Levels)
        {
            int highScore = _progressManager.GetLevelHighScore(level.Name);
            string statusText = level.IsUnlocked ? "Terbuka" : "Terkunci";

            var btn = new Button
            {
                Size = new Size(310, 165),
                Margin = new Padding(0, 0, 20, 20),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Enabled = level.IsUnlocked,
                BackColor = level.IsUnlocked
                    ? Color.FromArgb(217, 234, 211)
                    : Color.FromArgb(225, 225, 225),
                Text =
                    $"{level.Name} ({statusText})\n\n" +
                    $"Batas lulus: {level.PassingScore}/{level.Questions.Count}\n" +
                    $"Skor tertinggi: {highScore} poin",
                Tag = level
            };
            btn.Click += (_, _) => StartLevel(level);
            flpLevelButtons.Controls.Add(btn);
        }

        flpLevelButtons.ResumeLayout();
    }

    private void StartLevel(GameLevel level)
    {
        try
        {
            level.StartLevel();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "Level Terkunci", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _currentLevel = level;
        _answers.Clear();
        _currentQuestionIndex = 0;
        _runningScore = 0;

        pnlLevelSelect.Visible = false;
        pnlResult.Visible = false;
        pnlGameplay.Visible = true;

        DisplayCurrentQuestion();
    }

    private void DisplayCurrentQuestion()
    {
        if (_currentLevel is null) return;

        Question question = _currentLevel.Questions[_currentQuestionIndex];
        _answered = false;

        lblLevelHeader.Text = $"Level {_currentLevel.Name}  |  Soal {_currentQuestionIndex + 1} dari {_currentLevel.Questions.Count}";
        lblScore.Text = $"Skor: {_runningScore}";
        lblQuestionText.Text = question.QuestionText;
        lblFeedback.Text = string.Empty;
        lblFeedback.BackColor = SystemColors.Control;
        btnNext.Visible = false;

        BuildOptionControls(question);
    }

    private void BuildOptionControls(Question question)
    {
        pnlOptions.SuspendLayout();

        foreach (Control old in pnlOptions.Controls.Cast<Control>().ToList())
        {
            pnlOptions.Controls.Remove(old);
            old.Dispose();
        }
        pnlOptions.RowStyles.Clear();

        List<(string Text, string Answer)> choices = question switch
        {
            MultipleChoiceQuestion mc => mc.Options
                .Select((option, index) => ($"{(char)('A' + index)}. {option}", option))
                .ToList(),
            TrueFalseQuestion => new List<(string, string)>
            {
                ("True (Benar)", "True"),
                ("False (Salah)", "False")
            },
            _ => new List<(string, string)>()
        };

        int row = 0;
        foreach (var (text, answer) in choices)
        {
            var btn = new Button
            {
                Text = text,
                Tag = answer,
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowOnly,
                MinimumSize = new Size(0, 52),
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 0, 0, 8)
            };
            btn.Click += OnOptionClick;

            pnlOptions.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            pnlOptions.Controls.Add(btn, 0, row);
            row++;
        }
        pnlOptions.RowCount = row;

        pnlOptions.ResumeLayout();
    }

    private void OnOptionClick(object? sender, EventArgs e)
    {
        if (_currentLevel is null || _answered) return;
        if (sender is not Button clicked || clicked.Tag is not string answer) return;

        _answered = true;

        Question question = _currentLevel.Questions[_currentQuestionIndex];
        _answers[question.Id] = answer;

        bool isCorrect = question.CheckAnswer(answer);
        if (isCorrect)
        {
            _runningScore += question.Points;
        }

        foreach (Button b in pnlOptions.Controls.OfType<Button>())
        {
            if (question.CheckAnswer(b.Tag as string))
                b.BackColor = Color.LightGreen;
            else if (b == clicked)
                b.BackColor = Color.LightCoral;
        }

        lblFeedback.Text = isCorrect
            ? $"Benar!\n{question.GetExplanation()}"
            : $"Kurang tepat. Jawaban yang benar: {question.GetCorrectAnswer()}\n{question.GetExplanation()}";
        lblFeedback.BackColor = isCorrect ? Color.Honeydew : Color.MistyRose;

        lblScore.Text = $"Skor: {_runningScore}";
        btnNext.Text = _currentQuestionIndex == _currentLevel.Questions.Count - 1 ? "Lihat Hasil ▶" : "Lanjut ▶";
        btnNext.Visible = true;
    }

    private void OnNextClick(object? sender, EventArgs e)
    {
        if (_currentLevel is null) return;

        if (_currentQuestionIndex < _currentLevel.Questions.Count - 1)
        {
            _currentQuestionIndex++;
            DisplayCurrentQuestion();
        }
        else
        {
            FinishLevel();
        }
    }

    private void FinishLevel()
    {
        if (_currentLevel is null) return;

        LevelCompletionResult completion = _levelManager.CompleteLevel(_currentLevel, _answers);

        lblResultTitle.Text = completion.Passed
            ? $"Level {completion.LevelName} selesai!"
            : $"Level {completion.LevelName} belum lulus";

        string unlockMessage = completion.UnlockedNextLevel is not null
            ? $"  |  Level {completion.UnlockedNextLevel} terbuka!"
            : string.Empty;

        lblResultSummary.Text =
            $"Skor akhir: {completion.QuizResult.EarnedScore} / {completion.QuizResult.MaximumScore}  |  " +
            $"Batas lulus: {_currentLevel.PassingScore}  |  " +
            $"Reward: {completion.RewardScore} poin{unlockMessage}";
        lblResultSummary.BackColor = completion.Passed ? Color.Honeydew : Color.MistyRose;

        txtReview.Text = BuildMistakeReview(completion);

        GameLevel? nextLevel = _levelManager.GetNextLevel(_currentLevel);
        btnNextLevel.Visible = nextLevel is not null && nextLevel.IsUnlocked;

        pnlGameplay.Visible = false;
        pnlLevelSelect.Visible = false;
        pnlResult.Visible = true;
    }

    private static string BuildMistakeReview(LevelCompletionResult completion)
    {
        var sb = new StringBuilder();
        int number = 0;
        int wrongCount = 0;

        foreach (var detail in completion.QuizResult.Details)
        {
            number++;
            if (detail.IsCorrect) continue;

            wrongCount++;
            sb.AppendLine($"{number}. {detail.QuestionText}");
            sb.AppendLine($"   Jawabanmu: {(string.IsNullOrEmpty(detail.UserAnswer) ? "-" : detail.UserAnswer)}");
            sb.AppendLine($"   Jawaban benar: {detail.CorrectAnswer}");
            sb.AppendLine($"   {detail.Explanation}");
            sb.AppendLine();
        }

        if (wrongCount == 0)
        {
            return "Semua jawabanmu benar. Kerja bagus!";
        }

        return $"Evaluasi jawaban ({wrongCount} soal perlu diperbaiki):{Environment.NewLine}{Environment.NewLine}{sb}";
    }

    private void btnRetryLevel_Click(object? sender, EventArgs e)
    {
        if (_currentLevel is not null)
        {
            StartLevel(_currentLevel);
        }
    }

    private void btnNextLevel_Click(object? sender, EventArgs e)
    {
        if (_currentLevel is null) return;

        GameLevel? nextLevel = _levelManager.GetNextLevel(_currentLevel);
        if (nextLevel is not null && nextLevel.IsUnlocked)
        {
            StartLevel(nextLevel);
        }
    }

    private void btnBackToLevels_Click(object? sender, EventArgs e)
    {
        ShowLevelSelection();
    }
}
