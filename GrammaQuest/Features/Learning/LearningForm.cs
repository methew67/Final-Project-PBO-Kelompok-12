using GrammaQuest.Services;

namespace GrammaQuest.Features.Learning;

public class LearningForm : Form
{
    private readonly List<LearningMaterial> materials;
    private readonly QuizManager quizManager;

    private readonly ListBox lstTopics = new();
    private readonly Label lblTitle = new();
    private readonly Label lblDescription = new();
    private readonly Label lblPattern = new();
    private readonly Label lblExamples = new();
    private readonly Button btnStartQuiz = new();
    private readonly Button btnBack = new();

    // Form hanya memberi tahu "user mau kuis materi ini"; logika kuis ada di kelas logika (K7)
    public event EventHandler<LearningMaterial>? QuizRequested;

    // Dipakai untuk tes mandiri. MainForm sebaiknya memakai constructor di bawah
    // supaya QuizManager yang sama dipakai bersama ProgressManager (event QuizCompleted).
    public LearningForm() : this(LoadMaterials(), new QuizManager(new ScoreManager())) { }

    public LearningForm(List<LearningMaterial> materials, QuizManager quizManager)
    {
        this.materials = materials ?? throw new ArgumentNullException(nameof(materials));
        this.quizManager = quizManager ?? throw new ArgumentNullException(nameof(quizManager));
        BuildLayout();

        lstTopics.DataSource = this.materials;
        lstTopics.DisplayMember = nameof(LearningMaterial.Title);
        lstTopics.SelectedIndexChanged += (_, _) => ShowSelectedMaterial();

        btnStartQuiz.Click += OnStartQuizClick;
        btnBack.Click += (_, _) => Close();

        ShowSelectedMaterial();
    }

    // Memuat 4 materi dari JSON, lalu memasang Quiz ke tiap materi
    public static List<LearningMaterial> LoadMaterials()
    {
        var materials = GrammarTopicLoader.Load();
        QuizBankLoader.AttachTo(materials);
        return materials;
    }

    private void BuildLayout()
    {
        Text = "GrammaQuest - Learning Mode";
        ClientSize = new Size(1100, 650);
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 14F);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(16)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));

        // Kiri: daftar 4 materi
        lstTopics.Dock = DockStyle.Fill;
        lstTopics.IntegralHeight = false;
        root.Controls.Add(lstTopics, 0, 0);

        // Kanan: judul, penjelasan, pola, contoh, tombol
        var right = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(16, 0, 0, 0)
        };
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 10));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 15));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 15));

        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;

        lblDescription.Dock = DockStyle.Fill;

        lblPattern.Dock = DockStyle.Fill;
        lblPattern.BackColor = Color.LightGoldenrodYellow;
        lblPattern.TextAlign = ContentAlignment.MiddleLeft;
        lblPattern.Padding = new Padding(8);

        lblExamples.Dock = DockStyle.Fill;

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft
        };
        btnStartQuiz.Text = "Mulai Kuis Materi ▶";
        btnStartQuiz.AutoSize = true;
        btnBack.Text = "◀ Kembali";
        btnBack.AutoSize = true;
        buttons.Controls.Add(btnStartQuiz);
        buttons.Controls.Add(btnBack);

        right.Controls.Add(lblTitle, 0, 0);
        right.Controls.Add(lblDescription, 0, 1);
        right.Controls.Add(lblPattern, 0, 2);
        right.Controls.Add(lblExamples, 0, 3);
        right.Controls.Add(buttons, 0, 4);

        root.Controls.Add(right, 1, 0);
        Controls.Add(root);
    }

    private void ShowSelectedMaterial()
    {
        if (lstTopics.SelectedItem is not LearningMaterial m) return;

        lblTitle.Text = m.Title;
        lblDescription.Text = m.Description;
        lblPattern.Text = "Pola kalimat: " + m.Pattern;
        lblExamples.Text = "Contoh:\n" + string.Join("\n", m.Examples.Select(e => "• " + e));
    }

    private void OnStartQuizClick(object? sender, EventArgs e)
    {
        if (lstTopics.SelectedItem is not LearningMaterial m) return;

        QuizRequested?.Invoke(this, m);

        if (m.Quiz is null)
        {
            MessageBox.Show("Materi ini belum memiliki kuis.",
                "GrammaQuest", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var quizForm = new QuizForm(m, quizManager);
        quizForm.ShowDialog(this);
    }
}