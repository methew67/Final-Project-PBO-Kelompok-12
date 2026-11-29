using System;

namespace GrammaQuest.Domain.Questions;

public sealed class TrueFalseQuestion : Question
{
    private readonly bool _correctAnswer;
    private readonly string _explanation;

    public TrueFalseQuestion(string id, string questionText, bool correctAnswer, string explanation, int points) : base (id, questionText, points)
    {
        if(string.IsNullOrWhiteSpace(explanation))
        {
            throw new InvalidQuestionException("Explanation cannot be empty");
        }

        _correctAnswer = correctAnswer;
        _explanation = explanation.Trim();
    }

    public override bool CheckAnswer(string? answer)
    {
        return bool.TryParse(
            answer?.Trim(),
            out bool parsedAnswer)
            && parsedAnswer == _correctAnswer;
    }

    public override string GetExplanation()
    {
        return _explanation;
    }

    public override string GetCorrectAnswer()
    {
        return _correctAnswer ? "True" : "False";
    }
}
