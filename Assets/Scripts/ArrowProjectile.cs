using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    [SerializeField] private float dragCoefficient = 0.002f;
    [SerializeField] private bool alignToVelocity = true;
    [SerializeField] private Vector3 modelForwardEuler = Vector3.zero;

    private Rigidbody body;
    private Vector3 windVelocity;
    private Quaternion modelOffset;
    private Quaternion lastFlightRotation;
    private bool stuck;

    public bool IsStuck => stuck;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        windVelocity = WindManager.Instance != null ? WindManager.Instance.Velocity : Vector3.zero;
        modelOffset = Quaternion.Euler(modelForwardEuler);
        lastFlightRotation = transform.rotation;
    }

    private void FixedUpdate()
    {
        if (stuck) return;

        Vector3 relative = body.linearVelocity - windVelocity;
        float relativeSpeed = relative.magnitude;

        if (relativeSpeed > 0.01f)
        {
            body.AddForce(-dragCoefficient * relativeSpeed * relative, ForceMode.Force);

            if (alignToVelocity)
            {
                lastFlightRotation = Quaternion.LookRotation(relative) * modelOffset;
                body.angularVelocity = Vector3.zero;
                body.MoveRotation(lastFlightRotation);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (stuck) return;
        stuck = true;

        if (alignToVelocity) transform.rotation = lastFlightRotation;

        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = true;
    }
}
