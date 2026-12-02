using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance { get; private set; }
    public static bool IsTransitioning { get; private set; }

    [Tooltip("IrisMask: Image (Circle sprite) + Mask component.")]
    [SerializeField] private RectTransform irisMask;
    [Tooltip("Cover: the dark full-screen Image inside IrisMask.")]
    [SerializeField] private RectTransform cover;
    [Tooltip("CanvasGroup on this object. Blocks clicks while the transition plays.")]
    [SerializeField] private CanvasGroup blocker;

    [SerializeField] private float closeDuration = 0.6f;
    [SerializeField] private float openDuration = 0.6f;
    [Tooltip("Start the first scene covered and open the iris (nice entrance on game launch).")]
    [SerializeField] private bool revealOnStart = true;

    private RectTransform canvasRect;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        canvasRect = (RectTransform)transform;

        IsTransitioning = revealOnStart;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            IsTransitioning = false;
        }
    }

    private void Start()
    {
        FitCover();

        if (revealOnStart)
        {
            irisMask.sizeDelta = Vector2.one * FullSize();
            StartCoroutine(OpenRoutine());
        }
        else
        {
            irisMask.sizeDelta = Vector2.zero;
            SetBlocking(false);
        }
    }

    public static void Load(string sceneName, Action onCovered = null)
    {
        if (Instance == null)
        {
            // No transition object in this scene: just load directly
            onCovered?.Invoke();
            Time.timeScale = 1f;
            AudioListener.pause = false;
            SceneManager.LoadScene(sceneName);
            return;
        }

        if (IsTransitioning) return;
        Instance.StartCoroutine(Instance.LoadRoutine(sceneName, onCovered));
    }

    private IEnumerator LoadRoutine(string sceneName, Action onCovered)
    {
        IsTransitioning = true;
        SetBlocking(true);
        FitCover();

        yield return irisMask.DOSizeDelta(Vector2.one * FullSize(), closeDuration)
                             .SetEase(Ease.InQuad)
                             .SetUpdate(true)
                             .WaitForCompletion();

        onCovered?.Invoke();

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) yield return null;

        Time.timeScale = 1f;
        AudioListener.pause = false;

        yield return OpenRoutine();
    }

    private IEnumerator OpenRoutine()
    {
        IsTransitioning = true;
        SetBlocking(true);
        FitCover();

        yield return new WaitForSecondsRealtime(0.1f);

        yield return irisMask.DOSizeDelta(Vector2.zero, openDuration)
                             .SetEase(Ease.OutQuad)
                             .SetUpdate(true)
                             .WaitForCompletion();

        SetBlocking(false);
        IsTransitioning = false;
    }

    private void FitCover()
    {
        if (cover != null) cover.sizeDelta = canvasRect.rect.size;
    }

    private float FullSize()
    {
        return canvasRect.rect.size.magnitude * 1.05f;
    }

    private void SetBlocking(bool block)
    {
        if (blocker == null) return;
        blocker.blocksRaycasts = block;
    }
}
