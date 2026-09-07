using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    [SerializeField] private Transform playerBody;
    [SerializeField] private Transform aimPivot;
    [SerializeField] private AimReticle reticle;

    [SerializeField] private float sensitivity = 0.04f;
    [SerializeField] private float aimSensitivityScale = 0.45f;
    [SerializeField] private float yawLimit = 90f;
    [SerializeField] private float pitchLimit = 80f;
    [SerializeField] private float shakeAmplitude = 1.1f;
    [SerializeField] private float shakeFrequency = 1.4f;

    private float pitch;
    private float yaw;
    private float baseYaw;
    private float noiseSeed;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        baseYaw = playerBody.localEulerAngles.y;
        noiseSeed = Random.value * 100f;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.GameOver) return;
        if (KillCam.Instance != null && KillCam.Instance.IsActive) return;
        if (Mouse.current == null) return;

        float scale = sensitivity;
        if (reticle != null && reticle.IsAiming) scale *= aimSensitivityScale;

        Vector2 delta = Mouse.current.delta.ReadValue() * scale;

        pitch = Mathf.Clamp(pitch - delta.y, -pitchLimit, pitchLimit);
        yaw = Mathf.Clamp(yaw + delta.x, -yawLimit, yawLimit);

        playerBody.localRotation = Quaternion.Euler(0f, baseYaw + yaw, 0f);

        if (aimPivot != null)
            aimPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        transform.localRotation = Quaternion.Euler(pitch, 0f, 0f) * ShakeOffset();
    }

    private Quaternion ShakeOffset()
    {
        if (reticle == null || !reticle.IsAiming) return Quaternion.identity;

        float t = Time.time * shakeFrequency;
        float amount = shakeAmplitude * reticle.SpreadRatio;
        float x = (Mathf.PerlinNoise(noiseSeed, t) - 0.5f) * 2f * amount;
        float y = (Mathf.PerlinNoise(t, noiseSeed) - 0.5f) * 2f * amount;

        return Quaternion.Euler(x, y, 0f);
    }
}
