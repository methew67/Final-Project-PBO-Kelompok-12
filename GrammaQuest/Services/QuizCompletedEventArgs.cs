
using GrammaQuest.Domain;

namespace GrammaQuest.Services;

public sealed class QuizCompletedEventArgs : EventArgs
{
    public QuizResult Result { get; }

    public QuizCompletedEventArgs(QuizResult result)
    {
        Result = result;
         ?? throw new ArgumentNullException(nameof(result));
    }
}
