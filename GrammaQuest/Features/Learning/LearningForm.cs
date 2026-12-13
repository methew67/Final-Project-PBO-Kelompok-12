using GrammaQuest.Services;

namespace GrammaQuest.Features.Learning;

public class LearningForm : Form
{
    private readonly List<LearningMaterial> materials;
    private readonly QuizManager quizManager;

    private readonly ListBox lstTopics = new();
    private readonly TableLayoutPanel rightPanel = new();
    private readonly Panel pnlExamples = new();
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

        // Kanan: tinggi judul, deskripsi, pola, dan tombol mengikuti isi (AutoSize);
        // contoh mengisi sisa ruang dan bisa di-scroll bila layar sempit.
        rightPanel.Dock = DockStyle.Fill;
        rightPanel.ColumnCount = 1;
        rightPanel.RowCount = 5;
        rightPanel.Padding = new Padding(16, 0, 0, 0);
        rightPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        rightPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // judul
        rightPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // deskripsi
        rightPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // pola kalimat
        rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // contoh
        rightPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // tombol

        lblTitle.AutoSize = true;
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitle.Padding = new Padding(0, 0, 0, 8);

        lblDescription.AutoSize = true;
        lblDescription.Dock = DockStyle.Fill;
        lblDescription.Margin = new Padding(0, 0, 0, 12);

        lblPattern.AutoSize = true;
        lblPattern.Dock = DockStyle.Fill;
        lblPattern.BackColor = Color.LightGoldenrodYellow;
        lblPattern.Padding = new Padding(8);
        lblPattern.Margin = new Padding(0, 0, 0, 12);

        lblExamples.AutoSize = true;
        lblExamples.Location = new Point(0, 0);
        pnlExamples.Dock = DockStyle.Fill;
        pnlExamples.AutoScroll = true;
        pnlExamples.Controls.Add(lblExamples);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true
        };
        btnStartQuiz.Text = "Mulai Kuis Materi ▶";
        btnStartQuiz.AutoSize = true;
        btnBack.Text = "◀ Kembali";
        btnBack.AutoSize = true;
        buttons.Controls.Add(btnStartQuiz);
        buttons.Controls.Add(btnBack);

        rightPanel.Controls.Add(lblTitle, 0, 0);
        rightPanel.Controls.Add(lblDescription, 0, 1);
        rightPanel.Controls.Add(lblPattern, 0, 2);
        rightPanel.Controls.Add(pnlExamples, 0, 3);
        rightPanel.Controls.Add(buttons, 0, 4);

        // Teks dibungkus sesuai lebar panel; tinggi dihitung ulang otomatis
        rightPanel.SizeChanged += (_, _) => UpdateWrapWidths();
        pnlExamples.SizeChanged += (_, _) => UpdateWrapWidths();

        root.Controls.Add(rightPanel, 1, 0);
        Controls.Add(root);
    }

    private void UpdateWrapWidths()
    {
        int available = Math.Max(200, rightPanel.ClientSize.Width - rightPanel.Padding.Horizontal);
        lblTitle.MaximumSize = new Size(available, 0);
        lblDescription.MaximumSize = new Size(available, 0);
        lblPattern.MaximumSize = new Size(available, 0);

        int examplesWidth = Math.Max(200, pnlExamples.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
        lblExamples.MaximumSize = new Size(examplesWidth, 0);
    }

    private void ShowSelectedMaterial()
    {
        if (lstTopics.SelectedItem is not LearningMaterial m) return;

        lblTitle.Text = m.Title;
        lblDescription.Text = m.Description;
        lblPattern.Text = "Pola kalimat:\n" + m.Pattern;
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