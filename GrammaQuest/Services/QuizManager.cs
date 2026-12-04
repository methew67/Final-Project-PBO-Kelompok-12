using System;

using GrammaQuest.Domain;

namespace GrammaQuest.Services;

public sealed class QuizManager
{
    private readonly ScoreManager _scoreManager;

    public event EventHandler<QuizCompletedEventArgs>? QuizCompleted;

    public QuizManager(ScoreManager scoreManager)
    {
        _scoreManager = scoreManager ?? throw new ArgumentNullException(nameof(scoreManager));
    }

    public QuizResult CompleteQuiz(Quiz quiz, IReadOnlyDictionary<string, string?> answers)
    {
        ArgumentNullException.ThrowIfNull(quiz);
        ArgumentNullException.ThrowIfNull(answers);

        QuizResult result = quiz.EvaluateAnswers(answers);

        _scoreManager.AddScore(result.EarnedScore);

        QuizCompleted?.Invoke(this,new QuizCompletedEventArgs(result));

        return result;
    }
}