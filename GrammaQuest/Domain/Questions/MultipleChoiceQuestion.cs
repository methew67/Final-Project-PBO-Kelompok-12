using System;
using System.Collections.Generic;
using System.Linq;

namespace GrammaQuest.Domain.Questions;

public sealed class MultipleChoiceQuestion : Question
{
    private readonly string _correctAnswer;
    private readonly string _explanation;
    private readonly IReadOnlyList<string> _options;

    public IReadOnlyList<string> Options => _options;

    public MultipleChoiceQuestion(string id, string questionText, IEnumerable<string> options, string correctAnswer, string explanation, int points) : base(id,questionText,points)
    {
        if (options is null)
        {
            throw new InvalidQuestionException("Options Cannot be null.");
        }

        var optionList = options.Select(option => option?.Trim() ?? string.Empty)
            .ToList();

        if (optionList.Count < 2)
        {
            throw new InvalidQuestionException("A multiple-choice question must have at least two options");
        }

        if (optionList.Any(string.IsNullOrWhiteSpace))
        {
            throw new InvalidQuestionException("Options cannot be empty or whitespace.");
        }

        if (optionList.Distinct(StringComparer.OrdinalIgnoreCase).Count() != optionList.Count)
        {
            throw new InvalidQuestionException("Options cannot contain duplicatees.");
        }

        if (String.IsNullOrWhiteSpace(correctAnswer))
        {
            throw new InvalidQuestionException("Correct Answer Cannot be empty");
        }

        string normalizedAnswer = correctAnswer.Trim();

        if (!optionList.Contains(normalizedAnswer,StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidQuestionException("Correct Answer must be available options.");
        }

        if (string.IsNullOrWhiteSpace(explanation))
        {
            throw new InvalidQuestionException("Explanation cannot be empty");
        }

        _options = optionList.AsReadOnly();
        _correctAnswer = normalizedAnswer;
        _explanation = explanation.Trim();
    }

    public override bool CheckAnswer(string? answer)
    {
        return !string.IsNullOrWhiteSpace(answer)
            && string.Equals(
                answer.Trim(),
                _correctAnswer,
                StringComparison.OrdinalIgnoreCase);
    }

    public override string GetExplanation()
    {
        return _explanation;
    }

    public override string GetCorrectAnswer()
    {
        return _correctAnswer;
    }
}
