using System;
using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    public static event Action<int> Landed;
    public static event Action<bool, int> Impacted;
    public static event Action<Vector3, Vector3, bool, int> Hit;

    [SerializeField] private float dragCoefficient = 0.002f;
    [SerializeField] private bool alignToVelocity = true;
    [SerializeField] private Vector3 modelForwardEuler = Vector3.zero;

    private Rigidbody body;
    private Vector3 windVelocity;
    private Quaternion modelOffset;
    private Quaternion lastFlightRotation;
    private bool stuck;
    private bool reported;

    public bool IsStuck => stuck;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        windVelocity = WindManager.Instance != null ? WindManager.Instance.Velocity : Vector3.zero;
        modelOffset = Quaternion.Euler(modelForwardEuler);
        lastFlightRotation = transform.rotation;
        ArrowVisual.Dress(gameObject);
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

        ContactPoint contact = collision.GetContact(0);
        TargetScorer scorer = collision.collider.GetComponentInParent<TargetScorer>();
        int ring = scorer != null ? scorer.Evaluate(contact.point) : 0;

        TargetMover mover = collision.collider.GetComponentInParent<TargetMover>();
        if (mover != null) transform.SetParent(mover.transform, true);

        Impacted?.Invoke(scorer != null, ring);
        Hit?.Invoke(contact.point, contact.normal, scorer != null, ring);
        Report(ring);
    }

    private void OnDestroy()
    {
        if (!stuck && gameObject.scene.isLoaded) Report(0);
    }

    private void Report(int ring)
    {
        if (reported) return;
        reported = true;
        Landed?.Invoke(ring);
    }
}
