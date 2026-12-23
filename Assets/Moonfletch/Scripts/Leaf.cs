using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// A button that turns dark when it is chosen, and its writing light.
public class Leaf : Button
{
    public readonly List<Text> ink = new();
    readonly List<Color> before = new();
    bool dark;

    public override void OnPointerEnter(PointerEventData e)
    {
        base.OnPointerEnter(e);
        if (EventSystem.current && EventSystem.current.currentSelectedGameObject != gameObject) { EventSystem.current.SetSelectedGameObject(gameObject); }
    }

    void LateUpdate()
    {
        bool on = EventSystem.current && EventSystem.current.currentSelectedGameObject == gameObject;
        if (on == dark) return;
        dark = on;
        ((Image)targetGraphic).sprite = Ui.Art(on ? "Ui/button_on" : "Ui/button");
        if (on) { before.Clear(); foreach (var t in ink) { before.Add(t.color); t.color = Ui.Fade(Ui.Paper, Mathf.Max(0.8f, t.color.a)); } }
        else for (int i = 0; i < before.Count; i++) ink[i].color = before[i];
    }
}
