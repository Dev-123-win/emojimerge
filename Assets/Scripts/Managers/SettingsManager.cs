using UnityEngine;

public static class SettingsManager
{
    private const string MUSIC_KEY = "MusicEnabled";
    private const string SFX_KEY = "SFXEnabled";
    private const string HAPTICS_KEY = "HapticsEnabled";
    private const string LOW_POWER_KEY = "LowPowerMode";

    public static bool MusicEnabled
    {
        get => PlayerPrefs.GetInt(MUSIC_KEY, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(MUSIC_KEY, value ? 1 : 0);
            AudioManager.Instance?.ToggleMusic(value);
        }
    }

    public static bool SFXEnabled
    {
        get => PlayerPrefs.GetInt(SFX_KEY, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(SFX_KEY, value ? 1 : 0);
            AudioManager.Instance?.ToggleSFX(value);
        }
    }

    public static bool HapticsEnabled
    {
        get => PlayerPrefs.GetInt(HAPTICS_KEY, 1) == 1;
        set => PlayerPrefs.SetInt(HAPTICS_KEY, value ? 1 : 0);
    }

    public static bool LowPowerMode
    {
        get => PlayerPrefs.GetInt(LOW_POWER_KEY, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(LOW_POWER_KEY, value ? 1 : 0);
            QualityManager.Instance?.SetLowQuality(value);
        }
    }
}
