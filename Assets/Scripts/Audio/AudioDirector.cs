using UnityEngine;

public class AudioDirector : MonoBehaviour
{
    private const int VoiceCount = 8;

    private static AudioDirector instance;

    private AudioSource[] voices;
    private AudioSource windSource;
    private AudioSource drawSource;
    private int nextVoice;
    private float windTarget = 0.12f;

    public static void Ensure()
    {
        if (instance != null) return;
        var go = new GameObject("AudioDirector");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<AudioDirector>();
    }

    public static void Play(AudioClip clip, float volume = 1f, float pitch = 1f)
    {
        if (instance == null || clip == null) return;

        AudioSource source = instance.voices[instance.nextVoice];
        instance.nextVoice = (instance.nextVoice + 1) % VoiceCount;
        source.clip = clip;
        source.volume = volume;
        source.pitch = pitch;
        source.Play();
    }

    public static void Click() => Play(Sfx.Click, 0.45f, Random.Range(0.95f, 1.05f));

    public static void SetWind(float strength01)
    {
        if (instance != null) instance.windTarget = Mathf.Lerp(0.06f, 0.5f, Mathf.Clamp01(strength01));
    }

    private void Awake()
    {
        Sfx.Build();

        voices = new AudioSource[VoiceCount];
        for (int i = 0; i < VoiceCount; i++) voices[i] = NewSource();

        windSource = NewSource();
        windSource.clip = Sfx.Wind;
        windSource.loop = true;
        windSource.volume = 0f;
        windSource.Play();

        drawSource = NewSource();
        drawSource.clip = Sfx.DrawCreak;

        BowController.DrawStarted += OnDrawStarted;
        BowController.DrawCancelled += OnDrawCancelled;
        BowController.Released += OnReleased;
        ArrowProjectile.Impacted += OnImpacted;
    }

    private void OnDestroy()
    {
        BowController.DrawStarted -= OnDrawStarted;
        BowController.DrawCancelled -= OnDrawCancelled;
        BowController.Released -= OnReleased;
        ArrowProjectile.Impacted -= OnImpacted;
        if (instance == this) instance = null;
    }

    private void Update()
    {
        windSource.volume = Mathf.MoveTowards(windSource.volume, windTarget, Time.unscaledDeltaTime * 0.4f);
    }

    private AudioSource NewSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        return source;
    }

    private void OnDrawStarted()
    {
        drawSource.pitch = Random.Range(0.92f, 1.08f);
        drawSource.volume = 0.35f;
        drawSource.Play();
    }

    private void OnDrawCancelled() => drawSource.Stop();

    private void OnReleased(float power)
    {
        drawSource.Stop();
        Play(Sfx.Twang, Mathf.Lerp(0.55f, 1f, power), Random.Range(0.96f, 1.04f));
        Play(Sfx.Whoosh, Mathf.Lerp(0.2f, 0.55f, power), Mathf.Lerp(0.9f, 1.15f, power));
    }

    private void OnImpacted(bool hitTarget, int ring)
    {
        if (!hitTarget)
        {
            Play(Sfx.Thud, 0.8f, Random.Range(0.9f, 1.1f));
            return;
        }

        Play(Sfx.Tock, 0.9f, 0.9f + ring * 0.02f);
        if (ring >= 10) Play(Sfx.Chime, 0.7f);
    }
}
