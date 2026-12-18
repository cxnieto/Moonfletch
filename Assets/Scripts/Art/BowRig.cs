using UnityEngine;

public class BowRig : MonoBehaviour
{
    [SerializeField] private Vector3 restPosition = new(0.26f, -0.1f, 0.95f);
    [SerializeField] private Vector3 aimPosition = new(0.4f, -0.28f, 1f);
    [SerializeField] private Vector3 restEuler = new(0f, -4f, -9f);
    [SerializeField] private float maxDraw = 0.55f;
    [SerializeField] private float reloadDelay = 0.45f;
    [SerializeField] private float reloadDuration = 0.28f;

    private static readonly Vector3 TipRest = new(0f, 0.7f, -0.02f);
    private static readonly Vector3 TipDrawn = new(0f, 0.664f, -0.14f);

    private BowController bow;
    private AimReticle reticle;
    private SkinnedMeshRenderer limbs;
    private LineRenderer bowstring;
    private Transform nockedArrow;
    private float draw, aimBlend, recoil, stringWobble, wobbleTime = 10f, reloadTimer = -1f, reload = 1f;

    public static void Attach(Camera view, BowController controller, AimReticle aim)
    {
        if (view == null || controller == null) return;

        Transform legacy = view.transform.Find("Bow");
        if (legacy != null)
            foreach (Renderer r in legacy.GetComponentsInChildren<Renderer>(true)) r.enabled = false;

        view.nearClipPlane = Mathf.Min(view.nearClipPlane, 0.05f);
        var rig = new GameObject("Bow Rig").AddComponent<BowRig>();
        rig.transform.SetParent(view.transform, false);
        rig.bow = controller;
        rig.reticle = aim;
    }

    private void Start()
    {
        GameObject model = Instantiate(Resources.Load<GameObject>("Models/Bow"), transform, false);
        model.name = "Bow";
        MeshFilter filter = model.GetComponentInChildren<MeshFilter>();
        GameObject body = filter.gameObject;
        Mesh mesh = filter.sharedMesh;
        DestroyImmediate(body.GetComponent<MeshRenderer>());
        DestroyImmediate(filter);
        limbs = body.AddComponent<SkinnedMeshRenderer>();
        limbs.sharedMesh = mesh;
        limbs.sharedMaterial = ArtLibrary.Get(ArtLibrary.Palette);
        limbs.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        limbs.updateWhenOffscreen = true;

        bowstring = new GameObject("Bowstring").AddComponent<LineRenderer>();
        bowstring.transform.SetParent(transform, false);
        bowstring.useWorldSpace = false;
        bowstring.positionCount = 3;
        bowstring.widthMultiplier = 0.004f;
        bowstring.numCapVertices = 2;
        bowstring.sharedMaterial = ArtLibrary.Get(ArtLibrary.Bowstring);
        bowstring.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        nockedArrow = ArrowVisual.Create(transform, "Nocked Arrow").transform;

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
        Vector3 sway = new(Mathf.Sin(t * 1.3f) * 0.004f, Mathf.Sin(t * 2.1f) * 0.003f, 0f);
        float tension = draw > 0.98f ? (Mathf.PerlinNoise(t * 9f, 0.3f) - 0.5f) * 0.004f : 0f;
        float kick = Mathf.Sin(recoil * Mathf.PI) * recoil;
        transform.localPosition = Vector3.Lerp(restPosition, aimPosition, aimBlend) + sway + new Vector3(tension, tension, 0.05f * kick);
        transform.localRotation = Quaternion.Euler(restEuler + new Vector3(-7f * kick, 0f, 0f));

        if (limbs) limbs.SetBlendShapeWeight(0, draw * 100f);
        UpdateString();
    }

    private void UpdateString()
    {
        Vector3 top = Vector3.Lerp(TipRest, TipDrawn, draw), bottom = new(top.x, -top.y, top.z);
        float wobble = stringWobble * Mathf.Exp(-wobbleTime * 10f) * Mathf.Sin(wobbleTime * 70f);
        Vector3 nock = new(0f, 0f, top.z - draw * maxDraw + wobble);
        bowstring.SetPosition(0, top);
        bowstring.SetPosition(1, nock);
        bowstring.SetPosition(2, bottom);

        if (!nockedArrow.gameObject.activeSelf) return;
        float slide = 1f - Mathf.SmoothStep(0f, 1f, reload);
        nockedArrow.localPosition = nock + new Vector3(-0.018f, -0.22f * slide, 0f);
        nockedArrow.localRotation = Quaternion.Euler(-8f * slide, 0f, 0f);
    }
}
