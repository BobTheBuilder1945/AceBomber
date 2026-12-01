using UnityEngine;
using System.Collections;

public class PlayerAudio : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    [Header("RocketLoop")]
    [SerializeField] private AudioClip rocketLoop;

    [Header("PauseMenu")]
    [SerializeField] private AudioClip pauseOpen;
    [SerializeField] private AudioClip pauseClose;

    private bool isPauseClosing = false;

    public void PlayRocketAudio()
    {
        if (isPauseClosing)
            return;

        if (audioSource.clip == rocketLoop && audioSource.isPlaying)
            return;

        audioSource.clip = rocketLoop;
        audioSource.loop = true;

        if(gameObject.GetComponent<AudioSource>().isActiveAndEnabled) audioSource.Play();
    }

    public void PlayPauseOpenAudio()
    {
        isPauseClosing = false;

        audioSource.Stop();
        audioSource.clip = pauseOpen;
        audioSource.loop = false;
        audioSource.Play();
    }

    public void PlayPauseCloseAudio()
    {
        isPauseClosing = true;

        audioSource.Stop();
        audioSource.clip = pauseClose;
        audioSource.loop = false;
        audioSource.Play();

        StartCoroutine(AllowRocketAudio());
    }

    private IEnumerator AllowRocketAudio()
    {
        yield return new WaitForSecondsRealtime(0.1f);

        isPauseClosing = false;
    }

    public void StopAudio()
    {
        StopAllCoroutines();
        audioSource.Stop();
        isPauseClosing = false;
    }
}