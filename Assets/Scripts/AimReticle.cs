using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class AimReticle : MonoBehaviour
{
    [SerializeField] private GameObject reticleRoot;
    [SerializeField] private Image vignetteImage;
    [SerializeField] private BowController bow;

    [SerializeField] private float zoomFov = 22f;
    [SerializeField] private float dollyDistance = 2.2f;

    [SerializeField] private float minSpread = 0.08f;
    [SerializeField] private float focusWeight = 1f;
    [SerializeField] private float holdWeight = 1f;
    [SerializeField] private float driftWeight = 1f;
    [SerializeField] private float fallbackChargeTime = 1.2f;
    [SerializeField] private float releaseSpeed = 3f;

    [SerializeField] private float maxSpreadAngle = 1.2f;
    [SerializeField] private float minRadius = 0.05f;
    [SerializeField] private float maxRadius = 0.28f;
    [SerializeField] private float vignetteSoftness = 0.06f;
    [SerializeField] private Color vignetteColor = Color.black;
    [SerializeField, Range(0f, 1f)] private float idleDarkness = 0f;
    [SerializeField, Range(0f, 1f)] private float aimDarkness = 0.4f;
    [SerializeField, Range(0f, 1f)] private float focusedDarkness = 0.7f;
    [SerializeField] private float fadeTime = 0.18f;

    [SerializeField] private Volume aimVolume;
    [SerializeField] private float focusDistance = 25f;
    [SerializeField] private float idleAperture = 32f;
    [SerializeField] private float aimAperture = 4f;

    private Camera cam;
    private Material vignette;
    private DepthOfField dof;
    private float defaultFov;
    private Vector3 basePosition;
    private float aimTime;
    private float spread = 1f;
    private float aimBlend;
    private bool aiming;

    public float SpreadRatio => spread;
    public float SpreadAngle => spread * maxSpreadAngle;
    public bool IsAiming => aiming;

    private float CycleUnit => bow != null ? bow.ChargeTime : fallbackChargeTime;
    private float FocusTime => Mathf.Max(CycleUnit * focusWeight, 0.0001f);
    private float HoldTime => Mathf.Max(CycleUnit * holdWeight, 0f);
    private float DriftTime => Mathf.Max(CycleUnit * driftWeight, 0.0001f);

    private void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam != null) defaultFov = cam.fieldOfView;

        basePosition = transform.localPosition;

        if (vignetteImage != null)
        {
            vignette = new Material(vignetteImage.material);
            vignetteImage.material = vignette;
        }

        if (aimVolume != null && aimVolume.profile != null)
            aimVolume.profile.TryGet(out dof);
    }

    private void OnDisable()
    {
        if (dof != null) dof.aperture.value = idleAperture;
    }

    private void OnDestroy()
    {
        if (vignette != null) Destroy(vignette);
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.Paused) return;

        aiming = AimAllowed() && GameInput.Aim.IsPressed();

        if (aiming)
        {
            aimTime += Time.deltaTime;
            spread = EvaluateSpread(aimTime);
        }
        else
        {
            aimTime = 0f;
            spread = Mathf.MoveTowards(spread, 1f, releaseSpeed * Time.deltaTime);
        }

        aimBlend = Mathf.MoveTowards(aimBlend, aiming ? 1f : 0f,
                                     Time.deltaTime / Mathf.Max(fadeTime, 0.0001f));

        float zoomT = Mathf.InverseLerp(1f, minSpread, spread);

        if (cam != null)
            cam.fieldOfView = Mathf.Lerp(defaultFov, zoomFov, zoomT);

        transform.localPosition = basePosition + Vector3.forward * (dollyDistance * zoomT);

        UpdateVisual(zoomT);
    }

    private bool AimAllowed()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null && (gm.GameOver || !gm.HasArrows)) return false;
        if (KillCam.Instance != null && KillCam.Instance.IsActive) return false;
        return true;
    }

    public void ReleaseAim()
    {
        aiming = false;
        aimTime = 0f;
    }

    private float EvaluateSpread(float t)
    {
        float focus = FocusTime;
        if (t < focus)
            return Mathf.Lerp(1f, minSpread, t / focus);

        float held = t - focus;
        if (held < HoldTime)
            return minSpread;

        float drift = (held - HoldTime) / DriftTime;
        return Mathf.Lerp(minSpread, 1f, Mathf.Clamp01(drift));
    }

    private void UpdateVisual(float zoomT)
    {
        bool show = aimBlend > 0.001f;
        if (reticleRoot != null && reticleRoot.activeSelf != show)
            reticleRoot.SetActive(show);

        if (vignette != null)
        {
            float target = Mathf.Lerp(aimDarkness, focusedDarkness, zoomT);

            vignette.SetColor("_Color", vignetteColor);
            vignette.SetFloat("_Radius", Mathf.Lerp(minRadius, maxRadius, spread));
            vignette.SetFloat("_Softness", vignetteSoftness);
            vignette.SetFloat("_Darkness", Mathf.Lerp(idleDarkness, target, aimBlend));
            vignette.SetFloat("_Aspect", (float)Screen.width / Screen.height);
        }

        if (dof != null)
        {
            dof.focusDistance.value = focusDistance;
            dof.aperture.value = Mathf.Lerp(idleAperture, aimAperture, aimBlend);
        }
    }
}
