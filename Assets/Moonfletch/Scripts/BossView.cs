using UnityEngine;

/// One of the big ones. It only sways, winces and falls: where it can be hurt is up to the rules.
public class BossView : MonoBehaviour
{
    [SerializeField] Transform body;
    [Tooltip("How far it goes down when it is beaten")] [SerializeField] float sink = 3f;
    float rise, wince, down = -1f;

    public void Wince() => wince = 1f;
    public void Fall() => down = 0f;

    void Update()
    {
        float t = Time.time;
        rise = Mathf.MoveTowards(rise, 1f, Time.deltaTime * 0.7f);
        wince = Mathf.MoveTowards(wince, 0f, Time.deltaTime * 1.7f);
        if (down >= 0f) down = Mathf.MoveTowards(down, 1f, Time.deltaTime * 0.5f);
        float d = Mathf.Max(0f, down), k = 1f - (1f - rise) * (1f - rise);
        body.localPosition = new Vector3(Mathf.Sin(t * 50f) * wince * 0.12f, (k - 1f) * 9f - d * d * sink, wince * 0.5f);
        body.localRotation = Quaternion.Euler(-wince * 6f - d * d * 70f, Mathf.Sin(t * 0.5f) * 5f, Mathf.Sin(t * 0.8f) * 2f);
        float breath = 1f + Mathf.Sin(t * 1.6f) * 0.012f;
        body.localScale = new Vector3(1f / breath, breath, 1f);
    }
}
