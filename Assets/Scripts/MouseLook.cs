using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [SerializeField] private Transform playerBody;
    [SerializeField] private Transform aimPivot;
    [SerializeField] private AimReticle reticle;

    [SerializeField] private float sensitivity = 0.04f;
    [SerializeField] private float stickDegreesPerSecond = 110f;
    [SerializeField] private float aimSensitivityScale = 0.45f;
    [SerializeField] private float yawLimit = 90f;
    [SerializeField] private float pitchLimit = 80f;
    [SerializeField] private float shakeAmplitude = 1.1f;
    [SerializeField] private float shakeFrequency = 1.4f;
    [SerializeField] private float recoilDegrees = 1.6f;
    [SerializeField] private float recoilRecovery = 9f;

    private float pitch;
    private float yaw;
    private float baseYaw;
    private float noiseSeed;
    private float recoil;

    private void OnEnable() => BowController.Released += AddRecoil;
    private void OnDisable() => BowController.Released -= AddRecoil;

    private void AddRecoil(float power) => recoil += recoilDegrees * Mathf.Lerp(0.4f, 1f, power);

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        baseYaw = playerBody.localEulerAngles.y;
        noiseSeed = Random.value * 100f;
    }

    private void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null && (gm.GameOver || gm.Paused)) return;
        bool watchingShot = KillCam.Instance != null && KillCam.Instance.IsActive;

        float aimScale = reticle != null && reticle.IsAiming ? aimSensitivityScale : 1f;
        float user = GameSettings.Sensitivity * aimScale;

        Vector2 delta = GameInput.LookMouse.ReadValue<Vector2>() * (sensitivity * user)
                        + GameInput.LookStick.ReadValue<Vector2>() * (stickDegreesPerSecond * user * Time.deltaTime);
        if (GameSettings.InvertY) delta.y = -delta.y;
        if (watchingShot) delta = Vector2.zero;

        pitch = Mathf.Clamp(pitch - delta.y, -pitchLimit, pitchLimit);
        yaw = Mathf.Clamp(yaw + delta.x, -yawLimit, yawLimit);

        playerBody.localRotation = Quaternion.Euler(0f, baseYaw + yaw, 0f);

        if (aimPivot != null)
            aimPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        recoil = Mathf.MoveTowards(recoil, 0f, recoilRecovery * Time.deltaTime);
        transform.localRotation = Quaternion.Euler(pitch - recoil, 0f, 0f) * ShakeOffset();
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
