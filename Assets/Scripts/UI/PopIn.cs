using UnityEngine;

public class PopIn : MonoBehaviour
{
    [SerializeField] private float duration = 0.28f;
    [SerializeField] private float startScale = 0.92f;

    private CanvasGroup group;
    private float time;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        transform.localScale = Vector3.one * startScale;
    }

    private void Update()
    {
        time += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(time / duration);
        float eased = 1f - Mathf.Pow(1f - t, 3f);
        group.alpha = eased;
        transform.localScale = Vector3.one * Mathf.LerpUnclamped(startScale, 1f, eased);
        if (t >= 1f) enabled = false;
    }
}
