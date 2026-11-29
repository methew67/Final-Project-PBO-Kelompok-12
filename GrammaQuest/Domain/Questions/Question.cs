using System;

namespace GrammaQuest.Domain.Questions;

public abstract class Question
{
    public string Id { get; }
    public string QuestionText { get; }
    public int Points { get; }

    protected Question(string id, string questionText, int points)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new InvalidQuestionException("Question ID cannot be null or empty.");
        }

        if (string.IsNullOrWhiteSpace(questionText))
        {
            throw new InvalidQuestionException("Question text cannot be null or empty.");
        }

        if (points <= 0)
        {
            throw new InvalidQuestionException("Question points must be greater than zero.");
        }

        Id = id.Trim();
        QuestionText = questionText;
        Points = points;
    }

    public abstract bool CheckAnswer(string? answer);

    public abstract string GetExplanation();

    public abstract string GetCorrectAnswer();
}