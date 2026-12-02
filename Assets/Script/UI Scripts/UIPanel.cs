using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(CanvasGroup))]
public class UIPanel : MonoBehaviour
{
    [Tooltip("The box in the middle that pops in. If empty, the whole panel scales.")]
    [SerializeField] private RectTransform window;
    [SerializeField] private float duration = 0.3f;
    [SerializeField] private float hiddenScale = 0.8f;
    [SerializeField] private bool startHidden = true;

    public UnityEvent onShown;
    public UnityEvent onHidden;

    public bool IsOpen { get; private set; }

    private CanvasGroup group;

    private void Awake()
    {
        group = GetComponent<CanvasGroup>();
        if (window == null) window = (RectTransform)transform;

        if (startHidden) SetInstant(false);
        else SetInstant(true);
    }

    public void Show()
    {
        IsOpen = true;
        group.DOKill();
        window.DOKill();

        group.blocksRaycasts = true;
        group.interactable = true;

        group.DOFade(1f, duration).SetUpdate(true).SetLink(gameObject);
        window.DOScale(1f, duration).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject)
              .OnComplete(() => onShown?.Invoke());
    }

    public void Hide()
    {
        IsOpen = false;
        group.DOKill();
        window.DOKill();

        group.interactable = false;
        group.blocksRaycasts = false;

        group.DOFade(0f, duration * 0.8f).SetUpdate(true).SetLink(gameObject);
        window.DOScale(hiddenScale, duration * 0.8f).SetEase(Ease.InBack).SetUpdate(true).SetLink(gameObject)
              .OnComplete(() => onHidden?.Invoke());
    }

    public void Toggle()
    {
        if (IsOpen) Hide(); else Show();
    }

    private void SetInstant(bool visible)
    {
        IsOpen = visible;
        group.alpha = visible ? 1f : 0f;
        group.interactable = visible;
        group.blocksRaycasts = visible;
        window.localScale = Vector3.one * (visible ? 1f : hiddenScale);
    }
}
