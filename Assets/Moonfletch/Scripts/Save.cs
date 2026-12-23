using Moonfletch.Core;
using UnityEngine;

public static class Save
{
    const string Key = "Moonfletch.Profile";
    static Profile me;

    public static Profile Me => me ??= PlayerPrefs.HasKey(Key) ? JsonUtility.FromJson<Profile>(PlayerPrefs.GetString(Key)) : new Profile();
    public static void Write() { PlayerPrefs.SetString(Key, JsonUtility.ToJson(Me)); PlayerPrefs.Save(); }
    public static void Clear() { me = new Profile(); Write(); }

    static float F(string k, float d) => PlayerPrefs.GetFloat("Moonfletch." + k, d);
    static void F(string k, float d, float v) => PlayerPrefs.SetFloat("Moonfletch." + k, v);
    static bool B(string k, bool d) => PlayerPrefs.GetInt("Moonfletch." + k, d ? 1 : 0) == 1;
    static void B(string k, bool _, bool v) => PlayerPrefs.SetInt("Moonfletch." + k, v ? 1 : 0);

    public static float Music { get => F("Music", 0.6f); set => F("Music", 0f, value); }
    public static float Sound { get => F("Sound", 0.8f); set => F("Sound", 0f, value); }
    public static float Speed { get => F("Speed", 1f); set => F("Speed", 0f, value); }
    public static bool Invert { get => B("Invert", false); set => B("Invert", false, value); }
    /// Follow the arrow to the mark.
    public static bool Follow { get => B("Follow", true); set => B("Follow", false, value); }
    /// Fewer lines moving over the picture.
    public static bool Calm { get => B("Calm", false); set => B("Calm", false, value); }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget() => me = null;
}
