using System.Collections.Generic;
using UnityEngine;

/// All the sounds are worked out here. Only the songs are files.
public static class Sfx
{
    const int Rate = 44100;
    static readonly AudioSource[] voices = new AudioSource[8];
    static AudioSource music, last, air, creak;
    static int voice;
    static readonly Dictionary<string, AudioClip> made = new();
    static readonly System.Random rng = new(5);
    static float Tone(float t, float f) => Mathf.Sin(t * Mathf.PI * 2f * f);
    static float Noise() => (float)rng.NextDouble() * 2f - 1f;

    static void Ensure()
    {
        if (music) return;
        var g = new GameObject("Sfx");
        Object.DontDestroyOnLoad(g);
        AudioSource Add(bool loop) { var s = g.AddComponent<AudioSource>(); (s.playOnAwake, s.loop, s.spatialBlend) = (false, loop, 0f); return s; }
        for (int i = 0; i < voices.Length; i++) voices[i] = Add(false);
        music = Add(true);
        last = Add(true);
        g.AddComponent<Ticker>().tick = Turn;
        air = Add(true);
        creak = Add(true);
        float low = 0f, slow = 0f;
        air.clip = Make("air", 4f, (t, k) => { low += (Noise() - low) * 0.02f; slow += (low - slow) * 0.2f; return slow * (2.4f + Tone(t, 0.5f) + 0.6f * Tone(t, 1.25f)) * 1.4f; });
        float c = 0f;
        creak.clip = Make("creak", 1f, (t, k) => { c += (Noise() - c) * 0.3f; float s = Mathf.Repeat(t * 26f, 1f); return (Tone(t, 190f) * 0.4f + c) * Mathf.Exp(-s * 9f) * 0.3f; });
        Levels();
        air.volume = creak.volume = 0f;
        air.Play();
        creak.Play();
    }

    static AudioClip Make(string name, float seconds, System.Func<float, float, float> f)
    {
        if (made.TryGetValue(name, out var old) && old) return old;
        int n = Mathf.CeilToInt(seconds * Rate);
        var data = new float[n];
        for (int i = 0; i < n; i++) data[i] = f(i / (float)Rate, i / (float)n);
        var clip = AudioClip.Create(name, n, 1, Rate, false);
        clip.SetData(data, 0);
        return made[name] = clip;
    }

    static void Play(AudioClip clip, float jitter = 0f, float pitch = 1f, float volume = 1f)
    {
        // each sound on its own voice, so that a thud does not bend a bell
        var source = voices[voice = (voice + 1) % voices.Length];
        source.pitch = pitch + Random.Range(-jitter, jitter);
        source.PlayOneShot(clip, volume);
    }

    static AudioClip song;
    public static void Song(AudioClip clip)
    {
        Ensure();
        if (song == clip && music.isPlaying) return;
        song = clip;
        (last, music) = (music, last);
        music.clip = clip;
        music.volume = 0f;
        if (clip) music.Play(); else music.Stop();
    }

    /// One song leaves while the other comes in.
    static void Turn()
    {
        float d = Time.unscaledDeltaTime * 0.7f;
        music.volume = Mathf.MoveTowards(music.volume, Save.Music * 0.65f * (Time.timeScale > 0f ? 1f : 0.4f), d);
        if (!last.isPlaying) return;
        last.volume = Mathf.MoveTowards(last.volume, 0f, d);
        if (last.volume <= 0f) last.Stop();
    }

    public static void Levels() { Ensure(); foreach (var v in voices) v.volume = Save.Sound; }
    public static void Wind(float speed) { Ensure(); air.volume = Save.Sound * Mathf.Clamp01(speed / 10f) * 0.8f; air.pitch = 0.8f + Mathf.Abs(speed) * 0.04f; }
    public static void Draw(float k) { Ensure(); creak.volume = k <= 0f ? 0f : Save.Sound * 0.25f * (1.1f - k); creak.pitch = 0.8f + k * 0.5f; }

    static void Do(string name, float seconds, System.Func<float, float, float> f, float jitter = 0.05f, float pitch = 1f) { Ensure(); Play(Make(name, seconds, f), jitter, pitch); }

    public static void Loose() => Do("loose", 0.35f, (t, k) => (Tone(t, 118f + 30f * Mathf.Exp(-k * 20f)) * 0.7f + Noise() * Mathf.Exp(-k * 30f)) * Mathf.Exp(-k * 9f) * 0.5f);
    public static void Thud(int ring) => Do("thud", 0.4f, (t, k) => (Tone(t, 95f - 30f * k) + Noise() * Mathf.Exp(-k * 45f) * 0.8f + Tone(t, 420f) * Mathf.Exp(-k * 26f) * 0.4f) * Mathf.Exp(-k * 11f) * 0.6f, 0.04f, 1f + ring * 0.02f);
    public static void Ground() => Do("ground", 0.3f, (t, k) => (Noise() * 0.5f + Tone(t, 70f)) * Mathf.Exp(-k * 14f) * 0.35f);
    public static void Wood() => Do("wood", 0.25f, (t, k) => (Tone(t, 310f) + Tone(t, 507f) * 0.6f) * Mathf.Exp(-k * 16f) * 0.45f);
    public static void Burst() => Do("burst", 0.22f, (t, k) => Noise() * Mathf.Exp(-k * 13f) * 0.55f, 0.15f);
    public static void Bell(int streak) => Do("bell", 1.3f, (t, k) => (Tone(t, 880f) + Tone(t, 1320f) * 0.5f + Tone(t, 2217f) * 0.25f) * Mathf.Exp(-k * 6f) * 0.2f, 0f, 1f + Mathf.Min(streak, 8) * 0.06f);
    public static void Lose() => Do("lose", 0.7f, (t, k) => (Tone(t, Mathf.Lerp(330f, 180f, k)) + 0.4f * Tone(t, Mathf.Lerp(262f, 140f, k))) * (1f - k) * 0.25f, 0f);
    public static void Roar() => Do("roar", 1.2f, (t, k) => (Mathf.Sign(Tone(t, Mathf.Lerp(92f, 48f, k) + 9f * Tone(t, 23f))) * 0.45f + Noise() * 0.4f) * Mathf.Min(1f, k * 10f) * (1f - k) * 0.35f);
    public static void Click() => Do("click", 0.05f, (t, k) => (Noise() * 0.4f + Tone(t, 900f)) * Mathf.Exp(-k * 7f) * 0.2f);
    public static void Page() => Do("page", 0.22f, (t, k) => Noise() * Mathf.Sin(k * Mathf.PI) * 0.1f * (1f + Tone(t, 40f)));
    public static void Moon(int i) => Do("moon", 0.9f, (t, k) => (Tone(t, 659f) + 0.5f * Tone(t, 988f) + 0.2f * Tone(t, 1976f)) * Mathf.Exp(-k * 6f) * 0.22f, 0f, 1f + i * 0.125f);
    public static void Coin() => Do("coin", 0.5f, (t, k) => (Tone(t, k < 0.2f ? 1480f : 1976f) + 0.3f * Tone(t, 3950f)) * Mathf.Exp(-k * 6f) * 0.2f, 0f);
    public static void Won() => Do("won", 1.8f, (t, k) => { float f = k < 0.12f ? 392f : k < 0.24f ? 523f : k < 0.36f ? 659f : 784f; return (Tone(t, f) + 0.5f * Tone(t, f * 1.5f) + 0.25f * Tone(t, f * 2f)) * (k < 0.36f ? 1f : 1f - (k - 0.36f) / 0.64f) * 0.18f; }, 0f);
}
