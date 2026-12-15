using UnityEngine;

public static class Sfx
{
    private const int Rate = 44100;
    private const float TwoPi = Mathf.PI * 2f;

    public static AudioClip Twang { get; private set; }
    public static AudioClip Whoosh { get; private set; }
    public static AudioClip Thud { get; private set; }
    public static AudioClip Tock { get; private set; }
    public static AudioClip Chime { get; private set; }
    public static AudioClip DrawCreak { get; private set; }
    public static AudioClip Click { get; private set; }
    public static AudioClip Wind { get; private set; }

    private static System.Random rng;

    public static void Build()
    {
        if (Twang != null) return;
        rng = new System.Random(1337);

        Twang = BuildTwang();
        Whoosh = BuildWhoosh();
        Thud = BuildThud();
        Tock = BuildTock();
        Chime = BuildChime();
        DrawCreak = BuildCreak();
        Click = BuildClick();
        Wind = BuildWind();
    }

    private static float Noise() => (float)(rng.NextDouble() * 2.0 - 1.0);

    private static AudioClip BuildTwang()
    {
        float[] d = new float[(int)(Rate * 0.5f)];
        float phase = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float t = (float)i / Rate;
            float freq = Mathf.Lerp(196f, 118f, Mathf.Clamp01(t / 0.25f));
            phase += TwoPi * freq / Rate;
            float body = (Mathf.Sin(phase) * 0.7f + Mathf.Sin(phase * 2.01f) * 0.22f + Mathf.Sin(phase * 3.02f) * 0.08f)
                         * Mathf.Exp(-t * 8f);
            d[i] = body + Noise() * 0.6f * Mathf.Exp(-t * 120f);
        }
        return Finish("Twang", d);
    }

    private static AudioClip BuildWhoosh()
    {
        float duration = 0.7f;
        float[] d = new float[(int)(Rate * duration)];
        float low = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float t = (float)i / Rate;
            float cutoff = Mathf.Lerp(0.25f, 0.04f, t / duration);
            low += cutoff * (Noise() - low);
            float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / duration));
            d[i] = low * env * env;
        }
        return Finish("Whoosh", d);
    }

    private static AudioClip BuildThud()
    {
        float[] d = new float[(int)(Rate * 0.35f)];
        float phase = 0f;
        float low = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float t = (float)i / Rate;
            phase += TwoPi * Mathf.Lerp(95f, 55f, Mathf.Clamp01(t / 0.2f)) / Rate;
            low += 0.08f * (Noise() - low);
            d[i] = Mathf.Sin(phase) * Mathf.Exp(-t * 14f) + low * 2.5f * Mathf.Exp(-t * 35f);
        }
        return Finish("Thud", d);
    }

    private static AudioClip BuildTock()
    {
        float[] d = new float[(int)(Rate * 0.4f)];
        for (int i = 0; i < d.Length; i++)
        {
            float t = (float)i / Rate;
            float tone = Mathf.Sin(TwoPi * 520f * t) * 0.6f + Mathf.Sin(TwoPi * 790f * t) * 0.3f + Mathf.Sin(TwoPi * 1130f * t) * 0.1f;
            d[i] = tone * Mathf.Exp(-t * 16f) + Noise() * 0.5f * Mathf.Exp(-t * 200f);
        }
        return Finish("Tock", d);
    }

    private static AudioClip BuildChime()
    {
        float[] d = new float[(int)(Rate * 1.6f)];
        float[] freqs = { 880f, 1318.5f, 1760f, 2637f };
        float[] decay = { 2.5f, 3.2f, 4f, 6f };
        float[] gain = { 0.5f, 0.3f, 0.2f, 0.08f };
        for (int i = 0; i < d.Length; i++)
        {
            float t = (float)i / Rate;
            float attack = Mathf.Clamp01(t / 0.005f);
            float s = 0f;
            for (int k = 0; k < freqs.Length; k++) s += Mathf.Sin(TwoPi * freqs[k] * t) * gain[k] * Mathf.Exp(-t * decay[k]);
            d[i] = s * attack;
        }
        return Finish("Chime", d);
    }

    private static AudioClip BuildCreak()
    {
        float duration = 1.2f;
        float[] d = new float[(int)(Rate * duration)];
        float low = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float t = (float)i / Rate;
            low += 0.05f * (Noise() - low);
            float grain = 0.5f + 0.5f * Mathf.Sin(TwoPi * Mathf.Lerp(14f, 26f, t / duration) * t);
            float env = Mathf.Clamp01(t / 0.08f) * Mathf.Lerp(0.4f, 1f, t / duration);
            d[i] = low * grain * env;
        }
        return Finish("DrawCreak", d, 0.6f);
    }

    private static AudioClip BuildClick()
    {
        float[] d = new float[(int)(Rate * 0.06f)];
        for (int i = 0; i < d.Length; i++)
        {
            float t = (float)i / Rate;
            d[i] = Mathf.Sin(TwoPi * 1400f * t) * Mathf.Exp(-t * 70f);
        }
        return Finish("Click", d, 0.5f);
    }

    private static AudioClip BuildWind()
    {
        int length = Rate * 4;
        int fade = Rate / 2;
        float[] raw = new float[length + fade];
        float brown = 0f;
        float low = 0f;
        for (int i = 0; i < raw.Length; i++)
        {
            float t = (float)i / Rate;
            brown = Mathf.Clamp(brown * 0.995f + Noise() * 0.05f, -1f, 1f);
            low += 0.12f * (brown - low);
            raw[i] = low * (0.75f + 0.25f * Mathf.Sin(TwoPi * 0.25f * t));
        }

        float[] d = new float[length];
        for (int i = 0; i < length; i++) d[i] = raw[i];
        for (int i = 0; i < fade; i++)
        {
            float w = (float)i / fade;
            d[i] = raw[i] * w + raw[length + i] * (1f - w);
        }
        return Finish("Wind", d);
    }

    private static AudioClip Finish(string name, float[] data, float peak = 0.9f)
    {
        float max = 0.0001f;
        for (int i = 0; i < data.Length; i++) max = Mathf.Max(max, Mathf.Abs(data[i]));
        float scale = peak / max;
        for (int i = 0; i < data.Length; i++) data[i] *= scale;

        AudioClip clip = AudioClip.Create(name, data.Length, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
