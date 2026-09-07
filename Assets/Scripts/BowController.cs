using UnityEngine;
using UnityEngine.InputSystem;

public class BowController : MonoBehaviour
{
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float minSpeed = 15f;
    [SerializeField] private float maxSpeed = 70f;
    [SerializeField] private float chargeTime = 1.2f;
    [SerializeField] private AimReticle reticle;

    private float charge;
    private bool charging;

    public float ChargeRatio => charge / chargeTime;
    public float ChargeTime => chargeTime;

    private void Update()
    {
        if (Mouse.current == null) return;

        if (!InputAllowed())
        {
            charging = false;
            charge = 0f;
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            charging = true;
            charge = 0f;
        }

        if (charging && Mouse.current.leftButton.isPressed)
            charge = Mathf.Min(charge + Time.deltaTime, chargeTime);

        if (charging && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            charging = false;

            if (GameManager.Instance == null || GameManager.Instance.TryConsumeArrow())
                Fire();
            else
                charge = 0f;

            if (reticle != null) reticle.ReleaseAim();
        }
    }

    private bool InputAllowed()
    {
        if (GameManager.Instance != null && GameManager.Instance.GameOver) return false;
        if (GameManager.Instance != null && !GameManager.Instance.HasArrows) return false;
        if (KillCam.Instance != null && KillCam.Instance.IsActive) return false;
        return true;
    }

    private void Fire()
    {
        Quaternion rotation = spawnPoint.rotation;

        if (reticle != null)
        {
            Vector2 offset = Random.insideUnitCircle * reticle.SpreadAngle;
            rotation *= Quaternion.Euler(offset.y, offset.x, 0f);
        }

        GameObject arrow = Instantiate(arrowPrefab, spawnPoint.position, rotation);
        arrow.GetComponent<Rigidbody>().linearVelocity =
            rotation * Vector3.forward * Mathf.Lerp(minSpeed, maxSpeed, ChargeRatio);
        charge = 0f;

        if (KillCam.Instance != null) KillCam.Instance.Begin(arrow);
    }
}
