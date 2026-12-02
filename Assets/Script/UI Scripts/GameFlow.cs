using UnityEngine;

public static class GameFlow
{
    public const string MenuScene = "Menu";
    public const string GuideScene = "Guide";
    public const string FirstLevelScene = "Level1";

    public static void StartGame()
    {
        SceneTransition.Load(FirstLevelScene, GameManager.EndRun);
    }

    public static void RestartRun()
    {
        SceneTransition.Load(FirstLevelScene, GameManager.EndRun);
    }

    public static void GoToMainMenu()
    {
        SceneTransition.Load(MenuScene, GameManager.EndRun);
    }

    public static void OpenGuide()
    {
        SceneTransition.Load(GuideScene);
    }

    public static void QuitGame()
    {
        PlayerPrefs.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

