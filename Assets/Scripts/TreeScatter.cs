using UnityEngine;

public class TreeScatter : MonoBehaviour
{
    [SerializeField] private GameObject[] treePrefabs;
    [SerializeField] private Transform player;
    [SerializeField] private Transform target;

    [SerializeField] private int treeCount = 40;
    [SerializeField] private float fieldWidth = 80f;
    [SerializeField] private float fieldDepth = 90f;
    [SerializeField] private float fieldOffsetZ = 20f;
    [SerializeField] private float groundY = 0f;
    [SerializeField] private float corridorHalfWidth = 8f;
    [SerializeField] private float corridorMargin = 12f;
    [SerializeField] private float minSpacing = 4f;
    [SerializeField] private float minScale = 0.85f;
    [SerializeField] private float maxScale = 1.35f;
    [SerializeField] private float minStretch = 1.4f;
    [SerializeField] private float maxStretch = 2f;
    [SerializeField] private int seed = 12345;
    [SerializeField] private bool stripColliders = true;

    public void SetPrefabs(GameObject[] prefabs)
    {
        if (prefabs != null && prefabs.Length > 0) treePrefabs = prefabs;
    }

    private void Start()
    {
        if (treePrefabs == null || treePrefabs.Length == 0 || player == null || target == null)
            return;

        Random.State previousState = Random.state;
        Random.InitState(seed + StageSession.Index * 7919);

        Vector3 origin = player.position;
        Vector3 axis = target.position - origin;
        axis.y = 0f;
        float corridorLength = axis.magnitude + corridorMargin;
        Vector3 forward = axis.sqrMagnitude > 0.0001f ? axis.normalized : Vector3.forward;
        Vector3 right = new Vector3(forward.z, 0f, -forward.x);

        Vector3[] placed = new Vector3[treeCount];
        int placedCount = 0;
        int attempts = 0;
        int maxAttempts = treeCount * 40;

        while (placedCount < treeCount && attempts < maxAttempts)
        {
            attempts++;

            float x = Random.Range(-fieldWidth * 0.5f, fieldWidth * 0.5f);
            float z = Random.Range(-fieldDepth * 0.5f, fieldDepth * 0.5f) + fieldOffsetZ;
            Vector3 candidate = new Vector3(x, groundY, z);

            Vector3 local = candidate - origin;
            float along = Vector3.Dot(local, forward);
            float lateral = Vector3.Dot(local, right);

            if (along > -corridorMargin && along < corridorLength && Mathf.Abs(lateral) < corridorHalfWidth)
                continue;

            bool tooClose = false;
            for (int i = 0; i < placedCount; i++)
            {
                if ((placed[i] - candidate).sqrMagnitude < minSpacing * minSpacing)
                {
                    tooClose = true;
                    break;
                }
            }
            if (tooClose) continue;

            placed[placedCount] = candidate;
            placedCount++;

            GameObject prefab = treePrefabs[Random.Range(0, treePrefabs.Length)];
            float scale = Random.Range(minScale, maxScale);
            float stretch = Random.Range(minStretch, maxStretch);
            GameObject tree = Instantiate(prefab, candidate, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform);
            tree.transform.localScale = new Vector3(scale, scale * stretch, scale);

            Renderer[] renderers = tree.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length > 0)
            {
                Bounds bounds = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++)
                    bounds.Encapsulate(renderers[i].bounds);

                float sink = bounds.min.y - groundY;
                tree.transform.position -= new Vector3(0f, sink, 0f);
            }

            tree.isStatic = true;

            if (stripColliders)
            {
                Collider[] colliders = tree.GetComponentsInChildren<Collider>(true);
                for (int i = 0; i < colliders.Length; i++)
                    Destroy(colliders[i]);
            }
        }

        Random.state = previousState;
    }

    private void OnDrawGizmosSelected()
    {
        if (player == null || target == null) return;

        Vector3 origin = player.position;
        Vector3 axis = target.position - origin;
        axis.y = 0f;
        if (axis.sqrMagnitude < 0.0001f) return;

        Vector3 forward = axis.normalized;
        Vector3 right = new Vector3(forward.z, 0f, -forward.x) * corridorHalfWidth;
        float length = axis.magnitude + corridorMargin;
        Vector3 back = origin - forward * corridorMargin;
        Vector3 front = origin + forward * length;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(back - right, front - right);
        Gizmos.DrawLine(back + right, front + right);
        Gizmos.DrawLine(back - right, back + right);
        Gizmos.DrawLine(front - right, front + right);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(
            new Vector3(groundY == 0f ? 0f : 0f, groundY, fieldOffsetZ),
            new Vector3(fieldWidth, 0.1f, fieldDepth));
    }
}
