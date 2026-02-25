using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class RainSoundController : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource rainAudioSource;

    [Header("Volume Levels")]
    [Range(0f, 1f)] public float smallVolume = 0.2f;
    [Range(0f, 1f)] public float mediumVolume = 0.5f;
    [Range(0f, 1f)] public float largeVolume = 0.8f;

    void Awake()
    {
        if (rainAudioSource == null)
            rainAudioSource = GetComponent<AudioSource>();

        // Start playing (looping rain sound)
        if (!rainAudioSource.isPlaying)
            rainAudioSource.Play();
    }

    // Slider → OnValueChanged(float)
    public void OnSizeChanged(float value)
    {
        int index = Mathf.RoundToInt(value);

        if (index == 0)
            rainAudioSource.volume = smallVolume;
        else if (index == 1)
            rainAudioSource.volume = mediumVolume;
        else if (index == 2)
            rainAudioSource.volume = largeVolume;

        Debug.Log($"[Sound] Volume set to {rainAudioSource.volume}");
    }
}
