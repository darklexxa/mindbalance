using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public AudioClip gameMusic;
    public AudioClip winMusic;
    public AudioSource source;

    public AudioClip clickSound;
    public AudioClip hitSound;
    public AudioClip gameOverSound;
    public AudioClip buttonSound;

    private void Awake()
    {
        Instance = this;
    }

    public void PlayClick()
    {
        source.PlayOneShot(clickSound, 1f);
    }

    public void PlayHit()
    {
        source.PlayOneShot(hitSound, 1f);
    }

    public void PlayGameOver()
    {
        source.PlayOneShot(gameOverSound);
    }

    public void PlayButton()
    {
        source.PlayOneShot(buttonSound, 0.7f);
    }
    public void PlayGameMusic()
    {
        source.clip = gameMusic;
        source.loop = true;
        source.volume = 0.1f;
        source.Play();
    }

    public void PlayWinMusic()
    {
        source.Stop();
        source.clip = winMusic;
        source.loop = false;
        source.volume = 0.5f;
        source.Play();
    }
}