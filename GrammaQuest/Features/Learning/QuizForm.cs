using System.Text;
using GrammaQuest.Domain;
using GrammaQuest.Domain.Questions;
using GrammaQuest.Services;

namespace GrammaQuest.Features.Learning;

// Layar kuis per materi. Form hanya menerima input dan menampilkan hasil (K7);
// pemeriksaan jawaban dan perhitungan skor dilakukan kelas logika (Question, Quiz, QuizManager).
public class QuizForm : Form
{
    private const double PassingRatio = 0.7; // sesuai tujuan belajar: minimal 70%

    private readonly LearningMaterial material;
    private readonly Quiz quiz;
    private readonly QuizManager quizManager;

    private readonly Dictionary<string, string?> answers = new();
    private int currentIndex;
    private int runningScore;
    private bool answered;

    // Tampilan soal
    private readonly TableLayoutPanel viewQuestion = new();
    private readonly Label lblHeader = new();
    private readonly Label lblScore = new();
    private readonly Label lblQuestion = new();
    private readonly TableLayoutPanel pnlOptions = new();
    private readonly Label lblFeedback = new();
    private readonly Button btnNext = new();

    // Tampilan hasil
    private readonly TableLayoutPanel viewResult = new();
    private readonly Label lblResultTitle = new();
    private readonly Label lblResultScore = new();
    private readonly TextBox txtReview = new();
    private readonly Button btnRetry = new();
    private readonly Button btnClose = new();

    public QuizForm(LearningMaterial material, QuizManager quizManager)
    {
        this.material = material ?? throw new ArgumentNullException(nameof(material));
        this.quizManager = quizManager ?? throw new ArgumentNullException(nameof(quizManager));
        quiz = material.Quiz ?? throw new InvalidOperationException("Materi ini belum memiliki kuis.");

        BuildLayout();

        btnNext.Click += OnNextClick;
        btnRetry.Click += OnRetryClick;
        btnClose.Click += (_, _) => Close();

        ShowQuestion();
    }

    private void BuildLayout()
    {
        Text = $"GrammaQuest - Kuis {material.Title}";
        ClientSize = new Size(1100, 650);
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 14F);

        BuildQuestionView();
        BuildResultView();

