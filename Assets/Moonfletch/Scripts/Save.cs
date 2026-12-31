using Moonfletch.Core;
using UnityEngine;

public static class Save
{
    const string Key = "Moonfletch.Profile";
    static Profile me;

    public static Profile Me => me ??= Read();

    /// A profile that cannot be read starts again instead of keeping the gate closed.
    static Profile Read()
    {
        try
        {
            var p = JsonUtility.FromJson<Profile>(PlayerPrefs.GetString(Key));
            if (p != null && p.moons?.Length == Profile.Total && p.best?.Length == Profile.Total && p.cups?.Length == Profile.Places && p.bosses?.Length == Profile.Places) return p;
        }
        catch (System.ArgumentException e) { Debug.LogWarning("Could not read the profile: " + e.Message); }
        return new Profile();
    }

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

    public static bool Buzz { get => B("Buzz", true); set => B("Buzz", true, value); }
    /// Follows the screen, or runs at 144 at most.
    public static bool Sync { get => B("Sync", true); set { B("Sync", true, value); Pace(); } }
    public static void Pace() { QualitySettings.vSyncCount = Sync ? 1 : 0; Application.targetFrameRate = 144; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget() => me = null;
}
