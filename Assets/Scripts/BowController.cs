using System;
using UnityEngine;

public class BowController : MonoBehaviour
{
    public static event Action DrawStarted;
    public static event Action DrawCancelled;
    public static event Action<float> Released;

    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float minSpeed = 15f;
    [SerializeField] private float maxSpeed = 70f;
    [SerializeField] private float chargeTime = 1.2f;
    [SerializeField] private AimReticle reticle;
    [SerializeField] private Transform shooterRoot;

    private Collider[] shooterColliders;
    private float charge;
    private bool charging;

    public float ChargeRatio => charge / chargeTime;
    public float ChargeTime => chargeTime;

    private void Awake()
    {
        shooterColliders = shooterRoot != null
            ? shooterRoot.GetComponentsInChildren<Collider>()
            : Array.Empty<Collider>();
    }

    private void Update()
    {
        if (!InputAllowed())
        {
            if (charging) DrawCancelled?.Invoke();
            charging = false;
            charge = 0f;
            return;
        }

        if (GameInput.Draw.WasPressedThisFrame())
        {
            charging = true;
            charge = 0f;
            DrawStarted?.Invoke();
        }

        if (charging && GameInput.Draw.IsPressed())
            charge = Mathf.Min(charge + Time.deltaTime, chargeTime);

        if (charging && GameInput.Draw.WasReleasedThisFrame())
        {
            charging = false;
            float power = ChargeRatio;

            if (GameManager.Instance == null || GameManager.Instance.TryConsumeArrow())
            {
                Fire();
                Released?.Invoke(power);
            }
            else
            {
                charge = 0f;
                DrawCancelled?.Invoke();
            }

            if (reticle != null) reticle.ReleaseAim();
        }
    }

    private bool InputAllowed()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null && (gm.GameOver || gm.Paused || !gm.HasArrows)) return false;
        if (KillCam.Instance != null && KillCam.Instance.IsActive) return false;
        return true;
    }

    private void Fire()
    {
        Quaternion rotation = spawnPoint.rotation;

        if (reticle != null)
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle * reticle.SpreadAngle;
            rotation *= Quaternion.Euler(offset.y, offset.x, 0f);
        }

        GameObject arrow = Instantiate(arrowPrefab, spawnPoint.position, rotation);

        Collider[] arrowColliders = arrow.GetComponentsInChildren<Collider>();
        for (int i = 0; i < arrowColliders.Length; i++)
            for (int j = 0; j < shooterColliders.Length; j++)
                Physics.IgnoreCollision(arrowColliders[i], shooterColliders[j]);

        arrow.GetComponent<Rigidbody>().linearVelocity =
            rotation * Vector3.forward * Mathf.Lerp(minSpeed, maxSpeed, ChargeRatio);
        charge = 0f;

        if (KillCam.Instance != null && GameSettings.KillCamEnabled) KillCam.Instance.Begin(arrow);
    }
}
