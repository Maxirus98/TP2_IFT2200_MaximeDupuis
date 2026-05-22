using System;
using UnityEngine;

public static class AudioEvents
{
    public static Action<AudioClip> OnPlayAudio;
} 

public class AudioManager : MonoBehaviour
{
    private AudioSource audioSource;
    private const float MIN_PITCH = 0.90f;
    private const float MAX_PITCH = 1.05f;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        AudioEvents.OnPlayAudio += PlayOneShot;
    }

    public void PlayOneShot(AudioClip clip)
    {
        audioSource.pitch = UnityEngine.Random.Range(MIN_PITCH, MAX_PITCH);
        audioSource.PlayOneShot(clip);
    }

    private void OnDisable()
    {
        AudioEvents.OnPlayAudio -= PlayOneShot;
    }
}
