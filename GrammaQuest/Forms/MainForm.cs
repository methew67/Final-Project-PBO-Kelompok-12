using GrammaQuest.Services;

namespace GrammaQuest.Forms;

public partial class MainForm : Form
{
    private readonly ProgressManager _progressManager;

    public MainForm(ProgressManager progressManager)
    {
        _progressManager = progressManager ?? throw new ArgumentNullException(nameof(progressManager));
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
        lblProgressStatus.Text = _progressManager.GetProgressSummary();
    }

    private void btnLearningMode_Click(object sender, EventArgs e)
    {
        // Open LearningForm, then call RefreshUIState() after it closes
    }

    private void btnChallengeMode_Click(object sender, EventArgs e)
    {
        // Open GameForm, then call RefreshUIState() after it closes
    }
}
