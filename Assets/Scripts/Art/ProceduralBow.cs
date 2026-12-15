using System.Collections.Generic;
using UnityEngine;

public class ProceduralBow : MonoBehaviour
{
    [SerializeField] private Vector3 restPosition = new(0.26f, -0.1f, 0.95f);
    [SerializeField] private Vector3 aimPosition = new(0.4f, -0.28f, 1f);
    [SerializeField] private Vector3 restEuler = new(0f, -4f, -9f);
    [SerializeField] private float limbLength = 0.6f;
    [SerializeField] private float maxDraw = 0.55f;
    [SerializeField] private float reloadDelay = 0.45f;
    [SerializeField] private float reloadDuration = 0.28f;

    private const int LimbSegments = 18;
    private const int Sides = 7;

    private BowController bow;
    private AimReticle reticle;
    private Mesh limbMesh;
    private LineRenderer bowstring;
    private Transform nockedArrow;
    private float draw;
    private float aimBlend;
    private float recoil;
    private float stringWobble;
    private float wobbleTime = 10f;
    private float reloadTimer = -1f;
    private float reload = 1f;
    private float lastDraw = -1f;
    private readonly List<Vector3> path = new();
    private readonly List<float> radii = new();
    private readonly MeshBuilder builder = new(3);

    public static void Attach(Camera view, BowController controller, AimReticle aim)
    {
        if (view == null || controller == null) return;

        Transform legacy = view.transform.Find("Bow");
        if (legacy != null)
            foreach (Renderer r in legacy.GetComponentsInChildren<Renderer>(true)) r.enabled = false;

        view.nearClipPlane = Mathf.Min(view.nearClipPlane, 0.05f);

        var go = new GameObject("ProceduralBow");
        go.transform.SetParent(view.transform, false);
        var procedural = go.AddComponent<ProceduralBow>();
        procedural.bow = controller;
        procedural.reticle = aim;
    }

    private void Start()
    {
        var limbs = new GameObject("Limbs");
        limbs.transform.SetParent(transform, false);
        limbMesh = new Mesh { name = "BowLimbs" };
        limbMesh.MarkDynamic();
        limbs.AddComponent<MeshFilter>().sharedMesh = limbMesh;
        var limbRenderer = limbs.AddComponent<MeshRenderer>();
        limbRenderer.sharedMaterials = ArtLibrary.Get(ArtLibrary.Wood, ArtLibrary.Leather, ArtLibrary.Metal);
        limbRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        var stringObject = new GameObject("Bowstring");
        stringObject.transform.SetParent(transform, false);
        bowstring = stringObject.AddComponent<LineRenderer>();
        bowstring.useWorldSpace = false;
        bowstring.positionCount = 3;
        bowstring.widthMultiplier = 0.0035f;
        bowstring.numCapVertices = 2;
        bowstring.sharedMaterial = ArtLibrary.Get(ArtLibrary.Bowstring);
        bowstring.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        nockedArrow = ArrowVisual.Create(transform, "NockedArrow").transform;

        BowController.Released += OnReleased;
        BowController.DrawStarted += OnDrawStarted;
        transform.localPosition = restPosition;
        transform.localRotation = Quaternion.Euler(restEuler);
    }

    private void OnDestroy()
    {
        BowController.Released -= OnReleased;
        BowController.DrawStarted -= OnDrawStarted;
    }

    private void OnReleased(float power)
    {
        recoil = Mathf.Lerp(0.4f, 1f, power);
        stringWobble = draw * 0.6f + 0.02f;
        wobbleTime = 0f;
        reload = 0f;
        reloadTimer = GameManager.Instance == null || GameManager.Instance.HasArrows ? reloadDelay : -1f;
        nockedArrow.gameObject.SetActive(false);
    }

    private void OnDrawStarted()
    {
        if (!nockedArrow.gameObject.activeSelf) StartReload();
    }

