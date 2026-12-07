
using UnityEngine;

public class SaveService : MonoBehaviour
{
    private const string BEST_SCORE_KEY = "stacktower.bestScore";

    public int BestScore
    {
        get { return PlayerPrefs.GetInt(BEST_SCORE_KEY, 0); }
    }

    public void SaveBestScore(int currentScore)
    {
        if (currentScore > BestScore)
        {
            PlayerPrefs.SetInt(BEST_SCORE_KEY, currentScore);
            PlayerPrefs.Save();

            Debug.Log("High Score baru: " + currentScore);
        }
    }

    public void ResetBestScore()
    {
        PlayerPrefs.DeleteKey(BEST_SCORE_KEY);
        PlayerPrefs.Save();

        Debug.Log("High Score berhasil direset!");
    }
}
