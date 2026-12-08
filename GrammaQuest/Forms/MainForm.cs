using GrammaQuest.Features.Challenge;
using GrammaQuest.Features.Learning;
using GrammaQuest.Services;

namespace GrammaQuest.Forms;

public partial class MainForm : Form
{
    private readonly ProgressManager _progressManager;
    private readonly QuizManager _quizManager;

    public MainForm(ProgressManager progressManager, QuizManager? quizManager = null)
    {
        _progressManager = progressManager ?? throw new ArgumentNullException(nameof(progressManager));
        _quizManager = quizManager ?? new QuizManager(new ScoreManager());

        _progressManager.SubscribeToQuizManager(_quizManager);

        InitializeComponent();
        LoadInitialProgress();
    }

    private void LoadInitialProgress()
    {
        try
        {
            _progressManager.LoadProgress();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to load progress: {ex.Message}\nStarting with fresh progress.",
                "Progress Warning",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        RefreshUIState();
    }

    public void RefreshUIState()
    {
        bool unlocked = _progressManager.IsChallengeModeUnlocked;
        btnChallengeMode.Enabled = unlocked;
        btnChallengeMode.Text = unlocked ? "Challenge Mode" : "Challenge Mode (Locked)";
        btnChallengeMode.BackColor = unlocked
            ? Color.FromArgb(217, 234, 211)
            : Color.FromArgb(217, 217, 217);
        lblProgressStatus.Text = _progressManager.GetProgressSummary();
    }

    private void btnLearningMode_Click(object? sender, EventArgs e)
    {
        try
        {
            List<LearningMaterial> materials = LearningForm.LoadMaterials();

            foreach (LearningMaterial material in materials)
            {
                string materialKey = material.Quiz?.Id ?? material.Title;
                if (_progressManager.IsMaterialCompleted(materialKey))
                {
                    material.MarkCompleted();
                }
            }

            using var learningForm = new LearningForm(materials, _quizManager);
            learningForm.ShowDialog(this);

            RefreshUIState();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Unable to open Learning Mode: {ex.Message}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnChallengeMode_Click(object? sender, EventArgs e)
    {
        try
        {
            IReadOnlyList<GameLevel> levels = ChallengeContentLoader.LoadFromFile();
            var levelManager = new LevelManager(levels, _quizManager, _progressManager);

            using var gameForm = new GameForm(levelManager, _progressManager);
            gameForm.ShowDialog(this);

            RefreshUIState();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Unable to open Challenge Mode: {ex.Message}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnHowToPlay_Click(object? sender, EventArgs e)
    {
        string instructions =
            "How to Play GrammaQuest:\n\n" +
            "1. Open Learning Mode and study all 4 grammar topics.\n" +
            "2. Pass the quiz for each topic (minimum 70% score) to mark it as completed.\n" +
            "3. Complete all 4 topics to unlock Challenge Mode.\n" +
            "4. In Challenge Mode, clear Easy, Normal, and Hard levels sequentially to unlock the next level.";

        MessageBox.Show(instructions, "How to Play", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnExit_Click(object? sender, EventArgs e)
    {
        Close();
    }
}