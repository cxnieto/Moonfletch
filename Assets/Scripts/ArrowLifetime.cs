using UnityEngine;

public class ArrowLifetime : MonoBehaviour
{
    [SerializeField] private float flightLifetime = 12f;
    [SerializeField] private float impactLifetime = 4f;

    private float timeLeft;

    private void Awake()
    {
        timeLeft = flightLifetime;
    }

    private void Update()
    {
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f) Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (timeLeft > impactLifetime) timeLeft = impactLifetime;
    }
}