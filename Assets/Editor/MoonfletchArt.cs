using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public static class MoonfletchArt
{
    private const string ArtFolder = "Assets/Resources/Art";
    private const string IconPath = "Assets/Art/Icon.png";

    [InitializeOnLoadMethod]
    private static void AutoEnsure() => EditorApplication.delayCall += EnsureAssets;

    [MenuItem("Moonfletch/Create Art Assets")]
    public static void EnsureAssets()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder(ArtFolder)) AssetDatabase.CreateFolder("Assets/Resources", "Art");

        Lit("Wood", new Color(0.3f, 0.16f, 0.07f), 0.15f, 0f);
        Lit("WoodDark", new Color(0.2f, 0.13f, 0.08f), 0.25f, 0f);
        Lit("Leather", new Color(0.16f, 0.09f, 0.06f), 0.45f, 0f);
        Lit("Metal", new Color(0.72f, 0.7f, 0.66f), 0.6f, 0.85f);
        Lit("Feather", new Color(0.92f, 0.9f, 0.86f), 0.1f, 0f);
        Lit("FeatherAccent", new Color(0.75f, 0.14f, 0.12f), 0.15f, 0f);

        Create("Bowstring", "Universal Render Pipeline/Unlit", m => m.SetColor("_BaseColor", new Color(0.92f, 0.88f, 0.78f)));
        Create("ParticleGlow", "Moonfletch/ParticleSoft", m =>
        {
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
            m.SetFloat("_Intensity", 1.8f);
            m.SetFloat("_Softness", 0.8f);
        });
        Create("ParticleSoft", "Moonfletch/ParticleSoft", m =>
        {
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_Intensity", 1f);
            m.SetFloat("_Softness", 0.6f);
        });
        Create("NightSky", "Moonfletch/NightSky", null);
        Create("Palette", "Universal Render Pipeline/Lit", m =>
        {
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Palette.png"));
            m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_Smoothness", 0.05f);
            m.enableInstancing = true;
        });
        Create("PaletteGlow", "Universal Render Pipeline/Lit", m =>
        {
            var palette = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Palette.png");
            m.SetTexture("_BaseMap", palette);
            m.SetTexture("_EmissionMap", palette);
            m.SetColor("_EmissionColor", Color.white * 0.45f);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            m.SetFloat("_Smoothness", 0.05f);
        });
        Create("Engraving", "Moonfletch/Engraving", null);
        Engrave();
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Moonfletch/Apply Engraving")]
    public static void Engrave()
    {
        var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/PC_Renderer.asset");
        var material = AssetDatabase.LoadAssetAtPath<Material>($"{ArtFolder}/Engraving.mat");
        if (data == null || material == null) return;

        if (data.rendererFeatures.Exists(f => f is FullScreenPassRendererFeature { name: "Engraving" })) return;

        var feature = ScriptableObject.CreateInstance<FullScreenPassRendererFeature>();
        feature.name = "Engraving";
        feature.injectionPoint = FullScreenPassRendererFeature.InjectionPoint.AfterRenderingPostProcessing;
        feature.fetchColorBuffer = true;
        feature.requirements = ScriptableRenderPassInput.Depth | ScriptableRenderPassInput.Normal;
        feature.passMaterial = material;
        feature.passIndex = 0;

        AssetDatabase.AddObjectToAsset(feature, data);
        data.rendererFeatures.Add(feature);
        typeof(ScriptableRendererData).GetMethod("ValidateRendererFeatures", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)?.Invoke(data, null);
        data.SetDirty();
        EditorUtility.SetDirty(data);
        AssetDatabase.SaveAssets();
    }

    private static void Lit(string name, Color color, float smoothness, float metallic)
    {
        Create(name, "Universal Render Pipeline/Lit", m =>
        {
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Smoothness", smoothness);
            m.SetFloat("_Metallic", metallic);
            m.enableInstancing = true;
        });
    }

    private static void Create(string name, string shaderName, System.Action<Material> setup)
    {
        string path = $"{ArtFolder}/{name}.mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) return;

        Shader shader = Shader.Find(shaderName);
        if (shader == null)
        {
            Debug.LogWarning($"[MoonfletchArt] Shader not found: {shaderName}");
            return;
        }

        var material = new Material(shader) { name = name };
        setup?.Invoke(material);
        AssetDatabase.CreateAsset(material, path);
    }

    [MenuItem("Moonfletch/Apply Art Pass")]
    public static void ApplyArtPass()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EnsureAssets();
        string previous = SceneManager.GetActiveScene().path;

        Scene main = EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Single);
        foreach (GameObject root in main.GetRootGameObjects())
        {
            Transform bow = root.transform.Find("Main Camera/Bow");
            if (bow != null) StripMesh(bow.gameObject);
        }
        var sky = AssetDatabase.LoadAssetAtPath<Material>($"{ArtFolder}/NightSky.mat");
        if (sky != null) RenderSettings.skybox = sky;
        EditorSceneManager.MarkSceneDirty(main);
        EditorSceneManager.SaveScene(main);

        Scene menu = EditorSceneManager.OpenScene("Assets/Scenes/Menu.unity", OpenSceneMode.Single);
        foreach (Image image in Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (image.gameObject.name != "Fondo") continue;
            image.sprite = null;
            image.gameObject.SetActive(false);
        }
        if (sky != null) RenderSettings.skybox = sky;
        EditorSceneManager.MarkSceneDirty(menu);
        EditorSceneManager.SaveScene(menu);

        const string arrowPath = "Assets/Prefabs/Arrow.prefab";
        GameObject arrow = PrefabUtility.LoadPrefabContents(arrowPath);
        Transform model = arrow.transform.Find("arrow");
        if (model != null) StripMesh(model.gameObject);
        PrefabUtility.SaveAsPrefabAsset(arrow, arrowPath);
        PrefabUtility.UnloadPrefabContents(arrow);

        GenerateIcon();

        if (!string.IsNullOrEmpty(previous) && !Application.isBatchMode) EditorSceneManager.OpenScene(previous);
        Debug.Log("[MoonfletchArt] Art pass applied");
    }

    private static void StripMesh(GameObject target)
    {
        foreach (MeshFilter filter in target.GetComponentsInChildren<MeshFilter>(true)) filter.sharedMesh = null;
        foreach (MeshCollider collider in target.GetComponentsInChildren<MeshCollider>(true)) collider.sharedMesh = null;
        foreach (MeshRenderer renderer in target.GetComponentsInChildren<MeshRenderer>(true))
        {
            renderer.sharedMaterials = new Material[0];
            renderer.enabled = false;
        }
    }

    [MenuItem("Moonfletch/Generate Icon")]
    public static void GenerateIcon()
    {
        const int size = 1024;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color[size * size];
        Vector2 moon = new Vector2(0.62f, 0.62f);
        Vector2 arrowFrom = new Vector2(0.18f, 0.2f);
        Vector2 arrowTo = new Vector2(0.84f, 0.82f);
        Vector2 dir = (arrowTo - arrowFrom).normalized;
        Vector2 normal = new Vector2(-dir.y, dir.x);

        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            var p = new Vector2((x + 0.5f) / size, (y + 0.5f) / size);
            float r = Vector2.Distance(p, new Vector2(0.5f, 0.55f));
            Color c = Color.Lerp(new Color(0.2f, 0.14f, 0.34f), new Color(0.02f, 0.03f, 0.09f), Mathf.Clamp01(r * 1.5f));

            float moonDistance = Vector2.Distance(p, moon);
            c += new Color(1f, 0.82f, 0.5f) * Mathf.Exp(-moonDistance * 9f) * 0.35f;
            float disc = Mathf.Clamp01((0.25f - moonDistance) * size * 0.5f);
            c = Color.Lerp(c, new Color(1f, 0.9f, 0.68f), disc);

            Vector2 rel = p - arrowFrom;
            float along = Vector2.Dot(rel, dir);
            float across = Mathf.Abs(Vector2.Dot(rel, normal));
            float length = Vector2.Distance(arrowFrom, arrowTo);
            float shaft = along > 0.08f && along < length - 0.07f ? Mathf.Clamp01((0.009f - across) * size) : 0f;
            float headT = (along - (length - 0.09f)) / 0.09f;
            float head = headT > 0f && headT < 1f ? Mathf.Clamp01(((1f - headT) * 0.035f - across) * size) : 0f;
            float fletchT = along / 0.13f;
            float fletch = fletchT > 0f && fletchT < 1f ? Mathf.Clamp01(((1f - fletchT) * 0.045f + 0.01f - across) * size * 0.6f) : 0f;

            c = Color.Lerp(c, new Color(0.06f, 0.06f, 0.12f), shaft);
            c = Color.Lerp(c, new Color(0.08f, 0.08f, 0.14f), head);
            c = Color.Lerp(c, new Color(0.8f, 0.16f, 0.14f), fletch);
            c.a = 1f;
            pixels[y * size + x] = c;
        }

        texture.SetPixels(pixels);
        texture.Apply();
        Directory.CreateDirectory(Path.GetDirectoryName(IconPath));
        File.WriteAllBytes(IconPath, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(IconPath);

        var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
        if (icon != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
    }
}
