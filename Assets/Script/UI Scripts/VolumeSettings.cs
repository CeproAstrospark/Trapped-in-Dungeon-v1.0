using System;
using UnityEngine;

public static class VolumeSettings
{
    private const string MusicKey = "MusicVolume";
    private const string SfxKey = "SfxVolume";
    private const float DefaultVolume = 0.8f;

    public static event Action OnChanged;

    public static float Music
    {
        get => PlayerPrefs.GetFloat(MusicKey, DefaultVolume);
        set
        {
            PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(value));
            OnChanged?.Invoke();
        }
    }

    public static float Sfx
    {
        get => PlayerPrefs.GetFloat(SfxKey, DefaultVolume);
        set
        {
            PlayerPrefs.SetFloat(SfxKey, Mathf.Clamp01(value));
            OnChanged?.Invoke();
        }
    }
}
