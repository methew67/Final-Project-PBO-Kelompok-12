using GrammaQuest.Forms;
using GrammaQuest.Infrastructure;
using GrammaQuest.Services;

namespace GrammaQuest;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var storage = new JsonStorage();
        var scoreManager = new ScoreManager();
        var quizManager = new QuizManager(scoreManager);
        var progressManager = new ProgressManager(storage);

        Application.Run(new MainForm(progressManager, quizManager));
    }
}