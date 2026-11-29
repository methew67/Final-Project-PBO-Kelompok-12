using System;


using GrammaQuest.Domain.Questions;

namespace GrammaQuest.Domain;

public sealed class Quiz
{
    private readonly IReadOnlyList<Question> _questions;

    public string Id { get; }
    public string Title { get; }

    public IReadOnlyList<Question> Questions => _questions;

    public int TotalQuestions => _questions.Count;

    public int MaximumScore =>
        _questions.Sum(question => question.Points);

    public Quiz(
        string id,
        string title,
        IEnumerable<Question> questions)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException(
                "Quiz ID cannot be empty.", nameof(id));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException(
                "Quiz title cannot be empty.", nameof(title));

        ArgumentNullException.ThrowIfNull(questions);

        var questionList = questions.ToList();

        if (questionList.Count == 0)
            throw new ArgumentException(
                "A quiz must contain at least one question.",
                nameof(questions));

        if (questionList.Any(question => question is null))
            throw new ArgumentException(
                "A quiz cannot contain null questions.",
                nameof(questions));

        if (questionList.Select(question => question.Id)
            .Distinct(StringComparer.OrdinalIgnoreCase).Count()
            != questionList.Count)
            throw new ArgumentException(
                "Question IDs must be unique within a quiz.",
                nameof(questions));

        Id = id.Trim();
        Title = title.Trim();

        _questions = questionList.AsReadOnly();
    }

    public QuizResult EvaluateAnswers(
        IReadOnlyDictionary<string, string?> answers)
    {
        ArgumentNullException.ThrowIfNull(answers);

        int correctAnswers = 0;
        int earnedScore = 0;

        var details = new List<QuestionResult>();

        foreach (Question question in _questions)
        {
            answers.TryGetValue(
                question.Id,
                out string? userAnswer);

            string normalizedAnswer =
                userAnswer?.Trim() ?? string.Empty;

            bool isCorrect =
                question.CheckAnswer(normalizedAnswer);

            int earnedPoints =
                isCorrect ? question.Points : 0;

            if (isCorrect)
            {
                correctAnswers++;
                earnedScore += earnedPoints;
            }

            details.Add(new QuestionResult(
                question.Id,
                question.QuestionText,
                normalizedAnswer,
                question.GetCorrectAnswer(),
                isCorrect,
                question.GetExplanation(),
                question.Points,
                earnedPoints
            ));
        }

        int wrongAnswers =
            TotalQuestions - correctAnswers;

        double percentage = MaximumScore == 0
            ? 0
            : (double)earnedScore / MaximumScore * 100;

        return new QuizResult(
            Id,
            Title,
            TotalQuestions,
            correctAnswers,
            wrongAnswers,
            earnedScore,
            MaximumScore,
            Math.Round(percentage, 2),
            details.AsReadOnly()
        );
    }
}

