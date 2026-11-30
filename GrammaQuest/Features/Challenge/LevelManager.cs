using GrammaQuest.Domain;
using GrammaQuest.Services;

namespace GrammaQuest.Features.Challenge;

public sealed class LevelManager
{
    public IReadOnlyList<GameLevel> Levels { get; }

    public LevelManager(IEnumerable<GameLevel> levels, QuizManager quizManager, ProgressManager progressManager)
    {
        Levels = levels.ToList().AsReadOnly();
        // TODO: Store dependencies and sync unlock state with ProgressManager
    }

    public void SyncWithProgress()
    {
        // TODO: Unlock levels based on ProgressManager.IsLevelUnlocked
        throw new NotImplementedException();
    }

    public GameLevel? GetNextLevel(GameLevel currentLevel)
    {
        // TODO: Return the next sequential level or null
        throw new NotImplementedException();
    }

    public LevelCompletionResult CompleteLevel(GameLevel level, IReadOnlyDictionary<string, string?> answers)
    {
        // TODO: Evaluate answers via QuizManager, unlock next level if passed, and save via ProgressManager
        throw new NotImplementedException();
    }
}

public sealed record LevelCompletionResult(
    string LevelName,
    QuizResult QuizResult,
    int RewardScore,
    bool Passed,
    string? UnlockedNextLevel
);
