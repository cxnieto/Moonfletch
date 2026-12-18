using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonFx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float hoverScale = 1.035f;
    [SerializeField] private float pressScale = 0.97f;
    [SerializeField] private float speed = 14f;

    private Selectable selectable;
    private TMP_Text label;
    private bool hovered;
    private bool selected;
    private bool pressed;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();
        label = GetComponentInChildren<TMP_Text>();
    }

    public void OnPointerEnter(PointerEventData eventData) => hovered = true;
    public void OnPointerExit(PointerEventData eventData) { hovered = false; pressed = false; }
    public void OnSelect(BaseEventData eventData) => selected = true;
    public void OnDeselect(BaseEventData eventData) => selected = false;
    public void OnPointerDown(PointerEventData eventData) => pressed = true;
    public void OnPointerUp(PointerEventData eventData) => pressed = false;

    private void Update()
    {
        bool active = selectable == null || selectable.IsInteractable();
        bool lit = active && (pressed || hovered || selected);
        if (label != null) label.color = !active ? UiKit.Faded : lit ? UiKit.Paper : UiKit.Ink;
        float target = !active ? 1f : pressed ? pressScale : hovered || selected ? hoverScale : 1f;
        float scale = Mathf.Lerp(transform.localScale.x, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
        transform.localScale = new Vector3(scale, scale, 1f);
    }
}
