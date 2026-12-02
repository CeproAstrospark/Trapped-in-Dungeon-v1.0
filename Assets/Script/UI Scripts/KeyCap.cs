using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KeyCap : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text label;

    [SerializeField] private Color normalColor = new Color32(0x2B, 0x27, 0x33, 0xFF);
    [SerializeField] private Color litColor = new Color32(0xE0, 0xA8, 0x4A, 0xFF);
    [SerializeField] private Color normalLabel = new Color32(0xED, 0xE3, 0xCF, 0xFF);
    [SerializeField] private Color litLabel = new Color32(0x1B, 0x1A, 0x1F, 0xFF);

    private bool demoHeld;
    private bool playerHeld;
    private bool isLit;

    private void OnEnable()
    {
        demoHeld = playerHeld = isLit = false;
        transform.localScale = Vector3.one;
        if (background != null) background.color = normalColor;
        if (label != null) label.color = normalLabel;
    }

    public void SetDemoHeld(bool held) { demoHeld = held; Refresh(); }

    public void SetPlayerHeld(bool held)
    {
        if (held == playerHeld) return;
        playerHeld = held;
        Refresh();
    }

    public void Tap(float holdTime = 0.25f)
    {
        SetDemoHeld(true);
        DOVirtual.DelayedCall(holdTime, () => SetDemoHeld(false)).SetUpdate(true).SetLink(gameObject);
    }

    private void Refresh()
    {
        bool on = demoHeld || playerHeld;
        if (on == isLit) return;
        isLit = on;

        transform.DOKill();
        transform.DOScale(on ? 0.9f : 1f, 0.12f).SetUpdate(true).SetLink(gameObject);

        if (background != null)
        {
            background.DOKill();
            background.DOColor(on ? litColor : normalColor, 0.12f).SetUpdate(true).SetLink(gameObject);
        }
        if (label != null)
        {
            label.DOKill();
            label.DOColor(on ? litLabel : normalLabel, 0.12f).SetUpdate(true).SetLink(gameObject);
        }
    }
}
