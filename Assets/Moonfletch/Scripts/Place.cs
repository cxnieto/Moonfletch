using UnityEngine;

/// The root of a place's scene.
public class Place : MonoBehaviour
{
    [SerializeField] PlaceCard card;
    [SerializeField] Light moon;
    [Tooltip("Where the big one stands. It is empty until its stage")] [SerializeField] Transform den;

    public static Place Here { get; private set; }
    public PlaceCard Card => card;
    public Transform Den => den;

    void Awake()
    {
        Here = this;
        Look();
        Fx.Create("Flecks", new Vector3(0f, card.fleckFall > 0f ? 7f : 1.6f, 22f), Quaternion.identity, new Fx.Spec
        {
            colorA = card.fleck, colorB = Color.Lerp(card.fleck, Color.white, 0.4f), loop = true, prewarm = true, rate = card.fleckRate, lifetime = 8f, speed = 0.15f, size = card.fleckSize,
            gravity = card.fleckFall, shape = ParticleSystemShapeType.Box, boxSize = new Vector3(44f, card.fleckFall > 0f ? 3f : 2.6f, 44f), noise = 0.5f, additive = true, maxParticles = 600
        }, transform);
    }

    public void Look()
    {
        Shader.SetGlobalColor("_NightInk", card.ink.linear);
        Shader.SetGlobalColor("_NightPaper", card.paper.linear);
    }

    void OnDestroy()
    {
        if (Here == this) Here = null;
    }
}
