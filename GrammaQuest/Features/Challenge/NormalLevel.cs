using GrammaQuest.Domain.Questions;

namespace GrammaQuest.Features.Challenge;

public sealed class NormalLevel : GameLevel
{
    public NormalLevel(int passingScore, IEnumerable<Question> questions, bool isUnlocked = false)
        : base("Normal", passingScore, questions, isUnlocked)
    {
    }

    public override int CalculateReward(int earnedScore)
    {
        // TODO: Return reward score for Normal level
        throw new NotImplementedException();
    }
}
