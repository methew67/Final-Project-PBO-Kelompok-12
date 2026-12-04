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
        Name = name;
        PassingScore = passingScore;
        Questions = questions.ToList().AsReadOnly();
        IsUnlocked = isUnlocked;
    }

    public void Unlock()
    {
        // TODO: Mark level as unlocked
        throw new NotImplementedException();
    }

    public bool IsPassed(int score)
    {
        // TODO: Check if score meets PassingScore
        throw new NotImplementedException();
    }

    public virtual void StartLevel()
    {
        // TODO: Validate unlock state and prepare level
        throw new NotImplementedException();
    }

    public abstract int CalculateReward(int earnedScore);
}
