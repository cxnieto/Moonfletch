using UnityEngine;
using MinMax = UnityEngine.ParticleSystem.MinMaxCurve;
using MinMaxColor = UnityEngine.ParticleSystem.MinMaxGradient;

public static class Fx
{
    public struct Spec
    {
        public Color colorA;
        public Color colorB;
        public int count;
        public float speed;
        public float size;
        public float lifetime;
        public float gravity;
        public float coneAngle;
        public bool additive;
        public bool stretch;
        public bool loop;
        public float rate;
        public ParticleSystemShapeType shape;
        public Vector3 boxSize;
        public float radius;
        public float noise;
        public int maxParticles;
        public bool prewarm;
    }

    public static ParticleSystem Create(string name, Vector3 position, Quaternion rotation, Spec spec, Transform parent = null)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(position, rotation);

        var system = go.AddComponent<ParticleSystem>();
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = system.main;
        main.duration = spec.loop ? 5f : 0.25f;
        main.loop = spec.loop;
        main.prewarm = spec.loop && spec.prewarm;
        main.startLifetime = new MinMax(spec.lifetime * 0.6f, spec.lifetime);
        main.startSpeed = new MinMax(spec.speed * 0.35f, spec.speed);
        main.startSize = new MinMax(spec.size * 0.5f, spec.size);
        main.startColor = new MinMaxColor(spec.colorA, spec.colorB);
        main.gravityModifier = spec.gravity;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = spec.maxParticles > 0 ? spec.maxParticles : Mathf.Max(spec.count, 16);
        main.stopAction = spec.loop ? ParticleSystemStopAction.None : ParticleSystemStopAction.Destroy;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;

        ParticleSystem.EmissionModule emission = system.emission;
        if (spec.loop)
        {
            emission.rateOverTime = spec.rate;
        }
        else
        {
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)spec.count) });
        }

        ParticleSystem.ShapeModule shape = system.shape;
        shape.shapeType = spec.shape == ParticleSystemShapeType.Sphere && spec.coneAngle > 0f
            ? ParticleSystemShapeType.Cone
            : spec.shape;
        shape.angle = spec.coneAngle;
        shape.radius = spec.radius > 0f ? spec.radius : 0.02f;
        shape.scale = spec.shape == ParticleSystemShapeType.Box ? spec.boxSize : Vector3.one;

        ParticleSystem.ColorOverLifetimeModule colorOverLifetime = system.colorOverLifetime;
        colorOverLifetime.enabled = true;
        var fade = new Gradient();
        fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                     new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.1f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
        colorOverLifetime.color = fade;

        ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = system.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new MinMax(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, spec.loop ? 0.8f : 0.2f));

        if (spec.noise > 0f)
        {
            ParticleSystem.NoiseModule noise = system.noise;
            noise.enabled = true;
            noise.strength = spec.noise;
            noise.frequency = 0.35f;
            noise.scrollSpeed = 0.2f;
        }

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = Resources.Load<Material>(spec.additive ? "FX/ParticleGlow" : "FX/ParticleSoft");
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        if (spec.stretch)
        {
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = 0.04f;
            renderer.lengthScale = 2f;
        }

        system.Play();
        return system;
    }

    public static void Impact(Vector3 point, Vector3 normal, bool target, int ring)
    {
        Quaternion facing = Quaternion.LookRotation(normal.sqrMagnitude > 0.001f ? normal : Vector3.up);

        if (!target)
        {
            Create("Dirt", point, facing, new Spec
            {
                colorA = new Color(0.16f, 0.12f, 0.08f, 1f), colorB = new Color(0.1f, 0.2f, 0.1f, 1f),
                count = 18, speed = 3.2f, size = 0.07f, lifetime = 0.9f, gravity = 1.6f, coneAngle = 35f
            });
            Create("Dust", point, facing, new Spec
            {
                colorA = new Color(0.45f, 0.45f, 0.55f, 0.35f), colorB = new Color(0.3f, 0.3f, 0.4f, 0.2f),
                count = 8, speed = 0.6f, size = 0.6f, lifetime = 1.4f, gravity = -0.05f, coneAngle = 60f
            });
            return;
        }

        Create("Splinters", point, facing, new Spec
        {
            colorA = new Color(0.95f, 0.88f, 0.7f, 1f), colorB = new Color(0.55f, 0.36f, 0.2f, 1f),
            count = 22, speed = 4.5f, size = 0.035f, lifetime = 0.8f, gravity = 1.2f, coneAngle = 40f, stretch = true
        });

        if (ring < 9) return;

        Color gold = new Color(1f, 0.8f, 0.35f, 1f);
        Create("Sparks", point, facing, new Spec
        {
            colorA = gold, colorB = new Color(1f, 0.95f, 0.7f, 1f),
            count = ring >= 10 ? 40 : 20, speed = 6f, size = 0.04f, lifetime = 0.7f, gravity = 0.5f, coneAngle = 55f,
            additive = true, stretch = true
        });
        Create("Ring", point + normal * 0.02f, facing, new Spec
        {
            colorA = gold, colorB = gold,
            count = 48, speed = 2.8f, size = 0.09f, lifetime = 0.45f, gravity = 0f,
            shape = ParticleSystemShapeType.Circle, radius = 0.05f, additive = true
        });
    }

    /// A balloon bursting: scraps of paper that fall slowly.
    public static void Burst(Vector3 at)
    {
        Create("Scraps", at, Quaternion.identity, new Spec { colorA = Color.white, colorB = new Color(0.8f, 0.7f, 0.6f), count = 34, speed = 5f, size = 0.2f, lifetime = 1.3f, gravity = 0.7f, shape = ParticleSystemShapeType.Sphere, radius = 0.4f });
    }

    public static void Shine(Vector3 at, float size = 1f)
    {
        Color gold = new(1f, 0.85f, 0.45f);
        Create("Shine", at, Quaternion.identity, new Spec { colorA = gold, colorB = Color.white, count = 60, speed = 9f * size, size = 0.16f * size, lifetime = 0.9f, gravity = 0.2f, shape = ParticleSystemShapeType.Sphere, radius = 0.4f * size, additive = true, stretch = true });
    }
}
