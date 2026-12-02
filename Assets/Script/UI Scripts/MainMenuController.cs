using DG.Tweening;
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [Header("Entrance animation")]
    [SerializeField] private RectTransform logo;
    [SerializeField] private CanvasGroup buttonGroup;
    [SerializeField] private float startDelay = 0.4f;
    [SerializeField] private float logoDropHeight = 400f;
    [SerializeField] private float buttonStagger = 0.08f;
    [SerializeField] private float logoBreathScale = 1.05f;

    [Header("Panels")]
    [SerializeField] private SettingsPanel settingsPanel;
    [SerializeField] private UIPanel creditsPanel;

    [Header("FTUE")]
    [SerializeField] private bool openGuideOnFirstPlay = true;

    private void Start()
    {
        PlayEntrance();
    }

    private void PlayEntrance()
    {
        buttonGroup.blocksRaycasts = false;

        Vector2 logoEnd = logo.anchoredPosition;
        logo.anchoredPosition = logoEnd + new Vector2(0f, logoDropHeight);
        logo.localScale = Vector3.one * 0.9f;

        RectTransform[] buttons = new RectTransform[buttonGroup.transform.childCount];
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i] = (RectTransform)buttonGroup.transform.GetChild(i);
            buttons[i].localScale = Vector3.zero;
        }

        Sequence s = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        s.AppendInterval(startDelay);
        s.Append(logo.DOAnchorPos(logoEnd, 0.8f).SetEase(Ease.OutBounce));
        s.Join(logo.DOScale(1f, 0.8f).SetEase(Ease.OutBack));

        float buttonsStart = startDelay + 0.5f;
        for (int i = 0; i < buttons.Length; i++)
        {
            s.Insert(buttonsStart + i * buttonStagger,
                     buttons[i].DOScale(1f, 0.35f).SetEase(Ease.OutBack));
        }

        s.OnComplete(() =>
        {
            buttonGroup.blocksRaycasts = true;
            StartLogoLoop();
        });
    }

    private void StartLogoLoop()
    {
        logo.DOScale(logoBreathScale, 1.4f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(logo.gameObject);
    }


    public void OnStartPressed()
    {
        if (openGuideOnFirstPlay && !GuideController.HasSeenGuide)
            GameFlow.OpenGuide();
        else
            GameFlow.StartGame();
    }

    public void OnSettingsPressed() => settingsPanel.Open();
    public void OnGuidePressed() => GameFlow.OpenGuide();
    public void OnCreditsPressed() => creditsPanel.Show();
    public void OnCreditsBackPressed() => creditsPanel.Hide();
    public void OnQuitPressed() => GameFlow.QuitGame();
}
