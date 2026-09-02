using UnityEngine;

public class WindManager : MonoBehaviour
{
    public static WindManager Instance { get; private set; }

    [SerializeField] private float minWindSpeed = 4f;
    [SerializeField] private float maxWindSpeed = 10f;
    [SerializeField] private float calmChance = 0.25f;

    private Vector3 velocity;

    public Vector3 Velocity => velocity;
    public float LateralSpeed => velocity.x;
    public bool IsCalm => velocity.sqrMagnitude < 0.01f;

    private void Awake()
    {
        Instance = this;
        Generate();
    }

    private void Generate()
    {
        if (Random.value < calmChance)
        {
            velocity = Vector3.zero;
            return;
        }

        float speed = Random.Range(minWindSpeed, maxWindSpeed);
        float sign = Random.value < 0.5f ? -1f : 1f;
        velocity = new Vector3(speed * sign, 0f, 0f);
    }
}
