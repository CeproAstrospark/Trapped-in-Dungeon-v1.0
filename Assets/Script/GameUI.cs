using UnityEngine;
using TMPro;

public class GameUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text timerText;

    private void Update()
    {
        if (GameManager.Instance == null) return;

        GameManager gm = GameManager.Instance;

        if (scoreText != null) scoreText.text = "Score " + gm.score;
        if (livesText != null) livesText.text = "Lives " + gm.playerLives;
        if (timerText != null) timerText.text = "Time " + Mathf.CeilToInt(Mathf.Max(gm.timer, 0f));
    }
}