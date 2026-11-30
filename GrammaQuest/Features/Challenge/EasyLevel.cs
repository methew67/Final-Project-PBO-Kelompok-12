using GrammaQuest.Domain.Questions;

namespace GrammaQuest.Features.Challenge;

public sealed class EasyLevel : GameLevel
{
    public EasyLevel(int passingScore, IEnumerable<Question> questions, bool isUnlocked = true)
        : base("Easy", passingScore, questions, isUnlocked)
    {
    }

    public override int CalculateReward(int earnedScore)
    {
        // TODO: Return reward score for Easy level
        throw new NotImplementedException();
    }
}