        Controls.Add(viewQuestion);
        Controls.Add(viewResult);
        viewResult.Visible = false;
    }

    private void BuildQuestionView()
    {
        viewQuestion.Dock = DockStyle.Fill;
        viewQuestion.ColumnCount = 1;
        viewQuestion.RowCount = 5;
        viewQuestion.Padding = new Padding(24);
        viewQuestion.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // header
        viewQuestion.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // teks soal
        viewQuestion.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // pilihan jawaban
        viewQuestion.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // umpan balik
        viewQuestion.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // tombol lanjut

        // Header: judul materi + nomor soal (kiri), skor sementara (kanan)
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            AutoSize = true,
            BackColor = Color.AliceBlue,
            Padding = new Padding(8)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));

        lblHeader.AutoSize = true;
        lblHeader.Dock = DockStyle.Fill;
        lblScore.AutoSize = true;
        lblScore.Dock = DockStyle.Fill;
        lblScore.TextAlign = ContentAlignment.MiddleRight;
        header.Controls.Add(lblHeader, 0, 0);
        header.Controls.Add(lblScore, 1, 0);

        // Teks soal (dibungkus otomatis mengikuti lebar form)
        lblQuestion.AutoSize = true;
        lblQuestion.Dock = DockStyle.Fill;
        lblQuestion.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblQuestion.Padding = new Padding(0, 24, 0, 24);
        viewQuestion.SizeChanged += (_, _) =>
            lblQuestion.MaximumSize = new Size(
                Math.Max(200, viewQuestion.ClientSize.Width - viewQuestion.Padding.Horizontal), 0);

        // Pilihan jawaban
        pnlOptions.Dock = DockStyle.Fill;
        pnlOptions.ColumnCount = 1;
        pnlOptions.AutoSize = true;

        // Umpan balik edukatif
        lblFeedback.AutoSize = false;
        lblFeedback.Dock = DockStyle.Fill;
        lblFeedback.Padding = new Padding(12);
        lblFeedback.Margin = new Padding(0, 12, 0, 12);

        // Tombol lanjut
        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true
        };
        btnNext.AutoSize = true;
        btnNext.Visible = false;
        buttons.Controls.Add(btnNext);

        viewQuestion.Controls.Add(header, 0, 0);
        viewQuestion.Controls.Add(lblQuestion, 0, 1);
        viewQuestion.Controls.Add(pnlOptions, 0, 2);
        viewQuestion.Controls.Add(lblFeedback, 0, 3);
        viewQuestion.Controls.Add(buttons, 0, 4);
    }

    private void BuildResultView()
    {
        viewResult.Dock = DockStyle.Fill;
        viewResult.ColumnCount = 1;
        viewResult.RowCount = 4;
        viewResult.Padding = new Padding(24);
        viewResult.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // judul
        viewResult.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // skor
        viewResult.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // evaluasi jawaban
        viewResult.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // tombol

        lblResultTitle.AutoSize = true;
        lblResultTitle.Dock = DockStyle.Fill;
        lblResultTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblResultTitle.Padding = new Padding(0, 0, 0, 12);

        lblResultScore.AutoSize = true;
        lblResultScore.Dock = DockStyle.Fill;
        lblResultScore.BackColor = Color.Honeydew;
        lblResultScore.Padding = new Padding(12);
        lblResultScore.Margin = new Padding(0, 0, 0, 12);

        txtReview.Multiline = true;
        txtReview.ReadOnly = true;
        txtReview.ScrollBars = ScrollBars.Vertical;
        txtReview.Dock = DockStyle.Fill;
        txtReview.BackColor = Color.White;

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            Padding = new Padding(0, 12, 0, 0)
        };
        btnClose.Text = "Kembali ke Materi ▶";
        btnClose.AutoSize = true;
        btnRetry.Text = "◀ Ulangi Kuis";
        btnRetry.AutoSize = true;
        buttons.Controls.Add(btnClose);
        buttons.Controls.Add(btnRetry);

        viewResult.Controls.Add(lblResultTitle, 0, 0);
        viewResult.Controls.Add(lblResultScore, 0, 1);
        viewResult.Controls.Add(txtReview, 0, 2);
        viewResult.Controls.Add(buttons, 0, 3);
    }

    private void ShowQuestion()
    {
        Question q = quiz.Questions[currentIndex];

        answered = false;
        lblHeader.Text = $"{material.Title}  |  Soal {currentIndex + 1} dari {quiz.TotalQuestions}";
        lblScore.Text = $"Skor: {runningScore}";
        lblQuestion.Text = q.QuestionText;
        lblFeedback.Text = "";
        lblFeedback.BackColor = SystemColors.Control;
        btnNext.Visible = false;

        BuildOptions(q);
    }

    private void BuildOptions(Question q)
    {
        pnlOptions.SuspendLayout();

        foreach (Control old in pnlOptions.Controls.Cast<Control>().ToList())
        {
            pnlOptions.Controls.Remove(old);
            old.Dispose();
        }
        pnlOptions.RowStyles.Clear();

        // Pilihan ditentukan dari jenis soal (polimorfisme: Question punya dua turunan)
        List<(string Text, string Answer)> choices = q switch
        {
            MultipleChoiceQuestion mc => mc.Options
                .Select((o, i) => ($"{(char)('A' + i)}. {o}", o))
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
        if (answered) return;
        if (sender is not Button clicked || clicked.Tag is not string answer) return;

        answered = true;

        Question q = quiz.Questions[currentIndex];
        answers[q.Id] = answer;

        bool isCorrect = q.CheckAnswer(answer);
        if (isCorrect) runningScore += q.Points;

        // Tandai jawaban benar (hijau) dan jawaban yang salah dipilih (merah)
        foreach (Button b in pnlOptions.Controls.OfType<Button>())
        {
            if (q.CheckAnswer(b.Tag as string))
                b.BackColor = Color.LightGreen;
            else if (b == clicked)
                b.BackColor = Color.LightCoral;
        }

        // Umpan balik edukatif, bukan hanya benar atau salah
        lblFeedback.Text = isCorrect
            ? $"Benar!\n{q.GetExplanation()}"
            : $"Kurang tepat. Jawaban yang benar: {q.GetCorrectAnswer()}\n{q.GetExplanation()}";
        lblFeedback.BackColor = isCorrect ? Color.Honeydew : Color.MistyRose;

        lblScore.Text = $"Skor: {runningScore}";
        btnNext.Text = currentIndex == quiz.TotalQuestions - 1 ? "Lihat Hasil ▶" : "Lanjut ▶";
        btnNext.Visible = true;
    }

    private void OnNextClick(object? sender, EventArgs e)
    {
        if (currentIndex < quiz.TotalQuestions - 1)
        {
            currentIndex++;
            ShowQuestion();
        }
        else
        {
            FinishQuiz();
        }
    }

    private void FinishQuiz()
    {
        // Skor resmi dihitung kelas logika; event QuizCompleted dipicu di dalam QuizManager
        QuizResult result = quizManager.CompleteQuiz(quiz, answers);

        int passingScore = (int)Math.Ceiling(quiz.MaximumScore * PassingRatio);
        bool passed = result.EarnedScore >= passingScore;

        if (passed) material.MarkCompleted();

        lblResultTitle.Text = passed
            ? $"Kuis {material.Title} selesai!"
            : $"Kuis {material.Title} belum lulus";
        lblResultScore.Text =
            $"Skor akhir: {result.EarnedScore} / {quiz.MaximumScore}  |  Batas lulus: {passingScore}";
        lblResultScore.BackColor = passed ? Color.Honeydew : Color.MistyRose;
        txtReview.Text = BuildReview();

        viewQuestion.Visible = false;
        viewResult.Visible = true;
    }

    // Evaluasi: soal yang salah beserta jawaban pengguna, jawaban benar, dan penjelasannya
    private string BuildReview()
    {
        var sb = new StringBuilder();
        int number = 0;
        int wrongCount = 0;

        foreach (Question q in quiz.Questions)
        {
            number++;
            answers.TryGetValue(q.Id, out string? userAnswer);
            if (q.CheckAnswer(userAnswer)) continue;

            wrongCount++;
            sb.AppendLine($"{number}. {q.QuestionText}");
            sb.AppendLine($"   Jawabanmu: {userAnswer ?? "-"}");
            sb.AppendLine($"   Jawaban benar: {q.GetCorrectAnswer()}");
            sb.AppendLine($"   {q.GetExplanation()}");
            sb.AppendLine();
        }

        if (wrongCount == 0)
            return "Semua jawabanmu benar. Kerja bagus!";

        return $"Evaluasi jawaban ({wrongCount} soal perlu diperbaiki):{Environment.NewLine}{Environment.NewLine}{sb}";
    }

    private void OnRetryClick(object? sender, EventArgs e)
    {
        answers.Clear();
        currentIndex = 0;
        runningScore = 0;

        viewResult.Visible = false;
        viewQuestion.Visible = true;
        ShowQuestion();
    }
}