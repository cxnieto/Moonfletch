using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    [SerializeField] private float dragCoefficient = 0.002f;
    [SerializeField] private bool alignToVelocity = true;

    private Rigidbody body;
    private Vector3 windVelocity;
    private bool stuck;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        windVelocity = WindManager.Instance != null ? WindManager.Instance.Velocity : Vector3.zero;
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
                body.MoveRotation(Quaternion.LookRotation(relative));
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        stuck = true;
        body.isKinematic = true;
        transform.SetParent(collision.transform);
    }
}
