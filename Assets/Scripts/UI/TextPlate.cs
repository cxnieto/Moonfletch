using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// An ink plate behind a text, so it can be read over the hatching.
[RequireComponent(typeof(TMP_Text))]
public class TextPlate : MonoBehaviour
{
    private TMP_Text text;
    private Image plate;

    private void Start()
    {
        text = GetComponent<TMP_Text>();
        plate = new GameObject("Plate", typeof(RectTransform)).AddComponent<Image>();
        plate.transform.SetParent(transform.parent, false);
        plate.transform.SetSiblingIndex(transform.GetSiblingIndex());
        plate.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        plate.color = new Color(UiKit.Ink.r, UiKit.Ink.g, UiKit.Ink.b, 0.88f);
        plate.raycastTarget = false;
    }

    private void LateUpdate()
    {
        Bounds bounds = text.textBounds;
        plate.enabled = text.isActiveAndEnabled && text.text.Length > 0 && bounds.size.x > 1f && bounds.size.x < 4000f;
        if (!plate.enabled) return;
        plate.rectTransform.position = transform.TransformPoint(bounds.center);
        plate.rectTransform.sizeDelta = new Vector2(bounds.size.x + 36f, bounds.size.y + 16f);
        plate.transform.localScale = transform.localScale;
    }
}
