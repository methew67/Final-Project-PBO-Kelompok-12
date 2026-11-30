using GrammaQuest.Services;

namespace GrammaQuest.Features.Challenge;

public partial class GameForm : Form
{
    private readonly LevelManager _levelManager;
    private readonly ProgressManager _progressManager;

    public GameForm(LevelManager levelManager, ProgressManager progressManager)
    {
        _levelManager = levelManager ?? throw new ArgumentNullException(nameof(levelManager));
        _progressManager = progressManager ?? throw new ArgumentNullException(nameof(progressManager));

        InitializeComponent();
        ShowLevelSelection();
    }

    private void ShowLevelSelection()
    {
        // TODO: Render level selection buttons based on _levelManager.Levels
    }

    private void StartLevel(GameLevel level)
    {
        // TODO: Initialize gameplay view for the selected level
    }

    private void DisplayCurrentQuestion()
    {
        // TODO: Show current question and answer options
    }

    private void btnSubmitOrNext_Click(object sender, EventArgs e)
    {
        // TODO: Record answer, show explanation, and advance or finish level
    }

    private void btnBackToLevels_Click(object sender, EventArgs e)
    {
        ShowLevelSelection();
    }
}
