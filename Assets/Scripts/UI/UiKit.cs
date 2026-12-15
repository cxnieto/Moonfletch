using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class UiKit
{
    public static readonly Color PanelColor = new(0.045f, 0.055f, 0.11f, 0.95f);
    public static readonly Color PanelEdge = new(1f, 0.82f, 0.45f, 0.7f);
    public static readonly Color Scrim = new(0.01f, 0.015f, 0.04f, 0.6f);
    public static readonly Color ButtonColor = new(0.13f, 0.15f, 0.26f, 1f);
    public static readonly Color ButtonHover = new(0.24f, 0.24f, 0.42f, 1f);
    public static readonly Color Cream = new(0.98f, 0.94f, 0.85f, 1f);
    public static readonly Color Gold = new(1f, 0.82f, 0.45f, 1f);
    public static readonly Color Muted = new(0.66f, 0.68f, 0.78f, 1f);
    public static readonly Color MoonOff = new(1f, 1f, 1f, 0.14f);

    private static Sprite disc;
    private static Sprite rounded;
    private static TMP_FontAsset titleFont;
    private static TMP_FontAsset bodyFont;
    private static bool fontsLoaded;

    public static TMP_FontAsset TitleFont { get { LoadFonts(); return titleFont; } }
    public static TMP_FontAsset BodyFont { get { LoadFonts(); return bodyFont; } }

    private static void LoadFonts()
    {
        if (fontsLoaded) return;
        fontsLoaded = true;
        bodyFont = CreateFont("Fonts/QuattrocentoSans-Regular", null);
        titleFont = CreateFont("Fonts/Cinzel", bodyFont);
    }

    private static TMP_FontAsset CreateFont(string path, TMP_FontAsset fallback)
    {
        var font = Resources.Load<Font>(path);
        if (font == null) return null;

        TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(font);
        if (asset == null) return null;

        asset.fallbackFontAssetTable ??= new List<TMP_FontAsset>();
        if (fallback != null) asset.fallbackFontAssetTable.Add(fallback);
        if (TMP_Settings.defaultFontAsset != null) asset.fallbackFontAssetTable.Add(TMP_Settings.defaultFontAsset);
        return asset;
    }

    public static Sprite Disc
    {
        get
        {
            if (disc != null) return disc;

            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            float radius = size * 0.5f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(radius, radius));
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(radius - 1f - d) * 255f));
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            disc = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            return disc;
        }
    }

    public static Sprite Rounded
    {
        get
        {
            if (rounded != null) return rounded;

            const int size = 64;
            const float corner = 16f;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float px = Mathf.Clamp(x + 0.5f, corner, size - corner);
                float py = Mathf.Clamp(y + 0.5f, corner, size - corner);
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(px, py));
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(corner - d) * 255f));
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            rounded = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(corner + 2f, corner + 2f, corner + 2f, corner + 2f));
            return rounded;
        }
    }

    public static Sprite VerticalGradient(Color top, Color bottom)
    {
        const int height = 256;
        var texture = new Texture2D(1, height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < height; y++)
            texture.SetPixel(0, y, Color.Lerp(bottom, top, y / (height - 1f)));
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, 1, height), new Vector2(0.5f, 0.5f), 100f);
    }

    public static Canvas MakeCanvas(string name, int order)
    {
        var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;

        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        EnsureEventSystem();
        return canvas;
    }

    public static void EnsureEventSystem()
    {
        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    public static RectTransform Node(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    public static RectTransform Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    public static RectTransform Anchored(Transform parent, Vector2 anchor, Vector2 size, Vector2 offset = default)
    {
        RectTransform rect = Node("Anchored", parent);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = offset;
        return rect;
    }

    public static Image Fill(Transform parent, Color color)
    {
        RectTransform rect = Stretch(Node("Fill", parent));
        var image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    public static Image Panel(GameObject target, Color color, bool edge = true)
    {
        var image = target.AddComponent<Image>();
        image.sprite = Rounded;
        image.type = Image.Type.Sliced;
        image.color = color;
        if (edge)
        {
            RectTransform line = Node("Edge", target.transform);
            line.anchorMin = new Vector2(0f, 1f);
            line.anchorMax = new Vector2(1f, 1f);
            line.pivot = new Vector2(0.5f, 1f);
            line.offsetMin = new Vector2(24f, -3f);
            line.offsetMax = new Vector2(-24f, 0f);
            line.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var accent = line.gameObject.AddComponent<Image>();
            accent.color = PanelEdge;
            accent.raycastTarget = false;
        }
        return image;
    }

    public static RectTransform Column(Transform parent, float width, float spacing = 16f, bool background = true)
    {
        RectTransform rect = Anchored(parent, new Vector2(0.5f, 0.5f), new Vector2(width, 0f));
        rect.name = "Column";

        if (background) Panel(rect.gameObject, PanelColor);

        var layout = rect.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(52, 52, 44, 44);
        layout.spacing = spacing;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        var fitter = rect.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        rect.gameObject.AddComponent<PopIn>();
        return rect;
    }

    public static TMP_Text Label(Transform parent, string text, float size, Color color,
                                 TextAlignmentOptions alignment = TextAlignmentOptions.Center, float height = -1f, bool title = false)
    {
        RectTransform rect = Node("Text", parent);
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        TMP_FontAsset font = title ? TitleFont : BodyFont;
        if (font != null) label.font = font;
        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.alignment = alignment;
        label.textWrappingMode = TextWrappingModes.Normal;
        label.raycastTarget = false;

        var element = rect.gameObject.AddComponent<LayoutElement>();
        element.preferredHeight = height > 0f ? height : size * 1.35f;
        return label;
    }

    public static TMP_Text Title(Transform parent, string text) =>
        Label(parent, text, 58f, Gold, TextAlignmentOptions.Center, 86f, true);

    public static void Style(TMP_Text text, bool title)
    {
        if (text == null) return;
        TMP_FontAsset font = title ? TitleFont : BodyFont;
        if (font != null) text.font = font;
    }

    public static Button MakeButton(Transform parent, string label, Action onClick, float height = 68f)
    {
        RectTransform rect = Node("Button", parent);
        Image image = Panel(rect.gameObject, Color.white, false);

        var button = rect.gameObject.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = ButtonColor;
        colors.highlightedColor = ButtonHover;
        colors.selectedColor = ButtonHover;
        colors.pressedColor = Gold;
        colors.disabledColor = new Color(0.1f, 0.1f, 0.14f, 0.7f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        button.colors = colors;
        button.targetGraphic = image;

        var element = rect.gameObject.AddComponent<LayoutElement>();
        element.preferredHeight = height;
        element.minHeight = height;

        TMP_Text text = Label(rect, label, 30f, Cream, TextAlignmentOptions.Center, -1f, true);
        Stretch((RectTransform)text.transform);

        rect.gameObject.AddComponent<ButtonFx>();
        button.onClick.AddListener(() =>
        {
            AudioDirector.Click();
            onClick?.Invoke();
        });
        return button;
    }

    public static void SetLabel(Button button, string label)
    {
        TMP_Text text = button.GetComponentInChildren<TMP_Text>();
        if (text != null) text.text = label;
    }

    public static Slider SliderRow(Transform parent, string label, float min, float max, float value, Action<float> onChange)
    {
        RectTransform row = Node("Row", parent);
        var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 24f;
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        row.gameObject.AddComponent<LayoutElement>().preferredHeight = 60f;

        TMP_Text text = Label(row, label, 30f, Cream, TextAlignmentOptions.Left);
        text.GetComponent<LayoutElement>().preferredWidth = 300f;

        GameObject sliderObject = DefaultControls.CreateSlider(new DefaultControls.Resources());
        sliderObject.transform.SetParent(row, false);
        var element = sliderObject.AddComponent<LayoutElement>();
        element.flexibleWidth = 1f;
        element.preferredHeight = 28f;

        foreach (Image image in sliderObject.GetComponentsInChildren<Image>())
        {
            bool handle = image.name == "Handle";
            image.sprite = handle ? Disc : Rounded;
            image.type = handle ? Image.Type.Simple : Image.Type.Sliced;
            image.color = image.name switch
            {
                "Fill" => Gold,
                "Handle" => Cream,
                _ => MoonOff
            };
        }

        var slider = sliderObject.GetComponent<Slider>();
        slider.minValue = min;
        slider.maxValue = max;
        slider.SetValueWithoutNotify(value);
        slider.onValueChanged.AddListener(v => onChange?.Invoke(v));
        return slider;
    }

    public static RectTransform Moons(Transform parent, int filled, int total, float size)
    {
        RectTransform row = Node("Moons", parent);
        var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = size * 0.4f;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        row.gameObject.AddComponent<LayoutElement>().preferredHeight = size * 1.3f;

        for (int i = 0; i < total; i++)
        {
            RectTransform moon = Node(i < filled ? "MoonOn" : "MoonOff", row);
            moon.sizeDelta = Vector2.one * size;
            var image = moon.gameObject.AddComponent<Image>();
            image.sprite = Disc;
            image.color = i < filled ? Gold : MoonOff;
            image.raycastTarget = false;
        }
        return row;
    }

    public static CanvasGroup Group(RectTransform rect)
    {
        var group = rect.gameObject.AddComponent<CanvasGroup>();
        group.interactable = false;
        group.blocksRaycasts = false;
        return group;
    }

    public static void Select(Selectable selectable)
    {
        if (selectable != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(selectable.gameObject);
    }
}
