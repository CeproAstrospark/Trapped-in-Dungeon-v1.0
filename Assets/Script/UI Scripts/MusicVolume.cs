using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicVolume : MonoBehaviour
{
    private AudioSource source;
    private float baseVolume = 1f;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        baseVolume = source.volume;
        Apply();
    }

    private void OnEnable()
    {
        VolumeSettings.OnChanged += Apply;
        Apply();
    }

    private void OnDisable()
    {
        VolumeSettings.OnChanged -= Apply;
    }

    private void Apply()
    {
        if (source != null) source.volume = baseVolume * VolumeSettings.Music;
    }
}
