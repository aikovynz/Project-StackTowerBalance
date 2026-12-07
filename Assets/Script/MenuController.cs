
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MenuController : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject playPanel;
    public GameObject settingsPanel;
    public GameObject resetConfirmPanel;

    [Header("Volume Sliders")]
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;

    [Header("High Score")]
    public TMP_Text highScoreText;

    [Header("Credits Panel")]
    public GameObject creditsPanel;

    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            musicVolumeSlider.SetValueWithoutNotify(
                PlayerPrefs.GetFloat("MusicVolume", 1f)
            );

            sfxVolumeSlider.SetValueWithoutNotify(
                PlayerPrefs.GetFloat("SFXVolume", 1f)
            );
        }

        UpdateHighScore();
    }

    public void UpdateHighScore()
    {
        int bestScore =
            PlayerPrefs.GetInt("stacktower.bestScore", 0);

        if (highScoreText != null)
            highScoreText.text = "" + bestScore;
    }

    public void OpenPlayPanel()
    {
        UpdateHighScore();
        playPanel.SetActive(true);
    }

    public void ClosePlayPanel()
    {
        playPanel.SetActive(false);
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void OpenResetConfirm()
    {
        resetConfirmPanel.SetActive(true);
    }

    public void CancelReset()
    {
        resetConfirmPanel.SetActive(false);
    }

    public void ConfirmReset()
    {
        PlayerPrefs.DeleteKey("stacktower.bestScore");
        PlayerPrefs.Save();

        UpdateHighScore();
        resetConfirmPanel.SetActive(false);

        Debug.Log("High Score berhasil direset!");
    }
    public void OpenCredits()
    {
        creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        creditsPanel.SetActive(false);
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game ditutup!");
    }

    public void ChangeMusicVolume(float volume)
    {
        Debug.Log("Slider Music mengirim: " + volume);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(volume);
        }
        else
        {
            Debug.LogError("AudioManager.Instance NULL!");
        }
    }   

    public void ChangeSFXVolume(float volume)
    {
        Debug.Log("Slider SFX mengirim: " + volume);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXVolume(volume);
        }
        else
        {
            Debug.LogError("AudioManager.Instance NULL!");
        }
    }   
}
