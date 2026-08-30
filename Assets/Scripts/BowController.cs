using UnityEngine;
using UnityEngine.InputSystem;

public class BowController : MonoBehaviour
{
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float minSpeed = 15f;
    [SerializeField] private float maxSpeed = 70f;
    [SerializeField] private float chargeTime = 1.2f;

    private float charge;
    private bool charging;

    public float ChargeRatio => charge / chargeTime;

    private void Update()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            charging = true;
            charge = 0f;
        }

        if (charging && Mouse.current.leftButton.isPressed)
            charge = Mathf.Min(charge + Time.deltaTime, chargeTime);

        if (charging && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            charging = false;
            Fire();
        }
    }

    private void Fire()
    {
        GameObject arrow = Instantiate(arrowPrefab, spawnPoint.position, spawnPoint.rotation);
        arrow.GetComponent<Rigidbody>().linearVelocity = spawnPoint.forward * Mathf.Lerp(minSpeed, maxSpeed, ChargeRatio);
        charge = 0f;
    }
}
