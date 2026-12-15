using Moonfletch.Core;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TargetScorer : MonoBehaviour
{
    [SerializeField] private int ringCount = 10;
    [SerializeField] private float faceRadius = 0.5f;

    public int Evaluate(Vector3 worldPoint)
    {
        Vector3 local = transform.InverseTransformPoint(worldPoint);
        float normalized = new Vector2(local.x, local.z).magnitude / faceRadius;
        return Scoring.RingScore(normalized, ringCount);
    }
}