    private void StartReload()
    {
        reloadTimer = -1f;
        reload = 0f;
        nockedArrow.gameObject.SetActive(true);
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        float targetDraw = bow != null ? Mathf.Clamp01(bow.ChargeRatio) : 0f;
        draw = Mathf.MoveTowards(draw, targetDraw, dt * (targetDraw > draw ? 3f : 10f));

        aimBlend = Mathf.MoveTowards(aimBlend, reticle != null && reticle.IsAiming ? 1f : 0f, dt * 5f);
        recoil = Mathf.MoveTowards(recoil, 0f, dt * 4f);
        wobbleTime += dt;

        if (reloadTimer >= 0f)
        {
            reloadTimer -= dt;
            if (reloadTimer < 0f) StartReload();
        }
        reload = Mathf.MoveTowards(reload, 1f, dt / reloadDuration);

        float t = Time.time;
        Vector3 sway = new Vector3(Mathf.Sin(t * 1.3f) * 0.004f, Mathf.Sin(t * 2.1f) * 0.003f, 0f);
        float tension = draw > 0.98f ? (Mathf.PerlinNoise(t * 9f, 0.3f) - 0.5f) * 0.004f : 0f;
        float kick = Mathf.Sin(recoil * Mathf.PI) * recoil;

        transform.localPosition = Vector3.Lerp(restPosition, aimPosition, aimBlend) + sway
                                  + new Vector3(tension, tension, 0.05f * kick);
        transform.localRotation = Quaternion.Euler(restEuler + new Vector3(-7f * kick, 0f, 0f));

        if (Mathf.Abs(draw - lastDraw) > 0.0005f || wobbleTime < 1f)
        {
            RebuildLimbs(out Vector3 top, out Vector3 bottom);
            UpdateString(top, bottom);
            lastDraw = draw;
        }
    }

    private void RebuildLimbs(out Vector3 topTip, out Vector3 bottomTip)
    {
        builder.Clear();
        float bend = draw;

        topTip = BuildLimb(builder, 1f, bend);
        bottomTip = BuildLimb(builder, -1f, bend);

        builder.Tube(new List<Vector3> { new(0, -0.11f, 0.004f), new(0, 0f, 0.012f), new(0, 0.11f, 0.004f) },
                     new List<float> { 0.021f, 0.026f, 0.021f }, 10, 1);
        builder.Tube(new List<Vector3> { new(0, 0.112f, 0.004f), new(0, 0.122f, 0.002f) },
                     new List<float> { 0.023f, 0.022f }, 10, 2);
        builder.Tube(new List<Vector3> { new(0, -0.122f, 0.002f), new(0, -0.112f, 0.004f) },
                     new List<float> { 0.022f, 0.023f }, 10, 2);

        builder.Apply(limbMesh);
    }

    private Vector3 BuildLimb(MeshBuilder target, float side, float bend)
    {
        path.Clear();
        radii.Clear();

        for (int i = 0; i <= LimbSegments; i++)
        {
            float u = (float)i / LimbSegments;
            float y = 0.1f + u * limbLength * (1f - 0.06f * bend);
            float z = -u * u * (0.08f + 0.1f * bend);
            z += Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.82f, 1f, u)) * (0.06f - 0.02f * bend);
            path.Add(new Vector3(0f, y * side, z));
            radii.Add(Mathf.Lerp(0.019f, 0.0075f, u));
        }

        target.Tube(path, radii, Sides, 0);
        return path[path.Count - 1];
    }

    private void UpdateString(Vector3 top, Vector3 bottom)
    {
        Vector3 rest = (top + bottom) * 0.5f;
        float wobble = stringWobble * Mathf.Exp(-wobbleTime * 10f) * Mathf.Sin(wobbleTime * 70f);
        Vector3 nock = rest + new Vector3(0f, 0f, -draw * maxDraw + wobble);

        bowstring.SetPosition(0, top);
        bowstring.SetPosition(1, nock);
        bowstring.SetPosition(2, bottom);

        if (nockedArrow.gameObject.activeSelf)
        {
            float slide = 1f - Mathf.SmoothStep(0f, 1f, reload);
            nockedArrow.localPosition = nock + new Vector3(-0.018f, -0.22f * slide, 0f);
            nockedArrow.localRotation = Quaternion.Euler(-8f * slide, 0f, 0f);
        }
    }
}
