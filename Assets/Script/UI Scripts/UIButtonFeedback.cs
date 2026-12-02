using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonFeedback : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler,
    ISelectHandler, IDeselectHandler
{
    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float pressScale = 0.92f;
    [SerializeField] private float duration = 0.15f;

    [Header("Optional: tint the label on hover")]
    [Tooltip("Drag the button's Text (TMP) child here.")]
    [SerializeField] private Graphic label;
    [SerializeField] private Color hoverLabelColor = new Color32(0xE0, 0xA8, 0x4A, 0xFF);

    private Button button;
    private Vector3 baseScale;
    private Color normalLabelColor;
    private bool hovered;

    private void Awake()
    {
        button = GetComponent<Button>();
        baseScale = Vector3.one;
        if (label != null) normalLabelColor = label.color;
    }

    private void OnDisable()
    {
        hovered = false;
        transform.DOKill();
        transform.localScale = baseScale;
        if (label != null)
        {
            label.DOKill();
            label.color = normalLabelColor;
        }
    }

    public void OnPointerEnter(PointerEventData e) => Hover(true);
    public void OnPointerExit(PointerEventData e) => Hover(false);
    public void OnSelect(BaseEventData e) => Hover(true);
    public void OnDeselect(BaseEventData e) => Hover(false);

    public void OnPointerDown(PointerEventData e)
    {
        if (!button.interactable) return;
        ScaleTo(pressScale, duration * 0.5f);
    }

    public void OnPointerUp(PointerEventData e)
    {
        ScaleTo(hovered ? hoverScale : 1f, duration);
    }

    private void Hover(bool on)
    {
        if (on && !button.interactable) return;
        hovered = on;
        ScaleTo(on ? hoverScale : 1f, duration);

        if (label != null)
        {
            label.DOKill();
            label.DOColor(on ? hoverLabelColor : normalLabelColor, duration)
                 .SetUpdate(true).SetLink(label.gameObject);
        }
    }

    private void ScaleTo(float multiplier, float time)
    {
        transform.DOKill();
        transform.DOScale(baseScale * multiplier, time)
                 .SetEase(Ease.OutBack)
                 .SetUpdate(true)
                 .SetLink(gameObject);
    }
}
