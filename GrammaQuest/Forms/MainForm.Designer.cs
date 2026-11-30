namespace GrammaQuest.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private Label lblTitle = null!;
    private Label lblInstructions = null!;
    private Label lblProgressStatus = null!;
    private Button btnLearningMode = null!;
    private Button btnChallengeMode = null!;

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
        lblTitle = new Label();
        lblInstructions = new Label();
        lblProgressStatus = new Label();
        btnLearningMode = new Button();
        btnChallengeMode = new Button();
        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblTitle.Location = new Point(48, 36);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(250, 45);
        lblTitle.Text = "GrammaQuest";

        lblInstructions.Font = new Font("Segoe UI", 14F);
        lblInstructions.Location = new Point(48, 96);
        lblInstructions.Name = "lblInstructions";
        lblInstructions.Size = new Size(800, 64);
        lblInstructions.Text = "Complete all 4 grammar topics in Learning Mode to unlock Challenge Mode.";

        lblProgressStatus.Font = new Font("Segoe UI", 14F);
        lblProgressStatus.Location = new Point(48, 176);
        lblProgressStatus.Name = "lblProgressStatus";
        lblProgressStatus.Size = new Size(800, 80);
        lblProgressStatus.Text = "Progress: 0/4 materials completed";

        btnLearningMode.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        btnLearningMode.Location = new Point(48, 280);
        btnLearningMode.Name = "btnLearningMode";
        btnLearningMode.Size = new Size(360, 64);
        btnLearningMode.TabIndex = 0;
        btnLearningMode.Text = "Learning Mode";
        btnLearningMode.UseVisualStyleBackColor = true;
        btnLearningMode.Click += btnLearningMode_Click;

        btnChallengeMode.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        btnChallengeMode.Location = new Point(440, 280);
        btnChallengeMode.Name = "btnChallengeMode";
        btnChallengeMode.Size = new Size(360, 64);
        btnChallengeMode.TabIndex = 1;
        btnChallengeMode.Text = "Challenge Mode (Locked)";
        btnChallengeMode.UseVisualStyleBackColor = true;
        btnChallengeMode.Click += btnChallengeMode_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 420);
        MinimumSize = new Size(860, 420);
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(lblTitle);
        Controls.Add(lblInstructions);
        Controls.Add(lblProgressStatus);
        Controls.Add(btnLearningMode);
        Controls.Add(btnChallengeMode);
        Name = "MainForm";
        Text = "GrammaQuest - English Grammar Learning";
        ResumeLayout(false);
        PerformLayout();
    }
}
