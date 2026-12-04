namespace GrammaQuest.Features.Challenge;

partial class GameForm
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlLevelSelect = null!;
    private Label lblSelectTitle = null!;
    private FlowLayoutPanel flpLevelButtons = null!;

    private Panel pnlGameplay = null!;
    private Label lblLevelHeader = null!;
    private Label lblQuestionText = null!;
    private FlowLayoutPanel flpOptions = null!;
    private Label lblFeedback = null!;
    private Button btnSubmitOrNext = null!;
    private Button btnBackToLevels = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlLevelSelect = new Panel();
        lblSelectTitle = new Label();
        flpLevelButtons = new FlowLayoutPanel();

        pnlGameplay = new Panel();
        lblLevelHeader = new Label();
        lblQuestionText = new Label();
        flpOptions = new FlowLayoutPanel();
        lblFeedback = new Label();
        btnSubmitOrNext = new Button();
        btnBackToLevels = new Button();

        pnlLevelSelect.SuspendLayout();
        pnlGameplay.SuspendLayout();
        SuspendLayout();

        pnlLevelSelect.Dock = DockStyle.Fill;
        pnlLevelSelect.Padding = new Padding(36);

        lblSelectTitle.AutoSize = true;
        lblSelectTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblSelectTitle.Location = new Point(36, 32);
        lblSelectTitle.Text = "Challenge Mode — Select a Level";

        flpLevelButtons.Location = new Point(36, 100);
        flpLevelButtons.Size = new Size(860, 320);

        pnlLevelSelect.Controls.Add(lblSelectTitle);
        pnlLevelSelect.Controls.Add(flpLevelButtons);

        pnlGameplay.Dock = DockStyle.Fill;
        pnlGameplay.Padding = new Padding(36);
        pnlGameplay.Visible = false;

        lblLevelHeader.AutoSize = true;
        lblLevelHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblLevelHeader.Location = new Point(36, 28);

        lblQuestionText.Font = new Font("Segoe UI", 15F);
        lblQuestionText.Location = new Point(36, 80);
        lblQuestionText.Size = new Size(860, 84);

        flpOptions.FlowDirection = FlowDirection.TopDown;
        flpOptions.WrapContents = false;
        flpOptions.AutoScroll = true;
        flpOptions.Location = new Point(36, 176);
        flpOptions.Size = new Size(860, 190);

        lblFeedback.Font = new Font("Segoe UI", 14F);
        lblFeedback.Location = new Point(36, 378);
        lblFeedback.Size = new Size(860, 88);

        btnSubmitOrNext.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        btnSubmitOrNext.Location = new Point(36, 480);
        btnSubmitOrNext.Size = new Size(240, 52);
        btnSubmitOrNext.Text = "Submit Answer";
        btnSubmitOrNext.UseVisualStyleBackColor = true;
        btnSubmitOrNext.Click += btnSubmitOrNext_Click;

        btnBackToLevels.Font = new Font("Segoe UI", 14F);
        btnBackToLevels.Location = new Point(296, 480);
        btnBackToLevels.Size = new Size(220, 52);
        btnBackToLevels.Text = "Back to Levels";
        btnBackToLevels.UseVisualStyleBackColor = true;
        btnBackToLevels.Click += btnBackToLevels_Click;

        pnlGameplay.Controls.Add(lblLevelHeader);
        pnlGameplay.Controls.Add(lblQuestionText);
        pnlGameplay.Controls.Add(flpOptions);
        pnlGameplay.Controls.Add(lblFeedback);
        pnlGameplay.Controls.Add(btnSubmitOrNext);
        pnlGameplay.Controls.Add(btnBackToLevels);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(940, 580);
        MinimumSize = new Size(900, 560);
        StartPosition = FormStartPosition.CenterParent;
        Controls.Add(pnlLevelSelect);
        Controls.Add(pnlGameplay);
        Name = "GameForm";
        Text = "GrammaQuest - Challenge Mode";

        pnlLevelSelect.ResumeLayout(false);
        pnlLevelSelect.PerformLayout();
        pnlGameplay.ResumeLayout(false);
        pnlGameplay.PerformLayout();
        ResumeLayout(false);
    }
}
