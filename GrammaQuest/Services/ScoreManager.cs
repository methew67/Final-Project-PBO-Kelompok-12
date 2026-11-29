using System;

namespace GrammaQuest.Services;

public sealed class ScoreManager
{
    private int _totalScore;
    public int TotalScore => _totalScore;
    public void AddScore(int points)
    {
        if (points < 0)
        {
            throw new ArgumentOutOfrangeException(nameof(points), "Score Cannot be Negative");
        }
        _totalScore = checked(_totalScore + points);
    }

    public void ResetScore()
    {
        _totalScore = 0;
    }
}