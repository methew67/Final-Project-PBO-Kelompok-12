
namespace GrammaQuest.Domain;

public sealed record QuestionResult(
    string QuestionId,
    string QuestionText,
    string UserAnswer,
    string CorrectAnswer,
    bool IsCorrect,
    string Explanation,
    int MaximumPoints,
    int EarnedPoints
);
