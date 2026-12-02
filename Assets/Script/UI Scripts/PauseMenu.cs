using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [SerializeField] private UIPanel pausePanel;
    [SerializeField] private SettingsPanel settingsPanel;
    [Tooltip("Also pause all audio while the pause menu is open.")]
    [SerializeField] private bool pauseAudio = true;

    private readonly List<Behaviour> frozenScripts = new List<Behaviour>();

    private void Start()
    {
        IsPaused = false;
    }

    private void OnDestroy()
    {
        IsPaused = false;
        AudioListener.pause = false;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;
        if (!Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (settingsPanel != null && settingsPanel.IsOpen)
            settingsPanel.Back();
        else if (IsPaused)
            Resume();
        else
            Pause();
    }


    public void Pause()
    {
        if (IsPaused || SceneTransition.IsTransitioning) return;

        GameManager gm = GameManager.Instance;
        if (gm != null && gm.IsBusy) return;

        IsPaused = true;
        Time.timeScale = 0f;
        if (pauseAudio) AudioListener.pause = true;
        FreezeInputScripts(true);
        pausePanel.Show();
    }

    public void Resume()
    {
        if (!IsPaused) return;

        IsPaused = false;
        pausePanel.Hide();
        Time.timeScale = 1f;
        AudioListener.pause = false;
        FreezeInputScripts(false);
    }

    public void OpenSettings()
    {
        pausePanel.Hide();
        settingsPanel.Open();
        AudioListener.pause = false;
    }

    public void CloseSettings()
    {
        if (!IsPaused) return;
        pausePanel.Show();
        if (pauseAudio) AudioListener.pause = true;
    }

    private void FreezeInputScripts(bool freeze)
    {
        if (freeze)
        {
            frozenScripts.Clear();
            foreach (PlayerController p in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
                if (p.enabled) { p.enabled = false; frozenScripts.Add(p); }
            foreach (Door d in FindObjectsByType<Door>(FindObjectsSortMode.None))
                if (d.enabled) { d.enabled = false; frozenScripts.Add(d); }
        }
        else
        {
            foreach (Behaviour s in frozenScripts)
                if (s != null) s.enabled = true;
            frozenScripts.Clear();
        }
    }

    public void Restart() => GameFlow.RestartRun();
    public void MainMenu() => GameFlow.GoToMainMenu();
    public void Quit() => GameFlow.QuitGame();
}
