using UnityEngine;

/// The bow in the hand: bends, kicks and gets the next arrow.
public class BowRig : MonoBehaviour
{
    static readonly Vector3 rest = new(0.26f, -0.1f, 0.95f), aimed = new(0.4f, -0.28f, 1f), tilt = new(0f, -4f, -9f);

    [SerializeField] SkinnedMeshRenderer limbs;
    [SerializeField] LineRenderer cord;
    [SerializeField] Transform arrow;
    [Tooltip("Top end of the cord, loose and at full draw")] [SerializeField] Vector3 tip, tipDrawn;
    [Tooltip("The arbalest lies on its side")] [SerializeField] bool flat;

    float draw, focus, kick, hum, humTime = 9f, load = 1f, wait = -1f;

    public void Set(float charge, bool aiming, bool more)
    {
        float dt = Time.deltaTime, t = Time.time;
        draw = Mathf.MoveTowards(draw, charge, dt * (charge > draw ? 3f : 10f));
        focus = Mathf.MoveTowards(focus, aiming ? 1f : 0f, dt * 5f);
        kick = Mathf.MoveTowards(kick, 0f, dt * 4f);
        humTime += dt;
        if (wait >= 0f && (wait -= dt) < 0f && more) { load = 0f; arrow.gameObject.SetActive(true); }
        if (more && !arrow.gameObject.activeSelf && wait < 0f) { load = 0f; arrow.gameObject.SetActive(true); }
        load = Mathf.MoveTowards(load, 1f, dt * 3.5f);
        float tense = draw > 0.98f ? (Mathf.PerlinNoise(t * 9f, 0.3f) - 0.5f) * 0.004f : 0f, k = Mathf.Sin(kick * Mathf.PI) * kick;
        transform.localPosition = Vector3.Lerp(rest, aimed, focus) + new Vector3(Mathf.Sin(t * 1.3f) * 0.004f + tense, Mathf.Sin(t * 2.1f) * 0.003f + tense, 0.05f * k) + (flat ? new Vector3(-0.06f, -0.06f, 0f) : Vector3.zero);
        transform.localRotation = Quaternion.Euler(tilt + new Vector3(-7f * k, 0f, flat ? -72f : 0f));
        limbs.SetBlendShapeWeight(0, draw * 100f);
        Vector3 top = Vector3.Lerp(tip, tipDrawn, draw), low = new(top.x, -top.y, top.z);
        var nock = new Vector3(0f, 0f, top.z - draw * 0.5f + hum * Mathf.Exp(-humTime * 10f) * Mathf.Sin(humTime * 70f));
        cord.SetPosition(0, top);
        cord.SetPosition(1, nock);
        cord.SetPosition(2, low);
        float slide = 1f - Mathf.SmoothStep(0f, 1f, load);
        arrow.localPosition = nock + new Vector3(-0.018f, -0.22f * slide, 0f);
        arrow.localRotation = Quaternion.Euler(-8f * slide, 0f, 0f);
    }

    public void Loose(float power)
    {
        kick = Mathf.Lerp(0.4f, 1f, power);
        hum = draw * 0.6f + 0.02f;
        humTime = 0f;
        wait = 0.45f;
        arrow.gameObject.SetActive(false);
    }
}
