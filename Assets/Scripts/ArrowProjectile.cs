using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    [SerializeField] private float dragCoefficient = 0.0002f;
    [SerializeField] private bool alignToVelocity = true;

    private Rigidbody body;
    private bool stuck;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (stuck) return;

        Vector3 v = body.linearVelocity;
        float speed = v.magnitude;

        if (speed > 0.01f)
        {
            body.AddForce(-dragCoefficient * speed * v, ForceMode.Force);

            if (alignToVelocity)
                body.MoveRotation(Quaternion.LookRotation(v));
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        stuck = true;
        body.isKinematic = true;
        transform.SetParent(collision.transform);
    }
}
