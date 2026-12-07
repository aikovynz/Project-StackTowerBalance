
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Background Music")]
    public AudioSource musicSource;
    public AudioSource gameMusicSource;

    [Header("Sound Effects")]
    public AudioSource sfxSource;
    public AudioSource blockDropSource;
    public AudioSource blockLandSource;
    public AudioSource streakSource;

    private const string MUSIC_KEY = "MusicVolume";
    private const string SFX_KEY = "SFXVolume";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;

        // Ambil volume tersimpan.
        // Jika belum ada, gunakan volume default 1.
        float musicVolume = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        float sfxVolume = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        Debug.Log("Music Volume tersimpan: " + musicVolume);
        Debug.Log("SFX Volume tersimpan: " + sfxVolume);

        SetMusicVolume(musicVolume);
        SetSFXVolume(sfxVolume);
    }

    private void Start()
    {
        UpdateBackgroundMusic(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateBackgroundMusic(scene.name);
    }

    private void UpdateBackgroundMusic(string sceneName)
    {
        if (musicSource != null)
            musicSource.Stop();

        if (gameMusicSource != null)
            gameMusicSource.Stop();

        if (sceneName == "Game")
        {
            if (gameMusicSource != null)
                gameMusicSource.Play();
        }
        else if (sceneName == "Menu")
        {
            if (musicSource != null)
                musicSource.Play();
        }
    }

    public void SetMusicVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        if (musicSource != null)
            musicSource.volume = volume;

        if (gameMusicSource != null)
            gameMusicSource.volume = volume;

        PlayerPrefs.SetFloat(MUSIC_KEY, volume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        if (sfxSource != null)
            sfxSource.volume = volume;

        if (blockDropSource != null)
            blockDropSource.volume = volume;

        if (blockLandSource != null)
            blockLandSource.volume = volume;

        if (streakSource != null)
            streakSource.volume = volume;

        PlayerPrefs.SetFloat(SFX_KEY, volume);
        PlayerPrefs.Save();
    }

    public void PlayBlockDrop()
    {
        if (blockDropSource != null)
            blockDropSource.Play();
    }

    public void PlayBlockLand()
    {
        if (blockLandSource != null)
            blockLandSource.Play();
    }

    public void PlayStreak()
    {
        if (streakSource != null)
            streakSource.Play();
    }
}
