using UnityEngine;

public class KillCam : MonoBehaviour
{
    public static KillCam Instance { get; private set; }

    [SerializeField] private Camera mainCamera;
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Transform lookTarget;
    [SerializeField] private float switchDelay = 2f;
    [SerializeField] private float maxDuration = 7f;
    [SerializeField] private float holdAfterImpact = 1.6f;
    [SerializeField] private float restSpeed = 0.75f;
    [SerializeField] private float minAirTime = 0.35f;
    [SerializeField] private float turnSpeed = 8f;
    [SerializeField] private float skipGrace = 0.15f;

    private Transform arrow;
    private Rigidbody arrowBody;
    private bool active;
    private bool switched;
    private bool impacted;
    private float elapsed;
    private float switchTimer;
    private float impactTimer;

    public bool IsActive => active;

    private void Awake()
    {
        Instance = this;

        if (targetCamera == null) targetCamera = GetComponent<Camera>();
        if (targetCamera != null) targetCamera.enabled = false;
        if (mainCamera != null) mainCamera.enabled = true;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Relocate(Vector3 delta)
    {
        if (targetCamera != null) targetCamera.transform.position += delta;
    }

    public void Begin(GameObject firedArrow)
    {
        if (mainCamera == null || targetCamera == null || firedArrow == null) return;

        arrow = firedArrow.transform;
        arrowBody = firedArrow.GetComponent<Rigidbody>();
        active = true;
        switched = false;
        impacted = false;
        elapsed = 0f;
        switchTimer = switchDelay;
        impactTimer = 0f;
    }

    private void LateUpdate()
    {
        if (!active) return;

        GameManager gm = GameManager.Instance;
        if (gm != null && gm.GameOver)
        {
            Stop();
            return;
        }
        if (gm != null && gm.Paused) return;

        elapsed += Time.deltaTime;

        if (elapsed > skipGrace && GameInput.Skip.WasPressedThisFrame())
        {
            Stop();
            return;
        }

        if (!switched)
        {
            switchTimer -= Time.deltaTime;
            if (switchTimer > 0f) return;

            switched = true;
            mainCamera.enabled = false;
            targetCamera.enabled = true;
        }

        AimAtAction();

        if (!impacted)
        {
            bool gone = arrow == null;
            bool stopped = arrowBody != null && elapsed > minAirTime &&
                           (arrowBody.isKinematic || arrowBody.linearVelocity.sqrMagnitude < restSpeed * restSpeed);

            if (gone || stopped)
            {
                impacted = true;
                impactTimer = holdAfterImpact;
            }
        }
        else
        {
            impactTimer -= Time.deltaTime;
            if (impactTimer <= 0f)
            {
                Stop();
                return;
            }
        }

        if (elapsed >= maxDuration) Stop();
    }

    private void AimAtAction()
    {
        Vector3 focus;
        if (arrow != null) focus = arrow.position;
        else if (lookTarget != null) focus = lookTarget.position;
        else return;

        Vector3 dir = focus - targetCamera.transform.position;
        if (dir.sqrMagnitude < 0.0001f) return;

        targetCamera.transform.rotation = Quaternion.Slerp(
            targetCamera.transform.rotation,
            Quaternion.LookRotation(dir),
            turnSpeed * Time.deltaTime);
    }

    public void Stop()
    {
        active = false;
        switched = false;
        arrow = null;
        arrowBody = null;
        if (targetCamera != null) targetCamera.enabled = false;
        if (mainCamera != null) mainCamera.enabled = true;
    }
}
