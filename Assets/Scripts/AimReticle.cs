using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class AimReticle : MonoBehaviour
{
    [SerializeField] private GameObject reticleRoot;
    [SerializeField] private Image vignetteImage;

    [SerializeField] private float zoomFov = 32f;

    [SerializeField] private float minSpread = 0.08f;
    [SerializeField] private float focusDuration = 1.0f;
    [SerializeField] private float holdDuration = 0.8f;
    [SerializeField] private float driftDuration = 2.0f;
    [SerializeField] private float releaseSpeed = 3f;

    [SerializeField] private float maxSpreadAngle = 1.2f;
    [SerializeField] private float minRadius = 0.06f;
    [SerializeField] private float maxRadius = 0.24f;

    private Camera cam;
    private Material vignette;
    private float defaultFov;
    private float aimTime;
    private float spread = 1f;
    private bool aiming;

    public float SpreadRatio => spread;
    public float SpreadAngle => spread * maxSpreadAngle;
    public bool IsAiming => aiming;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        if (cam != null) defaultFov = cam.fieldOfView;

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

        if (blocked)
            aiming = false;
        else if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            aiming = true;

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

        if (cam != null)
        {
            float zoomT = Mathf.InverseLerp(1f, minSpread, spread);
            cam.fieldOfView = Mathf.Lerp(defaultFov, zoomFov, zoomT);
        }

        UpdateVisual();
    }

    public void ReleaseAim()
    {
        aiming = false;
    }

    private float EvaluateSpread(float t)
    {
        if (t < focusDuration)
            return Mathf.Lerp(1f, minSpread, t / focusDuration);

        float held = t - focusDuration;
        if (held < holdDuration)
            return minSpread;

        float drift = (held - holdDuration) / driftDuration;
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
