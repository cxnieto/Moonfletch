using UnityEngine;

public class TargetMover : MonoBehaviour
{
    [SerializeField] private Vector3 axis = Vector3.right;
    [SerializeField] private float amplitude = 2f;
    [SerializeField] private float cyclesPerSecond = 0.4f;

    private Vector3 origin;
    private float phase;

    public void Configure(Vector3 moveAxis, float moveAmplitude, float speed)
    {
        axis = moveAxis.normalized;
        amplitude = moveAmplitude;
        cyclesPerSecond = speed;
        origin = transform.position;
        phase = Random.value * Mathf.PI * 2f;
    }

    private void Awake()
    {
        origin = transform.position;
    }

    private void Update()
    {
        float offset = Mathf.Sin(Time.time * cyclesPerSecond * Mathf.PI * 2f + phase) * amplitude;
        transform.position = origin + axis * offset;
    }
}
