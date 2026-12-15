using System.Collections.Generic;
using UnityEngine;

public class PropScatter : MonoBehaviour
{
    private struct Category
    {
        public string[] prefixes;
        public int count;
        public float minHeight;
        public float maxHeight;
        public bool allowLane;
        public float foregroundBias;
    }

    private static readonly Category[] Categories =
    {
        new() { prefixes = new[] { "grass" }, count = 170, minHeight = 0.25f, maxHeight = 0.55f, allowLane = true, foregroundBias = 0.45f },
        new() { prefixes = new[] { "flower_" }, count = 55, minHeight = 0.25f, maxHeight = 0.45f, foregroundBias = 0.4f },
        new() { prefixes = new[] { "plant_bush" }, count = 45, minHeight = 0.6f, maxHeight = 1.4f },
        new() { prefixes = new[] { "mushroom_" }, count = 24, minHeight = 0.18f, maxHeight = 0.45f, foregroundBias = 0.3f },
        new() { prefixes = new[] { "rock_small" }, count = 30, minHeight = 0.2f, maxHeight = 0.6f },
        new() { prefixes = new[] { "rock_large", "rock_tall" }, count = 14, minHeight = 1.2f, maxHeight = 3.2f },
        new() { prefixes = new[] { "stump_", "log" }, count = 12, minHeight = 0.4f, maxHeight = 0.9f },
    };

    private static readonly string[] TreePrefixes = { "tree_pine", "tree_" };

    private GameObject[] library;
    private System.Random random;

    public static GameObject[] LoadTrees()
    {
        var trees = new List<GameObject>();
        foreach (GameObject prefab in Resources.LoadAll<GameObject>("Nature"))
            if (prefab.name.StartsWith(TreePrefixes[1])) trees.Add(prefab);
        return trees.ToArray();
    }

    public static void Install(int seed, Vector3 player, Vector3 target)
    {
        var scatter = new GameObject("Props").AddComponent<PropScatter>();
        scatter.Scatter(seed, player, target);
    }

    private void Scatter(int seed, Vector3 player, Vector3 target)
    {
        library = Resources.LoadAll<GameObject>("Nature");
        if (library.Length == 0) return;
        random = new System.Random(seed);

        Vector3 axis = target - player;
        axis.y = 0f;
        float distance = axis.magnitude;
        Vector3 forward = distance > 0.01f ? axis / distance : Vector3.forward;
        Vector3 right = Vector3.Cross(Vector3.up, forward);

        foreach (Category category in Categories)
        {
            List<GameObject> options = Matching(category.prefixes);
            if (options.Count == 0) continue;

            for (int i = 0; i < category.count; i++)
            {
                bool foreground = Next() < category.foregroundBias;
                float along = foreground ? Range(1.5f, 9f) : Range(-6f, distance + 22f);
                float lateral = foreground ? Range(-6f, 6f) : Range(-34f, 34f);

                bool inLane = along > 0.5f && along < distance + 2f && Mathf.Abs(lateral) < 2.2f + along * 0.02f;
                if (inLane && !category.allowLane) lateral += Mathf.Sign(lateral == 0f ? 1f : lateral) * 3f;
                if (Mathf.Abs(lateral) < 0.8f && along < 2.5f) continue;
                if (!category.allowLane && Mathf.Abs(along - distance) < 9f && Mathf.Abs(lateral) < 9f) continue;

                Place(options[random.Next(options.Count)], player + forward * along + right * lateral,
                      Range(category.minHeight, category.maxHeight));
            }
        }

        List<GameObject> pines = Matching(new[] { "tree_pine" });
        if (pines.Count == 0) return;
        for (int i = 0; i < 70; i++)
        {
            float angle = Range(-80f, 80f) * Mathf.Deg2Rad;
            float radius = Range(distance + 28f, distance + 60f);
            Vector3 position = player + (forward * Mathf.Cos(angle) + right * Mathf.Sin(angle)) * radius;
            Place(pines[random.Next(pines.Count)], position, Range(9f, 17f));
        }
    }

    private List<GameObject> Matching(string[] prefixes)
    {
        var result = new List<GameObject>();
        foreach (GameObject prefab in library)
            foreach (string prefix in prefixes)
                if (prefab.name.StartsWith(prefix)) { result.Add(prefab); break; }
        return result;
    }

    private void Place(GameObject prefab, Vector3 position, float height)
    {
        position.y = 0f;
        GameObject instance = Instantiate(prefab, position, Quaternion.Euler(0f, Range(0f, 360f), 0f), transform);

        foreach (Collider collider in instance.GetComponentsInChildren<Collider>()) Destroy(collider);

        Renderer[] renderers = instance.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return;

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        if (bounds.size.y > 0.0001f) instance.transform.localScale *= height / bounds.size.y;

        bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        instance.transform.position -= new Vector3(0f, bounds.min.y, 0f);
    }

    private float Next() => (float)random.NextDouble();
    private float Range(float min, float max) => min + (max - min) * Next();
}
