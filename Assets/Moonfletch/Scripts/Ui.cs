using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Ink on paper: the pieces every screen is made of. Positions are measured from the top left corner, downwards.
public class Ui
{
    public static readonly Color Ink = new(0.09f, 0.094f, 0.165f), Paper = new(0.914f, 0.886f, 0.8f), Faded = new(0.09f, 0.094f, 0.165f, 0.8f), Pale = new(0.09f, 0.094f, 0.165f, 0.14f);
    public static readonly Vector2 TopLeft = new(0f, 1f), Top = new(0.5f, 1f), TopRight = new(1f, 1f), Middle = new(0.5f, 0.5f), Low = new(0.5f, 0f), LowLeft = Vector2.zero, LowRight = new(1f, 0f);
    static readonly Dictionary<string, Sprite> sprites = new();
    static Font title, body, italic;

    public readonly RectTransform Root;

    public Ui()
    {
        var g = new GameObject("UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        g.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var s = g.GetComponent<CanvasScaler>();
        (s.uiScaleMode, s.referenceResolution, s.screenMatchMode) = (CanvasScaler.ScaleMode.ScaleWithScreenSize, new Vector2(1920f, 1080f), CanvasScaler.ScreenMatchMode.Expand);
        Root = (RectTransform)g.transform;
        title = Resources.Load<Font>("Fonts/Cinzel");
        body = Resources.Load<Font>("Fonts/CormorantGaramond-SemiBold");
        italic = Resources.Load<Font>("Fonts/CormorantGaramond-MediumItalic");
    }

    public static Sprite Art(string path) { if (!sprites.TryGetValue(path, out var s) || !s) sprites[path] = s = Resources.Load<Sprite>(path); return s; }
    public static Color Fade(Color c, float a) => new(c.r, c.g, c.b, a);

    public RectTransform Screen(string name)
    {
        var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(Root, false);
        (r.anchorMin, r.anchorMax, r.offsetMin, r.offsetMax) = (Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        return r;
    }

    public RectTransform Box(Transform parent, Vector2 anchor, Vector2 at, Vector2 size, string name = "Box")
    {
        var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.anchorMin = r.anchorMax = r.pivot = anchor;
        r.sizeDelta = size;
        r.anchoredPosition = new Vector2(at.x, -at.y);
        return r;
    }

    public Image Fill(Transform parent, Vector2 anchor, Vector2 at, Vector2 size, Color c, Sprite sprite = null, bool sliced = false)
    {
        var i = Box(parent, anchor, at, size, "Image").gameObject.AddComponent<Image>();
        (i.sprite, i.color, i.raycastTarget) = (sprite, c, false);
        if (sliced) (i.type, i.pixelsPerUnitMultiplier) = (Image.Type.Sliced, 2f);
        return i;
    }

    public Image Cover(RectTransform parent, Color c)
    {
        var i = Fill(parent, Middle, Vector2.zero, Vector2.zero, c);
        (i.rectTransform.anchorMin, i.rectTransform.anchorMax) = (Vector2.zero, Vector2.one);
        i.raycastTarget = true;
        return i;
    }

    public RectTransform Panel(Transform parent, Vector2 anchor, Vector2 at, Vector2 size) => Fill(parent, anchor, at, size, Color.white, Art("Ui/panel"), true).rectTransform;

    public Text Label(Transform parent, string text, int size, Vector2 anchor, Vector2 at, Vector2 box, Color c, TextAnchor align = TextAnchor.MiddleLeft, bool head = false, bool slant = false)
    {
        var t = Box(parent, anchor, at, box, "Text").gameObject.AddComponent<Text>();
        (t.text, t.font, t.fontSize, t.color, t.alignment, t.raycastTarget) = (L.T(text), head ? title : slant ? italic : body, size, c, align, false);
        (t.resizeTextForBestFit, t.resizeTextMinSize, t.resizeTextMaxSize) = (true, 14, size);
        (t.horizontalOverflow, t.verticalOverflow) = (HorizontalWrapMode.Wrap, VerticalWrapMode.Truncate);
        return t;
    }

    /// Text over the picture, on a plate of ink so that the lines do not eat it.
    public Text Tag(Transform parent, Vector2 anchor, Vector2 at, Vector2 size, int font, TextAnchor align = TextAnchor.MiddleCenter, bool head = true)
    {
        var strip = Fill(parent, anchor, at, size, Color.white, Art("Ui/plaque"), true);
        return Label(strip.transform, "", font, Middle, Vector2.zero, size - new Vector2(36f, 6f), Paper, align, head);
    }

    public Image Icon(Transform parent, string name, Vector2 anchor, Vector2 at, float size, bool dark = false)
    {
        // the drawings are ink on paper, so they bring their own paper to a dark button
        if (parent.GetComponent<Leaf>()) Fill(parent, anchor, at, Vector2.one * size, Paper);
        var i = Fill(parent, anchor, at, Vector2.one * size, dark ? Fade(Ink, 0.3f) : Color.white, Art("Icons/" + name));
        i.preserveAspect = true;
        return i;
    }

    public void Ornament(Transform parent, Vector2 at, float width = 420f) => Fill(parent, Top, at, new Vector2(width, width * 60f / 640f), Color.white, Art("Ui/ornament"));

    public void Moons(Transform parent, Vector2 anchor, Vector2 at, int lit, float size, int of = 3, float space = 1.15f)
    {
        for (int i = 0; i < of; i++) Fill(parent, anchor, at + Vector2.right * ((anchor.x == 0.5f ? i - (of - 1) * 0.5f : i) * size * space), Vector2.one * size, Color.white, Art(i < lit ? "Ui/moon_on" : "Ui/moon_off"));
    }

    public Leaf Button(Transform parent, string text, Vector2 at, Vector2 size, Action go, int font = 34)
    {
        var b = Tile(parent, at, size, go);
        b.ink.Add(Label(b.transform, text, font, Middle, Vector2.zero, size - new Vector2(56f, 10f), Ink, TextAnchor.MiddleCenter, true));
        return b;
    }

    /// A button that is a card: whatever is in ink turns to paper when it is chosen.
    public Leaf Tile(Transform parent, Vector2 at, Vector2 size, Action go)
    {
        var i = Fill(parent, TopLeft, at, size, Color.white, Art("Ui/button"), true);
        i.raycastTarget = true;
        var b = i.gameObject.AddComponent<Leaf>();
        b.targetGraphic = i;
        b.transition = Selectable.Transition.None;
        b.onClick.AddListener(() => { Sfx.Click(); go?.Invoke(); });
        return b;
    }

    public Text Words(Leaf on, string text, int size, Vector2 at, Vector2 box, Color c, TextAnchor align = TextAnchor.MiddleCenter, bool head = false, bool slant = false)
    {
        var t = Label(on.transform, text, size, TopLeft, at, box, c, align, head, slant);
        on.ink.Add(t);
        return t;
    }

    public static void Focus(GameObject g) { if (EventSystem.current) EventSystem.current.SetSelectedGameObject(g); }
}
