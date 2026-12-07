namespace GrammaQuest.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpMain = null!;
    private FlowLayoutPanel flpSecondaryButtons = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblProgressStatus = null!;
    private Button btnLearningMode = null!;
    private Button btnChallengeMode = null!;
    private Button btnHowToPlay = null!;
    private Button btnExit = null!;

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
        tlpMain = new TableLayoutPanel();
        flpSecondaryButtons = new FlowLayoutPanel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblProgressStatus = new Label();
        btnLearningMode = new Button();
        btnChallengeMode = new Button();
        btnHowToPlay = new Button();
        btnExit = new Button();

        tlpMain.SuspendLayout();
        flpSecondaryButtons.SuspendLayout();
        SuspendLayout();

        // tlpMain
        tlpMain.ColumnCount = 1;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.Padding = new Padding(80, 36, 80, 32);
        tlpMain.RowCount = 6;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 18F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 18F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 16F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 16F));

        // lblTitle
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "GrammaQuest";
        lblTitle.TextAlign = ContentAlignment.BottomCenter;

        // lblSubtitle
        lblSubtitle.Dock = DockStyle.Fill;
        lblSubtitle.Font = new Font("Segoe UI", 14F);
        lblSubtitle.ForeColor = Color.FromArgb(75, 75, 75);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Text = "Learn Grade 7 English Grammar";
        lblSubtitle.TextAlign = ContentAlignment.TopCenter;

        // btnLearningMode
        btnLearningMode.Anchor = AnchorStyles.None;
        btnLearningMode.BackColor = Color.FromArgb(214, 230, 245);
        btnLearningMode.FlatStyle = FlatStyle.Flat;
        btnLearningMode.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        btnLearningMode.Name = "btnLearningMode";
        btnLearningMode.Size = new Size(460, 64);
        btnLearningMode.TabIndex = 0;
        btnLearningMode.Text = "Learning Mode";
        btnLearningMode.UseVisualStyleBackColor = false;
        btnLearningMode.Click += btnLearningMode_Click;

        // btnChallengeMode
        btnChallengeMode.Anchor = AnchorStyles.None;
        btnChallengeMode.BackColor = Color.FromArgb(217, 217, 217);
        btnChallengeMode.Enabled = false;
        btnChallengeMode.FlatStyle = FlatStyle.Flat;
        btnChallengeMode.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        btnChallengeMode.Name = "btnChallengeMode";
        btnChallengeMode.Size = new Size(460, 64);
        btnChallengeMode.TabIndex = 1;
        btnChallengeMode.Text = "Challenge Mode (Locked)";
        btnChallengeMode.UseVisualStyleBackColor = false;
        btnChallengeMode.Click += btnChallengeMode_Click;

        // btnHowToPlay
        btnHowToPlay.BackColor = Color.White;
        btnHowToPlay.FlatStyle = FlatStyle.Flat;
        btnHowToPlay.Font = new Font("Segoe UI", 14F);
        btnHowToPlay.Margin = new Padding(0, 0, 16, 0);
        btnHowToPlay.Name = "btnHowToPlay";
        btnHowToPlay.Size = new Size(222, 52);
        btnHowToPlay.TabIndex = 2;
        btnHowToPlay.Text = "How to Play";
        btnHowToPlay.UseVisualStyleBackColor = false;
        btnHowToPlay.Click += btnHowToPlay_Click;

        // btnExit
        btnExit.BackColor = Color.White;
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.Font = new Font("Segoe UI", 14F);
        btnExit.Margin = new Padding(0);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(222, 52);
        btnExit.TabIndex = 3;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += btnExit_Click;

        // flpSecondaryButtons
        flpSecondaryButtons.Anchor = AnchorStyles.None;
        flpSecondaryButtons.Controls.Add(btnHowToPlay);
        flpSecondaryButtons.Controls.Add(btnExit);
        flpSecondaryButtons.FlowDirection = FlowDirection.LeftToRight;
        flpSecondaryButtons.Name = "flpSecondaryButtons";
        flpSecondaryButtons.Size = new Size(460, 56);
        flpSecondaryButtons.WrapContents = false;

        // lblProgressStatus
        lblProgressStatus.BackColor = Color.FromArgb(255, 242, 204);
        lblProgressStatus.BorderStyle = BorderStyle.FixedSingle;
        lblProgressStatus.Dock = DockStyle.Fill;
        lblProgressStatus.Font = new Font("Segoe UI", 14F);
        lblProgressStatus.Margin = new Padding(0, 12, 0, 0);
        lblProgressStatus.Name = "lblProgressStatus";
        lblProgressStatus.Text = "Progress: 0/4 materials completed | Unlocked level: Easy";
        lblProgressStatus.TextAlign = ContentAlignment.MiddleCenter;

        tlpMain.Controls.Add(lblTitle, 0, 0);
        tlpMain.Controls.Add(lblSubtitle, 0, 1);
        tlpMain.Controls.Add(btnLearningMode, 0, 2);
        tlpMain.Controls.Add(btnChallengeMode, 0, 3);
        tlpMain.Controls.Add(flpSecondaryButtons, 0, 4);
        tlpMain.Controls.Add(lblProgressStatus, 0, 5);

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 246, 248);
        ClientSize = new Size(1024, 680);
        Controls.Add(tlpMain);
        Font = new Font("Segoe UI", 14F);
        MinimumSize = new Size(960, 620);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "GrammaQuest - English Grammar Learning";

        tlpMain.ResumeLayout(false);
        flpSecondaryButtons.ResumeLayout(false);
        ResumeLayout(false);
    }
}