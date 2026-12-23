using UnityEngine;

/// Sails, flags and bells: something that turns or rocks for ever.
public class Turn : MonoBehaviour
{
    public Vector3 axis = Vector3.forward;
    public float speed = 12f;
    [Tooltip("Zero to turn, or the degrees it rocks to each side")] public float rock;
    Quaternion start;
    float phase;

    void Awake() { start = transform.localRotation; phase = transform.position.x; }
    void Update() => transform.localRotation = start * Quaternion.AngleAxis(rock > 0f ? Mathf.Sin(Time.time * speed + phase) * rock : Time.time * speed, axis);
}
