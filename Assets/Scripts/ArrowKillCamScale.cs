using UnityEngine;

public class ArrowKillCamScale : MonoBehaviour
{
    public enum Axis { X, Y, Z }

    [SerializeField] private Transform model;
    [SerializeField] private Axis longitudinalAxis = Axis.Z;
    [SerializeField] private float killCamScale = 3f;
    [SerializeField] private float blendSpeed = 8f;
    [SerializeField] private bool compensatePivotOffset = true;

    private static ArrowKillCamScale current;

    public Transform Model => model;

    private Vector3 baseScale;
    private Vector3 basePosition;
    private float blend;

    private void Awake()
    {
        if (model == null || model == transform)
        {
            enabled = false;
            return;
        }

        baseScale = model.localScale;
        basePosition = model.localPosition;
        current = this;
    }

    private void OnDestroy()
    {
        if (current == this) current = null;
    }

    private void LateUpdate()
    {
        bool active = current == this
                      && KillCam.Instance != null
                      && KillCam.Instance.IsActive;

        blend = Mathf.MoveTowards(blend, active ? 1f : 0f, blendSpeed * Time.deltaTime);
        float f = Mathf.Lerp(1f, killCamScale, blend);

        Vector3 s = baseScale;
        Vector3 p = basePosition;

        switch (longitudinalAxis)
        {
            case Axis.X:
                s.y *= f; s.z *= f;
                if (compensatePivotOffset) { p.y *= f; p.z *= f; }
                break;
            case Axis.Y:
                s.x *= f; s.z *= f;
                if (compensatePivotOffset) { p.x *= f; p.z *= f; }
                break;
            default:
                s.x *= f; s.y *= f;
                if (compensatePivotOffset) { p.x *= f; p.y *= f; }
                break;
        }

        model.localScale = s;
        model.localPosition = p;
    }
}
