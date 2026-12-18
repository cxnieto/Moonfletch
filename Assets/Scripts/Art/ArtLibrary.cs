using System.Collections.Generic;
using UnityEngine;

public static class ArtLibrary
{
    public const string Wood = "Wood";
    public const string WoodDark = "WoodDark";
    public const string Leather = "Leather";
    public const string Metal = "Metal";
    public const string Bowstring = "Bowstring";
    public const string Feather = "Feather";
    public const string FeatherAccent = "FeatherAccent";
    public const string Glow = "ParticleGlow";
    public const string Soft = "ParticleSoft";
    public const string Sky = "NightSky";
    public const string Palette = "Palette";
    public const string PaletteGlow = "PaletteGlow";

    private static readonly Dictionary<string, Material> Cache = new();

    public static Material Get(string name)
    {
        if (Cache.TryGetValue(name, out Material material) && material != null) return material;

        material = Resources.Load<Material>("Art/" + name);
        Cache[name] = material;
        if (material == null) Debug.LogWarning($"[Moonfletch] Missing art material Resources/Art/{name}");
        return material;
    }

    public static Material[] Get(params string[] names)
    {
        var materials = new Material[names.Length];
        for (int i = 0; i < names.Length; i++) materials[i] = Get(names[i]);
        return materials;
    }
}
