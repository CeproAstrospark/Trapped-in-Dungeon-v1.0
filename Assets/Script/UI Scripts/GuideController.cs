using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GuideController : MonoBehaviour
{
    private const string SeenKey = "SeenGuide";
    public static bool HasSeenGuide => PlayerPrefs.GetInt(SeenKey, 0) == 1;

    [Header("Pages")]
    [Tooltip("Object with RectMask2D that the pages slide inside.")]
    [SerializeField] private RectTransform viewport;
    [Tooltip("Page_Description, Page_Objective, Page_Controls (in order).")]
    [SerializeField] private RectTransform[] pages;
    [SerializeField] private float slideDuration = 0.45f;

    [Header("Buttons")]
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text nextLabel;
    [SerializeField] private string nextText = "Next";
    [Tooltip("On the last page, Next starts the game. Leave empty to hide Next on the last page instead.")]
    [SerializeField] private string lastPageText = "Play";

    [Header("Step indicator")]
    [SerializeField] private TMP_Text pageCounter;
    [SerializeField] private Image[] dots;
    [SerializeField] private Color dotActive = new Color32(0xE0, 0xA8, 0x4A, 0xFF);
    [SerializeField] private Color dotInactive = new Color32(0x5A, 0x52, 0x60, 0xFF);

    private int current;
    private bool animating;

    private float PageWidth => viewport.rect.width;

    private void Start()
    {
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].anchoredPosition = i == 0 ? Vector2.zero : new Vector2(PageWidth, 0f);
            pages[i].gameObject.SetActive(i == 0);
        }
        Refresh(true);
    }


    public void Next()
    {
        if (current == pages.Length - 1)
        {
            if (!string.IsNullOrEmpty(lastPageText)) GameFlow.StartGame();
            return;
        }
        GoTo(current + 1);
    }

    public void Previous()
    {
        if (current > 0) GoTo(current - 1);
    }

    public void ReturnToMenu()
    {
        GameFlow.GoToMainMenu();
    }


    private void GoTo(int index)
    {
        if (animating || index == current) return;
        animating = true;

        int dir = index > current ? 1 : -1;
        RectTransform from = pages[current];
        RectTransform to = pages[index];

        to.gameObject.SetActive(true);
        to.anchoredPosition = new Vector2(dir * PageWidth, 0f);

        Sequence s = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        s.Join(from.DOAnchorPosX(-dir * PageWidth, slideDuration).SetEase(Ease.InOutCubic));
        s.Join(to.DOAnchorPosX(0f, slideDuration).SetEase(Ease.InOutCubic));
        s.OnComplete(() =>
        {
            from.gameObject.SetActive(false);
            animating = false;
        });

        current = index;

        if (current == pages.Length - 1)
        {
            PlayerPrefs.SetInt(SeenKey, 1);
            PlayerPrefs.Save();
        }

        Refresh(false);
    }

    private void Refresh(bool instant)
    {
        bool isLast = current == pages.Length - 1;

        previousButton.interactable = current > 0;

        if (isLast && string.IsNullOrEmpty(lastPageText))
            nextButton.gameObject.SetActive(false);
        else
        {
            nextButton.gameObject.SetActive(true);
            if (nextLabel != null) nextLabel.text = isLast ? lastPageText : nextText;
        }

        if (pageCounter != null) pageCounter.text = (current + 1) + " / " + pages.Length;

        for (int i = 0; i < dots.Length; i++)
        {
            bool active = i == current;
            Color c = active ? dotActive : dotInactive;
            float scale = active ? 1.4f : 1f;

            dots[i].DOKill();
            dots[i].transform.DOKill();

            if (instant)
            {
                dots[i].color = c;
                dots[i].transform.localScale = Vector3.one * scale;
            }
            else
            {
                dots[i].DOColor(c, 0.25f).SetUpdate(true).SetLink(dots[i].gameObject);
                dots[i].transform.DOScale(scale, 0.25f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(dots[i].gameObject);
            }
        }
    }
}

