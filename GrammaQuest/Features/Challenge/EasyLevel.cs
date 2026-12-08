using GrammaQuest.Domain.Questions;

namespace GrammaQuest.Features.Challenge;

public sealed class EasyLevel : GameLevel
{
    private const int RewardMultiplier = 10;

    public EasyLevel(int passingScore, IEnumerable<Question> questions, bool isUnlocked = true)
        : base("Easy", passingScore, questions, isUnlocked)
    {
    }

    public override int CalculateReward(int earnedScore)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(earnedScore);
        return earnedScore * RewardMultiplier;
    }
}
