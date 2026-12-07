
using UnityEngine;

public class ScoreService : MonoBehaviour
{
    public int CurrentScore { get; private set; }
    public int CurrentStreak { get; private set; }

    public int AddScore(bool isPerfect)
    {
        int gainedScore = 1;

        if (isPerfect)
        {
            CurrentStreak++;

            int bonus = Mathf.Min(CurrentStreak, 5) * 3;

            gainedScore += bonus;
        }
        else
        {
            CurrentStreak = 0;
        }

        CurrentScore += gainedScore;

        Debug.Log(
            "Score: " + CurrentScore +
            " | Streak: " + CurrentStreak +
            " | Poin didapat: " + gainedScore
        );

        return gainedScore;
    }

    public void ResetScore()
    {
        CurrentScore = 0;
        CurrentStreak = 0;

        Debug.Log("Score dan Streak direset!");
    }
}
