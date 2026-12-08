using GrammaQuest.Domain.Questions;

namespace GrammaQuest.Features.Challenge;

public sealed class HardLevel : GameLevel
{
    private const int RewardMultiplier = 20;

    public HardLevel(int passingScore, IEnumerable<Question> questions, bool isUnlocked = false)
        : base("Hard", passingScore, questions, isUnlocked)
    {
    }

    public override int CalculateReward(int earnedScore)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(earnedScore);
        return earnedScore * RewardMultiplier;
    }
}
