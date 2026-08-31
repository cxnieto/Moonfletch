using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TargetScorer : MonoBehaviour
{
    [SerializeField] private int ringCount = 10;
    [SerializeField] private string arrowLayerName = "Arrow";

    public static event Action<int, int> ScoreChanged;

    private int arrowLayer;
    private int totalScore;

    private void Awake()
    {
        arrowLayer = LayerMask.NameToLayer(arrowLayerName);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer != arrowLayer) return;

        Vector3 local = transform.InverseTransformPoint(collision.GetContact(0).point);
        float t = new Vector2(local.x, local.z).magnitude / 0.5f;

        int hitScore = t > 1f
            ? 0
            : Mathf.Clamp(ringCount - Mathf.FloorToInt(t * ringCount), 1, ringCount);

        totalScore += hitScore;
        ScoreChanged?.Invoke(hitScore, totalScore);
    }
}
