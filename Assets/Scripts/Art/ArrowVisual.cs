using System.Collections.Generic;
using UnityEngine;

public static class ArrowVisual
{
    public const float Back = -0.25f;
    public const float Length = 0.8f;

    private static Mesh mesh;

    public static Mesh Mesh => mesh != null ? mesh : mesh = Build();

    public static Material[] Materials =>
        ArtLibrary.Get(ArtLibrary.Wood, ArtLibrary.Metal, ArtLibrary.Feather, ArtLibrary.FeatherAccent);

    private static Mesh Build()
    {
        var builder = new MeshBuilder(4);
        const float shaftRadius = 0.0045f;
        const int sides = 8;

        builder.Tube(new List<Vector3> { new(0, 0, 0.02f), new(0, 0, Length - 0.07f) },
                     new List<float> { shaftRadius, shaftRadius }, sides, 0);

        builder.Tube(new List<Vector3> { new(0, 0, Length - 0.075f), new(0, 0, Length - 0.06f) },
                     new List<float> { 0.006f, 0.006f }, sides, 1);
        builder.Cone(new Vector3(0, 0, Length - 0.06f), new Vector3(0, 0, Length), 0.012f, 4, 1);

        builder.Tube(new List<Vector3> { new(0, 0, 0f), new(0, 0, 0.025f) },
                     new List<float> { 0.0055f, 0.0055f }, sides, 3);

        for (int i = 0; i < 3; i++)
        {
            float angle = i * 120f + 90f;
            Vector3 dir = Quaternion.Euler(0, 0, angle) * Vector3.right;
            Vector3 a = new Vector3(0, 0, 0.035f) + dir * shaftRadius;
            Vector3 b = new Vector3(0, 0, 0.16f) + dir * shaftRadius;
            Vector3 c = new Vector3(0, 0, 0.13f) + dir * 0.022f;
            Vector3 d = new Vector3(0, 0, 0.045f) + dir * 0.028f;
            builder.Quad(a, b, c, d, i == 0 ? 3 : 2);
        }

        return builder.Build("MoonfletchArrow");
    }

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
