using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AimReticle : MonoBehaviour
{
    [SerializeField] private GameObject reticleRoot;
    [SerializeField] private Image vignetteImage;
    [SerializeField] private BowController bow;

    [SerializeField] private float zoomFov = 32f;
    [SerializeField] private float dollyDistance = 0.8f;

    [SerializeField] private float minSpread = 0.08f;
    [SerializeField] private float focusWeight = 1f;
    [SerializeField] private float holdWeight = 1f;
    [SerializeField] private float driftWeight = 1f;
    [SerializeField] private float fallbackChargeTime = 1.2f;
    [SerializeField] private float releaseSpeed = 3f;

    [SerializeField] private float maxSpreadAngle = 1.2f;
    [SerializeField] private float minRadius = 0.06f;
    [SerializeField] private float maxRadius = 0.24f;

    private Camera cam;
    private Material vignette;
    private float defaultFov;
    private Vector3 basePosition;
    private float aimTime;
    private float spread = 1f;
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

        if (reticleRoot != null) reticleRoot.SetActive(false);
    }

    private void Update()
    {
        bool blocked = GameManager.Instance != null && GameManager.Instance.GameOver;

        if (blocked || Mouse.current == null)
            aiming = false;
        else
            aiming = Mouse.current.rightButton.isPressed;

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

        float zoomT = Mathf.InverseLerp(1f, minSpread, spread);

        if (cam != null)
            cam.fieldOfView = Mathf.Lerp(defaultFov, zoomFov, zoomT);

        transform.localPosition = basePosition + Vector3.forward * (dollyDistance * zoomT);

        UpdateVisual();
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

    private void UpdateVisual()
    {
        bool show = aiming || spread < 0.999f;
        if (reticleRoot != null && reticleRoot.activeSelf != show)
            reticleRoot.SetActive(show);

        if (vignette == null) return;

        vignette.SetFloat("_Radius", Mathf.Lerp(minRadius, maxRadius, spread));
        vignette.SetFloat("_Aspect", (float)Screen.width / Screen.height);
    }
}
