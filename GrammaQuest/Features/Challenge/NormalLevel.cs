using GrammaQuest.Domain.Questions;

namespace GrammaQuest.Features.Challenge;

public sealed class NormalLevel : GameLevel
{
    private const int RewardMultiplier = 15;

    public NormalLevel(int passingScore, IEnumerable<Question> questions, bool isUnlocked = false)
        : base("Normal", passingScore, questions, isUnlocked)
    {
    }

    public override int CalculateReward(int earnedScore)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(earnedScore);
        return earnedScore * RewardMultiplier;
    }
}
