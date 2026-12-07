
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Hud : MonoBehaviour
{
    [Header("Score UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text streakText;
    [SerializeField] private TMP_Text gameOverScoreText;

    [Header("Perfect Image")]
    [SerializeField] private Image perfectImage;
    [SerializeField] private float perfectDuration = 0.8f;

    [Header("Score Reference")]
    [SerializeField] private ScoreService scoreService;

    private int previousStreak;
    private Coroutine perfectCoroutine;

    private void Start()
    {
        if (perfectImage != null)
            perfectImage.gameObject.SetActive(false);

        if (scoreService != null)
            previousStreak = scoreService.CurrentStreak;
    }

    private void Update()
    {
        if (scoreService == null)
            return;

        if (scoreText != null)
            scoreText.text = "SCORE: " + scoreService.CurrentScore;

        if (streakText != null)
        {
            streakText.text =
                scoreService.CurrentStreak > 0
                ? "STREAK: " + scoreService.CurrentStreak
                : "";
        }

        if (gameOverScoreText != null)
            gameOverScoreText.text = "SCORE: " + scoreService.CurrentScore;

        if (scoreService.CurrentStreak > previousStreak &&
            scoreService.CurrentStreak > 0)
        {
            ShowPerfect();
        }

        previousStreak = scoreService.CurrentStreak;
    }

    private void ShowPerfect()
    {
        if (perfectImage == null)
            return;

        if (perfectCoroutine != null)
            StopCoroutine(perfectCoroutine);

        perfectCoroutine = StartCoroutine(PerfectAnimation());
    }

    private IEnumerator PerfectAnimation()
    {
        perfectImage.gameObject.SetActive(true);
        perfectImage.transform.localScale = Vector3.one * 1.4f;

        float elapsed = 0f;
        float duration = 0.2f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float scale = Mathf.Lerp(
                1.4f,
                1f,
                elapsed / duration
            );

            perfectImage.transform.localScale =
                Vector3.one * scale;

            yield return null;
        }

        perfectImage.transform.localScale = Vector3.one;

        yield return new WaitForSecondsRealtime(perfectDuration);

        perfectImage.gameObject.SetActive(false);
        perfectCoroutine = null;
    }
}
