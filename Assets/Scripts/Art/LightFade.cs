using UnityEngine;

public class LightFade : MonoBehaviour
{
    private Light lightSource;
    private float start;
    private float duration;
    private float time;

    public void Begin(float intensity, float seconds)
    {
        lightSource = GetComponent<Light>();
        start = intensity;
        duration = Mathf.Max(seconds, 0.01f);
    }

    private void Update()
    {
        time += Time.deltaTime;
        float t = time / duration;
        lightSource.intensity = start * (1f - t) * (1f - t);
        if (t >= 1f) Destroy(gameObject);
    }
}
