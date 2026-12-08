#nullable enable
namespace GrammaQuest.Features.Challenge;

partial class GameForm
{
    private System.ComponentModel.IContainer? components = null;

    // Tampilan pilih level
    private TableLayoutPanel pnlLevelSelect = null!;
    private Label lblSelectTitle = null!;
    private Label lblSelectSubtitle = null!;
    private FlowLayoutPanel flpLevelButtons = null!;
    private Button btnBackToMain = null!;

    // Tampilan soal (mengikuti tata letak QuizForm)
    private TableLayoutPanel pnlGameplay = null!;
    private TableLayoutPanel pnlGameHeader = null!;
    private Label lblLevelHeader = null!;
    private Label lblScore = null!;
    private Label lblQuestionText = null!;
    private TableLayoutPanel pnlOptions = null!;
    private Label lblFeedback = null!;
    private FlowLayoutPanel flpGameButtons = null!;
    private Button btnNext = null!;

    // Tampilan hasil (mengikuti tata letak QuizForm)
    private TableLayoutPanel pnlResult = null!;
    private Label lblResultTitle = null!;
    private Label lblResultSummary = null!;
    private TextBox txtReview = null!;
    private FlowLayoutPanel flpResultButtons = null!;
    private Button btnRetryLevel = null!;
    private Button btnNextLevel = null!;
    private Button btnResultBackToLevels = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components is not null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlLevelSelect = new TableLayoutPanel();
        lblSelectTitle = new Label();
        lblSelectSubtitle = new Label();
        flpLevelButtons = new FlowLayoutPanel();
        btnBackToMain = new Button();

        pnlGameplay = new TableLayoutPanel();
        pnlGameHeader = new TableLayoutPanel();
        lblLevelHeader = new Label();
        lblScore = new Label();
        lblQuestionText = new Label();
        pnlOptions = new TableLayoutPanel();
        lblFeedback = new Label();
        flpGameButtons = new FlowLayoutPanel();
        btnNext = new Button();

        pnlResult = new TableLayoutPanel();
        lblResultTitle = new Label();
        lblResultSummary = new Label();
        txtReview = new TextBox();
        flpResultButtons = new FlowLayoutPanel();
        btnRetryLevel = new Button();
        btnNextLevel = new Button();
        btnResultBackToLevels = new Button();

        pnlLevelSelect.SuspendLayout();
        pnlGameplay.SuspendLayout();
        pnlGameHeader.SuspendLayout();
        flpGameButtons.SuspendLayout();
        pnlResult.SuspendLayout();
        flpResultButtons.SuspendLayout();
        SuspendLayout();

        // === Tampilan Pilih Level ===
        pnlLevelSelect.Dock = DockStyle.Fill;
        pnlLevelSelect.ColumnCount = 1;
        pnlLevelSelect.RowCount = 4;
        pnlLevelSelect.Padding = new Padding(24);
        pnlLevelSelect.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlLevelSelect.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlLevelSelect.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlLevelSelect.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        lblSelectTitle.AutoSize = true;
        lblSelectTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblSelectTitle.Text = "Challenge Mode — Pilih Level";

        lblSelectSubtitle.AutoSize = true;
        lblSelectSubtitle.ForeColor = Color.FromArgb(75, 75, 75);
        lblSelectSubtitle.Margin = new Padding(0, 6, 0, 20);
        lblSelectSubtitle.Text = "Selesaikan setiap level (minimal 70%) untuk membuka level berikutnya dan mengumpulkan poin reward.";

        flpLevelButtons.Dock = DockStyle.Fill;
        flpLevelButtons.FlowDirection = FlowDirection.LeftToRight;
        flpLevelButtons.WrapContents = true;
        flpLevelButtons.AutoScroll = true;

        btnBackToMain.AutoSize = true;
        btnBackToMain.Text = "◀ Kembali";
        btnBackToMain.UseVisualStyleBackColor = true;
        btnBackToMain.Click += (_, _) => Close();

        pnlLevelSelect.Controls.Add(lblSelectTitle, 0, 0);
        pnlLevelSelect.Controls.Add(lblSelectSubtitle, 0, 1);
        pnlLevelSelect.Controls.Add(flpLevelButtons, 0, 2);
        pnlLevelSelect.Controls.Add(btnBackToMain, 0, 3);

        // === Tampilan Soal (sama dengan QuizForm) ===
        pnlGameplay.Dock = DockStyle.Fill;
        pnlGameplay.ColumnCount = 1;
        pnlGameplay.RowCount = 5;
        pnlGameplay.Padding = new Padding(24);
        pnlGameplay.Visible = false;
        pnlGameplay.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlGameplay.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlGameplay.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlGameplay.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlGameplay.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        pnlGameHeader.Dock = DockStyle.Fill;
        pnlGameHeader.ColumnCount = 2;
        pnlGameHeader.RowCount = 1;
        pnlGameHeader.AutoSize = true;
        pnlGameHeader.BackColor = Color.AliceBlue;
        pnlGameHeader.Padding = new Padding(8);
        pnlGameHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
        pnlGameHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

        lblLevelHeader.AutoSize = true;
        lblLevelHeader.Dock = DockStyle.Fill;

        lblScore.AutoSize = true;
        lblScore.Dock = DockStyle.Fill;
        lblScore.TextAlign = ContentAlignment.MiddleRight;

