using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource sfxSource;
    public AudioClip jumpClip;
    public AudioClip fallClip;
    public AudioClip goalClip;
    public AudioClip clickClip;

    void OnEnable()
    {
        GameManager.OnJump += PlayJump;
        GameManager.OnRespawn += PlayFall;
        GameManager.OnLevelComplete += PlayGoal;
    }

    void OnDisable()
    {
        GameManager.OnJump -= PlayJump;
        GameManager.OnRespawn -= PlayFall;
        GameManager.OnLevelComplete -= PlayGoal;
    }

    void PlayJump() { Play(jumpClip); }
    void PlayFall() { Play(fallClip); }
    void PlayGoal() { Play(goalClip); }
    public void PlayClick() { Play(clickClip); }   // use on buttons

    void Play(AudioClip clip)
    {
        if (clip != null && sfxSource != null) sfxSource.PlayOneShot(clip);
    }
}