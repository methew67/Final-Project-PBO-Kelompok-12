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
            throw new ArgumentOutOfRangeException(nameof(points), "Score Cannot be Negative");
        }
        _totalScore = checked(_totalScore + points);
    }

    public void ResetScore()
    {
        _totalScore = 0;
    }
}