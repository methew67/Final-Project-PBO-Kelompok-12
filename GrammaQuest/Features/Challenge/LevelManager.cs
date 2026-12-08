using GrammaQuest.Domain;
using GrammaQuest.Services;

namespace GrammaQuest.Features.Challenge;

public sealed class LevelManager
{
    private readonly QuizManager _quizManager;
    private readonly ProgressManager _progressManager;

    public IReadOnlyList<GameLevel> Levels { get; }

    public LevelManager(IEnumerable<GameLevel> levels, QuizManager quizManager, ProgressManager progressManager)
    {
        ArgumentNullException.ThrowIfNull(levels);
        _quizManager = quizManager ?? throw new ArgumentNullException(nameof(quizManager));
        _progressManager = progressManager ?? throw new ArgumentNullException(nameof(progressManager));

        Levels = levels.ToList().AsReadOnly();
        SyncWithProgress();
    }

    public void SyncWithProgress()
    {
        foreach (GameLevel level in Levels)
        {
            if (_progressManager.IsLevelUnlocked(level.Name))
            {
                level.Unlock();
            }
        }
    }

    public GameLevel? GetNextLevel(GameLevel currentLevel)
    {
        ArgumentNullException.ThrowIfNull(currentLevel);

        for (int i = 0; i < Levels.Count - 1; i++)
        {
            if (string.Equals(Levels[i].Name, currentLevel.Name, StringComparison.OrdinalIgnoreCase))
            {
                return Levels[i + 1];
            }
        }

        return null;
    }

    public LevelCompletionResult CompleteLevel(GameLevel level, IReadOnlyDictionary<string, string?> answers)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(answers);

        level.StartLevel();

        var quiz = new Quiz(
            $"challenge-{level.Name.ToLowerInvariant()}",
            $"Challenge {level.Name}",
            level.Questions);

        QuizResult quizResult = _quizManager.CompleteQuiz(quiz, answers);
        bool passed = level.IsPassed(quizResult.EarnedScore);
        int rewardScore = level.CalculateReward(quizResult.EarnedScore);

        GameLevel? nextLevel = passed ? GetNextLevel(level) : null;
        nextLevel?.Unlock();

        _progressManager.RecordLevelResult(level.Name, rewardScore, nextLevel?.Name);

        return new LevelCompletionResult(
            level.Name,
            quizResult,
            rewardScore,
            passed,
            nextLevel?.Name);
    }
}

public sealed record LevelCompletionResult(
    string LevelName,
    QuizResult QuizResult,
    int RewardScore,
    bool Passed,
    string? UnlockedNextLevel
);
