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
        var progressManager = new ProgressManager(storage);
        Application.Run(new MainForm(progressManager));
    }
}
