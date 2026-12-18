using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuSky : MonoBehaviour
{
    private readonly List<Image> stars = new();
    private readonly List<float> starPhase = new();
    private readonly List<RectTransform> fireflies = new();
    private readonly List<Vector2> fireflyOrigin = new();
    private Image glow;
    private static Sprite pine;

    public static MenuSky Build(Transform parent)
    {
        RectTransform root = UiKit.Stretch(UiKit.Node("Sky", parent));
        var sky = root.gameObject.AddComponent<MenuSky>();
        sky.Create(root);
        return sky;
    }

    private static Sprite Pine
    {
        get
        {
            if (pine != null) return pine;
            const int width = 64, height = 128;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                float v = y / (float)height;
                float tier = Mathf.Repeat(v * 4f, 1f);
                float half = (1f - v) * (0.55f + 0.45f * (1f - tier)) * width * 0.5f;
                if (v < 0.08f) half = width * 0.06f;
                for (int x = 0; x < width; x++)
                {
                    float d = Mathf.Abs(x + 0.5f - width * 0.5f);
                    pixels[y * width + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(half - d) * 255f));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            pine = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0f), 100f);
            return pine;
        }
    }

    private void Create(RectTransform root)
    {
        Image background = UiKit.Fill(root, Color.white);
        background.sprite = UiKit.VerticalGradient(UiKit.Ink, new Color(0.16f, 0.165f, 0.25f));

        var random = new System.Random(7);
        float Next() => (float)random.NextDouble();

        for (int i = 0; i < 140; i++)
        {
            float size = 1.5f + Next() * 3.5f;
            Image star = Dot(root, new Vector2(Next(), 0.22f + Next() * 0.78f), Vector2.one * size, UiKit.Paper);
            stars.Add(star);
            starPhase.Add(Next() * 10f);
        }

        Vector2 moonAnchor = new Vector2(0.86f, 0.8f);
        glow = Dot(root, moonAnchor, Vector2.one * 520f, new Color(0.914f, 0.886f, 0.8f, 0.08f));
        Dot(root, moonAnchor, Vector2.one * 300f, new Color(0.914f, 0.886f, 0.8f, 0.12f));
        Dot(root, moonAnchor, Vector2.one * 190f, UiKit.Paper);
        Dot(root, moonAnchor + new Vector2(-0.012f, 0.012f), Vector2.one * 40f, new Color(0.09f, 0.094f, 0.165f, 0.3f));
        Dot(root, moonAnchor + new Vector2(0.015f, -0.018f), Vector2.one * 26f, new Color(0.09f, 0.094f, 0.165f, 0.25f));

        Ridge(root, random, 0.2f, new Color(0.2f, 0.205f, 0.29f, 1f), 60, 140f, 260f);
        Ridge(root, random, 0.06f, UiKit.Ink, 46, 200f, 380f);

        Image hatch = UiKit.Fill(root, new Color(0.09f, 0.094f, 0.165f, 0.6f));
        hatch.sprite = UiKit.Ui("hatch");
        hatch.type = Image.Type.Tiled;
        hatch.pixelsPerUnitMultiplier = 1.4f;

        for (int i = 0; i < 26; i++)
        {
            var anchor = new Vector2(Next(), 0.05f + Next() * 0.3f);
            Image fly = Dot(root, anchor, Vector2.one * (6f + Next() * 6f), UiKit.Paper);
            fireflies.Add(fly.rectTransform);
            fireflyOrigin.Add(anchor);
        }
    }

    private static Image Dot(Transform parent, Vector2 anchor, Vector2 size, Color color)
    {
        Image image = UiKit.Anchored(parent, anchor, size).gameObject.AddComponent<Image>();
        image.sprite = UiKit.Disc;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static void Ridge(Transform parent, System.Random random, float baseY, Color color, int count, float minHeight, float maxHeight)
    {
        Image ground = UiKit.Anchored(parent, new Vector2(0.5f, 0f), new Vector2(4000f, baseY * 2160f + 40f)).gameObject.AddComponent<Image>();
        ground.color = color;
        ground.raycastTarget = false;

        for (int i = 0; i < count; i++)
        {
            float x = (float)random.NextDouble();
            float height = minHeight + (float)random.NextDouble() * (maxHeight - minHeight);
            RectTransform tree = UiKit.Anchored(parent, new Vector2(x, baseY), new Vector2(height * 0.42f, height));
            tree.pivot = new Vector2(0.5f, 0f);
            Image image = tree.gameObject.AddComponent<Image>();
            image.sprite = Pine;
            image.color = color;
            image.raycastTarget = false;
        }
    }

    private void Update()
    {
        float t = Time.unscaledTime;
        for (int i = 0; i < stars.Count; i++)
        {
            Color c = stars[i].color;
            c.a = 0.35f + 0.65f * (0.5f + 0.5f * Mathf.Sin(t * (0.8f + (starPhase[i] % 1.7f)) + starPhase[i]));
            stars[i].color = c;
        }

        Color g = glow.color;
        g.a = 0.07f + 0.025f * Mathf.Sin(t * 0.7f);
        glow.color = g;

        for (int i = 0; i < fireflies.Count; i++)
        {
            Vector2 o = fireflyOrigin[i];
            float phase = i * 1.37f;
            var anchor = new Vector2(o.x + Mathf.Sin(t * 0.21f + phase) * 0.03f, o.y + Mathf.Sin(t * 0.33f + phase * 2f) * 0.025f);
            fireflies[i].anchorMin = anchor;
            fireflies[i].anchorMax = anchor;
            var image = fireflies[i].GetComponent<Image>();
            Color c = image.color;
            c.a = Mathf.Clamp01(0.5f + 0.5f * Mathf.Sin(t * 1.6f + phase * 3f));
            image.color = c;
        }
    }
}