        pnlGameHeader.Controls.Add(lblLevelHeader, 0, 0);
        pnlGameHeader.Controls.Add(lblScore, 1, 0);

        lblQuestionText.AutoSize = true;
        lblQuestionText.Dock = DockStyle.Fill;
        lblQuestionText.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblQuestionText.Padding = new Padding(0, 24, 0, 24);

        pnlOptions.Dock = DockStyle.Fill;
        pnlOptions.ColumnCount = 1;
        pnlOptions.AutoSize = true;

        lblFeedback.AutoSize = false;
        lblFeedback.Dock = DockStyle.Fill;
        lblFeedback.Padding = new Padding(12);
        lblFeedback.Margin = new Padding(0, 12, 0, 12);

        flpGameButtons.Dock = DockStyle.Fill;
        flpGameButtons.FlowDirection = FlowDirection.RightToLeft;
        flpGameButtons.AutoSize = true;

        btnNext.AutoSize = true;
        btnNext.Visible = false;
        btnNext.UseVisualStyleBackColor = true;
        btnNext.Click += OnNextClick;

        flpGameButtons.Controls.Add(btnNext);

        pnlGameplay.Controls.Add(pnlGameHeader, 0, 0);
        pnlGameplay.Controls.Add(lblQuestionText, 0, 1);
        pnlGameplay.Controls.Add(pnlOptions, 0, 2);
        pnlGameplay.Controls.Add(lblFeedback, 0, 3);
        pnlGameplay.Controls.Add(flpGameButtons, 0, 4);

        pnlGameplay.SizeChanged += (_, _) =>
        {
            lblQuestionText.MaximumSize = new Size(
                Math.Max(200, pnlGameplay.ClientSize.Width - pnlGameplay.Padding.Horizontal), 0);
        };

        // === Tampilan Hasil (sama dengan QuizForm) ===
        pnlResult.Dock = DockStyle.Fill;
        pnlResult.ColumnCount = 1;
        pnlResult.RowCount = 4;
        pnlResult.Padding = new Padding(24);
        pnlResult.Visible = false;
        pnlResult.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlResult.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlResult.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlResult.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        lblResultTitle.AutoSize = true;
        lblResultTitle.Dock = DockStyle.Fill;
        lblResultTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblResultTitle.Padding = new Padding(0, 0, 0, 12);

        lblResultSummary.AutoSize = true;
        lblResultSummary.Dock = DockStyle.Fill;
        lblResultSummary.BackColor = Color.Honeydew;
        lblResultSummary.Padding = new Padding(12);
        lblResultSummary.Margin = new Padding(0, 0, 0, 12);

        txtReview.Multiline = true;
        txtReview.ReadOnly = true;
        txtReview.ScrollBars = ScrollBars.Vertical;
        txtReview.Dock = DockStyle.Fill;
        txtReview.BackColor = Color.White;

        flpResultButtons.Dock = DockStyle.Fill;
        flpResultButtons.FlowDirection = FlowDirection.RightToLeft;
        flpResultButtons.AutoSize = true;
        flpResultButtons.Padding = new Padding(0, 12, 0, 0);

        btnResultBackToLevels.Text = "Kembali ke Level ▶";
        btnResultBackToLevels.AutoSize = true;
        btnResultBackToLevels.UseVisualStyleBackColor = true;
        btnResultBackToLevels.Click += btnBackToLevels_Click;

        btnNextLevel.Text = "Level Berikutnya ▶";
        btnNextLevel.AutoSize = true;
        btnNextLevel.UseVisualStyleBackColor = true;
        btnNextLevel.Click += btnNextLevel_Click;

        btnRetryLevel.Text = "◀ Ulangi Level";
        btnRetryLevel.AutoSize = true;
        btnRetryLevel.UseVisualStyleBackColor = true;
        btnRetryLevel.Click += btnRetryLevel_Click;

        flpResultButtons.Controls.Add(btnResultBackToLevels);
        flpResultButtons.Controls.Add(btnNextLevel);
        flpResultButtons.Controls.Add(btnRetryLevel);

        pnlResult.Controls.Add(lblResultTitle, 0, 0);
        pnlResult.Controls.Add(lblResultSummary, 0, 1);
        pnlResult.Controls.Add(txtReview, 0, 2);
        pnlResult.Controls.Add(flpResultButtons, 0, 3);

        // === Form ===
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 650);
        MinimumSize = new Size(900, 600);
        Font = new Font("Segoe UI", 14F);
        StartPosition = FormStartPosition.CenterParent;
        Controls.Add(pnlLevelSelect);
        Controls.Add(pnlGameplay);
        Controls.Add(pnlResult);
        Name = "GameForm";
        Text = "GrammaQuest - Challenge Mode";

        pnlLevelSelect.ResumeLayout(false);
        pnlLevelSelect.PerformLayout();
        pnlGameplay.ResumeLayout(false);
        pnlGameplay.PerformLayout();
        pnlGameHeader.ResumeLayout(false);
        pnlGameHeader.PerformLayout();
        flpGameButtons.ResumeLayout(false);
        flpGameButtons.PerformLayout();
        pnlResult.ResumeLayout(false);
        pnlResult.PerformLayout();
        flpResultButtons.ResumeLayout(false);
        flpResultButtons.PerformLayout();
        ResumeLayout(false);
    }
}
