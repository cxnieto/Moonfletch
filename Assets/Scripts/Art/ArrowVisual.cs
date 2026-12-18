using UnityEngine;

public static class ArrowVisual
{
    public const float Back = -0.25f;
    public const float Length = 0.8f;

    private static Mesh mesh;

    public static Mesh Mesh => mesh != null ? mesh : mesh = Resources.Load<GameObject>("Models/Arrow").GetComponentInChildren<MeshFilter>().sharedMesh;

    public static Material[] Materials => new[] { ArtLibrary.Get(ArtLibrary.Palette) };

    public static GameObject Create(Transform parent, string name = "ArrowVisual")
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = Mesh;
        var renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterials = Materials;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }

    public static void Dress(GameObject arrow)
    {
        foreach (MeshRenderer old in arrow.GetComponentsInChildren<MeshRenderer>(true)) old.enabled = false;

        GameObject visual = Create(arrow.transform);
        visual.transform.localPosition = new Vector3(0f, 0f, Back);

        ArrowKillCamScale scaler = arrow.GetComponent<ArrowKillCamScale>();
        if (scaler != null && scaler.Model != null) visual.transform.SetParent(scaler.Model, true);

        TrailRenderer trail = arrow.GetComponent<TrailRenderer>();
        if (trail != null)
        {
            Material trailMaterial = trail.material;
            if (trailMaterial.HasProperty("_HeadColor")) trailMaterial.SetColor("_HeadColor", new Color(0.85f, 0.95f, 1f, 0.9f));
            if (trailMaterial.HasProperty("_TailColor")) trailMaterial.SetColor("_TailColor", new Color(0.3f, 0.45f, 1f, 0f));
            trail.widthMultiplier = 0.6f;
        }
    }
}
