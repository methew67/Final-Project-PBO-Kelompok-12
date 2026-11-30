using GrammaQuest.Domain.Questions;

namespace GrammaQuest.Features.Challenge;

public sealed class HardLevel : GameLevel
{
    public HardLevel(int passingScore, IEnumerable<Question> questions, bool isUnlocked = false)
        : base("Hard", passingScore, questions, isUnlocked)
    {
    }

    public override int CalculateReward(int earnedScore)
    {
        // TODO: Return reward score for Hard level
        throw new NotImplementedException();
    }
}
