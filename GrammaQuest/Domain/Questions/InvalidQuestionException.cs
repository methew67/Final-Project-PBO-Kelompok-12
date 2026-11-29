using System;


namespace GrammaQuest.Domain.Questions;

public sealed class InvalidQuestionException : Exception
{
    public InvalidQuestionException(string message)
        : base(message)
    {
    }
}
