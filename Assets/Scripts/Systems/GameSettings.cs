using System;
using UnityEngine;

public enum Language { English, Spanish }

public static class GameSettings
{
    private const string VolumeKey = "mf.volume";
    private const string SensitivityKey = "mf.sensitivity";
    private const string InvertKey = "mf.invertY";
    private const string KillCamKey = "mf.killcam";
    private const string LanguageKey = "mf.language";

    public static event Action Changed;

    public static float Volume
    {
        get => PlayerPrefs.GetFloat(VolumeKey, 0.8f);
        set { PlayerPrefs.SetFloat(VolumeKey, Mathf.Clamp01(value)); ApplyAudio(); Changed?.Invoke(); }
    }

    public static float Sensitivity
    {
        get => PlayerPrefs.GetFloat(SensitivityKey, 1f);
        set { PlayerPrefs.SetFloat(SensitivityKey, Mathf.Clamp(value, 0.2f, 3f)); Changed?.Invoke(); }
    }

    public static bool InvertY
    {
        get => PlayerPrefs.GetInt(InvertKey, 0) == 1;
        set { PlayerPrefs.SetInt(InvertKey, value ? 1 : 0); Changed?.Invoke(); }
    }

    public static bool KillCamEnabled
    {
        get => PlayerPrefs.GetInt(KillCamKey, 1) == 1;
        set { PlayerPrefs.SetInt(KillCamKey, value ? 1 : 0); Changed?.Invoke(); }
    }

    public static bool Fullscreen
    {
        get => Screen.fullScreen;
        set { Screen.fullScreen = value; Changed?.Invoke(); }
    }

    public static Language Language
    {
        get => (Language)PlayerPrefs.GetInt(LanguageKey,
            Application.systemLanguage == SystemLanguage.Spanish ? (int)Language.Spanish : (int)Language.English);
        set { PlayerPrefs.SetInt(LanguageKey, (int)value); Changed?.Invoke(); }
    }

    public static void ApplyAudio() => AudioListener.volume = Volume;

    public static void Save() => PlayerPrefs.Save();
}
