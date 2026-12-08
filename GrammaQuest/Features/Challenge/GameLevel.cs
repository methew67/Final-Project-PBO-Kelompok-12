using GrammaQuest.Domain.Questions;

namespace GrammaQuest.Features.Challenge;

public abstract class GameLevel
{
    public string Name { get; }
    public int PassingScore { get; }
    public bool IsUnlocked { get; private set; }
    public IReadOnlyList<Question> Questions { get; }

    protected GameLevel(string name, int passingScore, IEnumerable<Question> questions, bool isUnlocked = false)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Level name cannot be empty.", nameof(name));

        if (passingScore < 0)
            throw new ArgumentOutOfRangeException(nameof(passingScore), "Passing score cannot be negative.");

        ArgumentNullException.ThrowIfNull(questions);

        var questionList = questions.ToList();
        if (questionList.Count == 0)
            throw new ArgumentException("A level must contain at least one question.", nameof(questions));

        if (questionList.Any(q => q is null))
            throw new ArgumentException("A level cannot contain null questions.", nameof(questions));

        Name = name.Trim();
        PassingScore = passingScore;
        Questions = questionList.AsReadOnly();
        IsUnlocked = isUnlocked;
    }

    public void Unlock()
    {
        IsUnlocked = true;
    }

    public bool IsPassed(int score)
    {
        return score >= PassingScore;
    }

    public virtual void StartLevel()
    {
        if (!IsUnlocked)
        {
            throw new InvalidOperationException($"Level '{Name}' is currently locked.");
        }
    }

    public abstract int CalculateReward(int earnedScore);
}
