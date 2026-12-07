
using UnityEngine;

public class ButtonClickSound : MonoBehaviour
{
    public void PlayClickSound()
    {
        if (AudioManager.Instance != null &&
            AudioManager.Instance.sfxSource != null)
        {
            AudioManager.Instance.sfxSource.Play();
        }
    }
}

