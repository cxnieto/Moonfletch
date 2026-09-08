using UnityEngine;

public class ArrowLifetime : MonoBehaviour
{
    [SerializeField] private float flightLifetime = 8f;
    [SerializeField] private float impactLifetime = 4f;
    [SerializeField] private float spawnGrace = 0.25f;

    private float age;
    private float timeLeft;

    private void Awake()
    {
        timeLeft = flightLifetime;
    }

    private void Update()
    {
        age += Time.deltaTime;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f) Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (age < spawnGrace) return;
        if (timeLeft > impactLifetime) timeLeft = impactLifetime;
    }
}
