using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class Ambience : MonoBehaviour
{
    private static readonly Color Moonlight = new(0.58f, 0.68f, 0.98f);
    private static readonly Color TorchColor = new(1f, 0.58f, 0.24f);

    private readonly List<Light> torches = new();
    private readonly List<float> torchSeeds = new();

    public static Ambience Install(int stageIndex, StageDefinition stage, Vector3 targetPosition, Vector3 forward)
    {
        var ambience = new GameObject("Ambience").AddComponent<Ambience>();
        ambience.Build(stageIndex, stage, targetPosition, forward);
        return ambience;
    }

    private void OnEnable() => ArrowProjectile.Hit += OnArrowHit;
    private void OnDisable() => ArrowProjectile.Hit -= OnArrowHit;

    private static void OnArrowHit(Vector3 point, Vector3 normal, bool target, int ring) => Fx.Impact(point, normal, target, ring);

    private void Build(int stageIndex, StageDefinition stage, Vector3 target, Vector3 forward)
    {
        float progress = StageSession.Count > 1 ? stageIndex / (StageSession.Count - 1f) : 0f;
        float yaw = Mathf.Lerp(-30f, 30f, progress) * Mathf.Deg2Rad;
        Vector3 moonDirection = new Vector3(Mathf.Sin(yaw), Mathf.Lerp(0.38f, 0.22f, progress), Mathf.Cos(yaw)).normalized;

        SetupSky(moonDirection, progress);
        SetupLighting(moonDirection);
        DarkenGround();
        SetupPostProcessing();
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
        SpawnFireflies(target, forward, stage.distance);
        SpawnMist(target, forward, stage.distance);
        float torchOffset = stage.targetDiameter * 0.5f + stage.moveAmplitude + 1.6f;
        SpawnTorch(target + right * torchOffset, 0);
        SpawnTorch(target - right * torchOffset, 1);
    }

    private static void SetupSky(Vector3 moonDirection, float progress)
    {
        Material template = ArtLibrary.Get(ArtLibrary.Sky);
        if (template == null) return;

        var sky = new Material(template);
        sky.SetVector("_MoonDirection", moonDirection);
        sky.SetColor("_HorizonGlow", Color.Lerp(new Color(0.35f, 0.22f, 0.38f), new Color(0.18f, 0.2f, 0.42f), progress));
        sky.SetFloat("_MoonSize", Mathf.Lerp(0.03f, 0.045f, progress));
        RenderSettings.skybox = sky;
    }

    private static void SetupLighting(Vector3 moonDirection)
    {
        foreach (Light light in FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (light.type != LightType.Directional) continue;
            light.color = Moonlight;
            light.intensity = 0.55f;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.7f;
            light.transform.rotation = Quaternion.LookRotation(-moonDirection);
        }

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.12f, 0.15f, 0.28f);
        RenderSettings.ambientEquatorColor = new Color(0.08f, 0.09f, 0.15f);
        RenderSettings.ambientGroundColor = new Color(0.03f, 0.035f, 0.05f);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.07f, 0.08f, 0.16f);
        RenderSettings.fogDensity = 0.011f;
    }

    private static void DarkenGround()
    {
        foreach (Renderer renderer in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            Material shared = renderer.sharedMaterial;
            if (shared == null || !shared.HasProperty("_ColorDark") || !shared.HasProperty("_ColorLight")) continue;

            Material night = renderer.material;
            night.SetColor("_ColorDark", new Color(0.035f, 0.07f, 0.06f));
            night.SetColor("_ColorLight", new Color(0.1f, 0.17f, 0.13f));
            if (night.HasProperty("_DirtColor")) night.SetColor("_DirtColor", new Color(0.1f, 0.09f, 0.08f));
        }
    }

    private static void SetupPostProcessing()
    {
        foreach (Volume volume in FindObjectsByType<Volume>(FindObjectsSortMode.None))
        {
            if (!volume.isGlobal || volume.name.Contains("Aim")) continue;

            VolumeProfile profile = volume.profile;
            if (!profile.TryGet(out Bloom bloom)) bloom = profile.Add<Bloom>();
            bloom.active = true;
            bloom.threshold.Override(0.85f);
            bloom.intensity.Override(0.9f);
            bloom.scatter.Override(0.68f);

            if (!profile.TryGet(out Tonemapping tonemapping)) tonemapping = profile.Add<Tonemapping>();
            tonemapping.active = true;
            tonemapping.mode.Override(TonemappingMode.ACES);

            if (!profile.TryGet(out ColorAdjustments color)) color = profile.Add<ColorAdjustments>();
            color.active = true;
            color.postExposure.Override(0.35f);
            color.contrast.Override(12f);
            color.saturation.Override(-6f);

            if (!profile.TryGet(out Vignette vignette)) vignette = profile.Add<Vignette>();
            vignette.active = true;
            vignette.intensity.Override(0.32f);
            vignette.smoothness.Override(0.45f);
            break;
        }

        foreach (Camera camera in FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
            if (data != null) data.renderPostProcessing = true;
        }
    }

    private void SpawnFireflies(Vector3 target, Vector3 forward, float distance)
    {
        Vector3 center = target - forward * (distance * 0.5f) + Vector3.up * 1.3f;
        Fx.Create("Fireflies", center, Quaternion.LookRotation(forward), new Fx.Spec
        {
            colorA = new Color(1f, 0.92f, 0.45f, 1f), colorB = new Color(0.65f, 1f, 0.45f, 1f),
            loop = true, rate = 9f, lifetime = 7f, speed = 0.15f, size = 0.09f, gravity = -0.005f,
            shape = ParticleSystemShapeType.Box, boxSize = new Vector3(46f, 2.4f, distance + 24f),
            noise = 0.55f, additive = true, maxParticles = 90, prewarm = true
        }, transform);
    }

    private void SpawnMist(Vector3 target, Vector3 forward, float distance)
    {
        Vector3 center = target - forward * (distance * 0.5f) + Vector3.up * 0.4f;
        float drift = WindManager.Instance != null ? WindManager.Instance.LateralSpeed * 0.08f : 0.1f;
        ParticleSystem mist = Fx.Create("Mist", center, Quaternion.LookRotation(forward), new Fx.Spec
        {
            colorA = new Color(0.62f, 0.68f, 0.9f, 0.07f), colorB = new Color(0.5f, 0.55f, 0.8f, 0.04f),
            loop = true, rate = 2.5f, lifetime = 22f, speed = 0.05f, size = 13f,
            shape = ParticleSystemShapeType.Box, boxSize = new Vector3(70f, 0.6f, distance + 40f),
            maxParticles = 60, prewarm = true
        }, transform);

        ParticleSystem.VelocityOverLifetimeModule velocity = mist.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = drift;
        velocity.y = 0f;
        velocity.z = 0f;
    }

    private void SpawnTorch(Vector3 basePosition, int index)
    {
        if (Physics.Raycast(basePosition + Vector3.up * 5f, Vector3.down, out RaycastHit hit, 20f)) basePosition = hit.point;

        var torch = new GameObject("Torch");
        torch.transform.SetParent(transform, false);
        torch.transform.position = basePosition;

        var builder = new MeshBuilder(2);
        builder.Tube(new List<Vector3> { Vector3.zero, new(0f, 1.7f, 0f) }, new List<float> { 0.05f, 0.035f }, 8, 0);
        builder.Tube(new List<Vector3> { new(0f, 1.62f, 0f), new(0f, 1.82f, 0f) }, new List<float> { 0.07f, 0.11f }, 10, 1);
        torch.AddComponent<MeshFilter>().sharedMesh = builder.Build("Torch");
        torch.AddComponent<MeshRenderer>().sharedMaterials = ArtLibrary.Get(ArtLibrary.WoodDark, ArtLibrary.Metal);

        Vector3 flamePosition = basePosition + Vector3.up * 1.86f;
        Fx.Create("Flame", flamePosition, Quaternion.LookRotation(Vector3.up), new Fx.Spec
        {
            colorA = new Color(1f, 0.55f, 0.15f, 1f), colorB = new Color(1f, 0.85f, 0.4f, 1f),
            loop = true, rate = 38f, lifetime = 0.55f, speed = 0.9f, size = 0.32f, gravity = -0.15f,
            coneAngle = 8f, radius = 0.05f, additive = true, noise = 0.25f, maxParticles = 60
        }, torch.transform);
        Fx.Create("Embers", flamePosition, Quaternion.LookRotation(Vector3.up), new Fx.Spec
        {
            colorA = new Color(1f, 0.6f, 0.2f, 1f), colorB = new Color(1f, 0.35f, 0.1f, 1f),
            loop = true, rate = 6f, lifetime = 2.2f, speed = 1.2f, size = 0.03f, gravity = -0.08f,
            coneAngle = 20f, radius = 0.06f, additive = true, noise = 0.6f, maxParticles = 30
        }, torch.transform);

        var lightObject = new GameObject("TorchLight");
        lightObject.transform.SetParent(torch.transform, false);
        lightObject.transform.position = flamePosition + Vector3.up * 0.15f;
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = TorchColor;
        light.range = 8f;
        light.intensity = 2.2f;
        light.shadows = LightShadows.None;
        torches.Add(light);
        torchSeeds.Add(index * 13.7f);
    }

    public static void BuildStand(Transform root, Transform face, Vector3 forward, float diameter)
    {
        Vector3 center = face.position;
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
        Vector3 back = forward * 0.06f;
        float top = center.y + diameter * 0.38f;

        var builder = new MeshBuilder(1);
        void Leg(Vector3 from, Vector3 to) =>
            builder.Tube(new List<Vector3> { root.InverseTransformPoint(from), root.InverseTransformPoint(to) },
                         new List<float> { 0.045f, 0.035f }, 6, 0);

        Vector3 groundCenter = new Vector3(center.x, 0f, center.z);
        Leg(groundCenter + right * diameter * 0.42f + back, center + right * 0.08f + back + Vector3.up * (top - center.y));
        Leg(groundCenter - right * diameter * 0.42f + back, center - right * 0.08f + back + Vector3.up * (top - center.y));
        Leg(groundCenter + forward * (0.9f + diameter * 0.2f), center + back * 1.5f + Vector3.up * (top - center.y - 0.1f));
        Leg(groundCenter + right * diameter * 0.32f + back + Vector3.up * 0.6f, groundCenter - right * diameter * 0.32f + back + Vector3.up * 0.6f);

        var stand = new GameObject("TargetStand");
        stand.transform.SetParent(root, false);
        stand.AddComponent<MeshFilter>().sharedMesh = builder.Build("TargetStand");
        stand.AddComponent<MeshRenderer>().sharedMaterial = ArtLibrary.Get(ArtLibrary.WoodDark);
    }

    private void Update()
    {
        float t = Time.time;
        for (int i = 0; i < torches.Count; i++)
            torches[i].intensity = 2.2f * (0.82f + 0.3f * Mathf.PerlinNoise(t * 7f, torchSeeds[i]));
    }
}
