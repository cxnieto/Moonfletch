using UnityEngine;

public class WindManager : MonoBehaviour
{
    public static WindManager Instance { get; private set; }

    [SerializeField] private float minWindSpeed = 4f;
    [SerializeField] private float maxWindSpeed = 10f;
    [SerializeField] private float calmChance = 0.25f;
    [SerializeField] private float referenceSpeed = 12f;

    private Vector3 velocity;

    public Vector3 Velocity => velocity;
    public float LateralSpeed => velocity.x;
    public bool IsCalm => velocity.sqrMagnitude < 0.01f;
    public float Strength01 => Mathf.Clamp01(velocity.magnitude / referenceSpeed);

    private void Awake()
    {
        Instance = this;
        if (Random.value < calmChance) velocity = Vector3.zero;
        else Generate(minWindSpeed, maxWindSpeed);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Configure(float min, float max) => Generate(min, max);

    public string Describe()
    {
        if (IsCalm) return Loc.T("wind_calm");
        return Loc.F("wind", LateralSpeed < 0f ? "<<" : ">>", Mathf.Abs(LateralSpeed));
    }

    private void Generate(float min, float max)
    {
        if (max <= 0.01f)
        {
            velocity = Vector3.zero;
            return;
        }

        float speed = Random.Range(Mathf.Min(min, max), max);
        float sign = Random.value < 0.5f ? -1f : 1f;
        velocity = new Vector3(speed * sign, 0f, 0f);
    }
}
