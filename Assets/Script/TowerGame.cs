
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class TowerGame : MonoBehaviour
{
    [SerializeField] private CanvasGroup gameOverCanvasGroup;
    [SerializeField] private float gameOverAnimationDuration = 0.3f;

    [Header("Game References")]
    [SerializeField] private BlockSpawner blockSpawner;
    [SerializeField] private SaveService saveService;

    [Header("Pause UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private CanvasGroup pauseCanvasGroup;

    [Header("Game Over UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverScoreText;

    public GameState State { get; private set; }

    private void Awake()
    {
        Application.targetFrameRate = 60;
        Time.fixedDeltaTime = 0.02f;
        Time.timeScale = 1f;

        State = GameState.Boot;
    }

    private void Start()
    {
        State = GameState.Playing;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    private void Update()
    {
        if (State != GameState.Playing)
            return;

        if (blockSpawner != null && blockSpawner.IsGameEnded)
        {
            ShowGameOver();
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            OnTap();
        }
    }

    private void OnTap()
    {
        if (blockSpawner != null)
            blockSpawner.Drop();
    }

    public void PauseGame()
{
    if (State != GameState.Playing)
        return;

    State = GameState.Paused;
    Time.timeScale = 0f;

    if (pausePanel != null)
        pausePanel.SetActive(true);

    if (pauseCanvasGroup != null)
    {
        pauseCanvasGroup.alpha = 0f;
        pausePanel.transform.localScale = Vector3.one * 0.8f;

        StartCoroutine(PauseAnimation());
    }
}
private IEnumerator PauseAnimation()
{
    float duration = 0.3f;
    float elapsed = 0f;

    Vector3 startScale = Vector3.one * 0.8f;
    Vector3 targetScale = Vector3.one;

    while (elapsed < duration)
    {
        elapsed += Time.unscaledDeltaTime;

        float progress = Mathf.Clamp01(elapsed / duration);

        pauseCanvasGroup.alpha = progress;

        pausePanel.transform.localScale = Vector3.Lerp(
            startScale,
            targetScale,
            progress
        );

        yield return null;
    }

    pauseCanvasGroup.alpha = 1f;
    pausePanel.transform.localScale = targetScale;
}

    public void ResumeGame()
    {
        if (State != GameState.Paused)
            return;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
        State = GameState.Playing;
    }


private void ShowGameOver()
{
    State = GameState.GameOver;
    Time.timeScale = 0f;

    // Simpan High Score
    if (blockSpawner != null && saveService != null)
    {
        saveService.SaveBestScore(blockSpawner.CurrentScore);
    }
    if (gameOverScoreText != null && blockSpawner != null)
    {
    gameOverScoreText.text =
        "SCORE: " + blockSpawner.CurrentScore;
    }

    // Tampilkan Game Over Panel
    if (gameOverPanel != null)
    {
        gameOverPanel.SetActive(true);
    }

    // Jalankan animasi Game Over
    StartCoroutine(GameOverAnimation());

    Debug.Log("GAME OVER PANEL DITAMPILKAN");
}


private IEnumerator GameOverAnimation()
{
    if (gameOverCanvasGroup == null)
        yield break;

    gameOverCanvasGroup.alpha = 0f;

    Vector3 startScale = Vector3.one * 0.8f;
    Vector3 targetScale = Vector3.one;

    gameOverPanel.transform.localScale = startScale;

    float elapsed = 0f;

    while (elapsed < gameOverAnimationDuration)
    {
        elapsed += Time.unscaledDeltaTime;

        float progress = Mathf.Clamp01(
            elapsed / gameOverAnimationDuration
        );

        gameOverCanvasGroup.alpha = progress;

        gameOverPanel.transform.localScale =
            Vector3.Lerp(startScale, targetScale, progress);

        yield return null;
    }

    gameOverCanvasGroup.alpha = 1f;
    gameOverPanel.transform.localScale = targetScale;
}

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}
