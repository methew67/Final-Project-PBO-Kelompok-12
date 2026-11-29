
namespace GrammaQuest.Domain;

public sealed record QuizResult(
    string QuizId,
    string QuizTitle,
    int TotalQuestions,
    int CorrectAnswers,
    int WrongAnswers,
    int EarnedScore,
    int MaximumScore,
    double Percentage,
    IReadOnlyList<QuestionResult> Details
);
