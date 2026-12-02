using DG.Tweening;
using TMPro;
using UnityEngine;

public class EndScreenUI : MonoBehaviour
{
    public static EndScreenUI Instance { get; private set; }

    [Header("Game Over")]
    [SerializeField] private UIPanel gameOverPanel;

    [Header("Results")]
    [SerializeField] private UIPanel resultsPanel;
    [SerializeField] private TMP_Text livesValue;
    [SerializeField] private TMP_Text timeValue;
    [SerializeField] private TMP_Text scoreValue;
    [SerializeField] private float countDuration = 0.8f;

    [Header("Optional")]
    [SerializeField] private CanvasGroup hud;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void ShowGameOver()
    {
        Time.timeScale = 0f;
        HideHud();
        gameOverPanel.Show();
    }

    public void ShowResults(int livesLeft, float elapsedSeconds, int score)
    {
        Time.timeScale = 0f;
        HideHud();

        livesValue.text = "0";
        timeValue.text = FormatTime(0f);
        scoreValue.text = "0";

        resultsPanel.Show();

        Sequence s = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        s.AppendInterval(0.3f);
        s.Append(DOTween.To(() => 0, v => livesValue.text = v.ToString(), livesLeft, countDuration * 0.5f));
        s.Append(DOTween.To(() => 0f, v => timeValue.text = FormatTime(v), elapsedSeconds, countDuration));
        s.Append(DOTween.To(() => 0, v => scoreValue.text = v.ToString(), score, countDuration).SetEase(Ease.OutCubic));
        s.Append(scoreValue.transform.DOPunchScale(Vector3.one * 0.3f, 0.4f, 6, 0.5f));
    }


    public void TryAgain() => GameFlow.RestartRun();
    public void PlayAgain() => GameFlow.RestartRun();
    public void ReturnToMenu() => GameFlow.GoToMainMenu();
    public void Quit() => GameFlow.QuitGame();


    private void HideHud()
    {
        if (hud == null) return;
        hud.interactable = false;
        hud.blocksRaycasts = false;
        hud.DOFade(0f, 0.25f).SetUpdate(true).SetLink(hud.gameObject);
    }

    private static string FormatTime(float seconds)
    {
        int total = Mathf.FloorToInt(seconds);
        return (total / 60) + ":" + (total % 60).ToString("00");
    }
}
