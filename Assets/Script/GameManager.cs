using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int playerLives = 5;
    public float startTime = 120f;
    public float timer = 120f;
    public int score = 0;

    public float elapsedTime = 0f;

    public float freezeDuration = 2f;

    public AudioClip hitSound;
    [Range(0f, 1f)] public float hitSoundVolume = 1f;
    private AudioSource audioSource;

    public AudioSource backgroundMusic;
    public string musicTag = "BackgroundMusic";

    private bool isRestarting;

    private bool isGameOver;
    private bool isFinished;
    public bool IsBusy => isRestarting || isGameOver || isFinished;
    public int PotentialScore => Mathf.RoundToInt((timer * 0.5f) * playerLives);

    //ui elements = Live Counter, timer, score, level text, objective indicator
    // DOtween menu = logo zoom in & out loop

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        timer = startTime;
    }

    private void Update()
    {
        if (IsBusy) return;

        timer -= Time.deltaTime;
        elapsedTime += Time.deltaTime;

        if (timer <= 0f)
        {
            timer = 0f;
            PlayerHit();
        }
    }

    public int CalculateScore()
    {
        score = Mathf.RoundToInt((timer * 0.5f) * playerLives);
        isFinished = true;
        return score;
    }

    public void CompleteLevel()
    {
        if (!isFinished) CalculateScore();
        EndScreenUI.Instance.ShowResults(playerLives, elapsedTime, score);
    }

    public static void EndRun()
    {
        if (Instance == null) return;
        Destroy(Instance.gameObject);
        Instance = null;
    }

    public void PlayerHit()
    {
        if (IsBusy) return;
        StartCoroutine(PlayerHitRoutine());
    }

    private void StopBackgroundMusic()
    {
        if (backgroundMusic == null)
        {
            GameObject musicObject = GameObject.FindWithTag(musicTag);
            if (musicObject != null) backgroundMusic = musicObject.GetComponent<AudioSource>();
        }

        if (backgroundMusic != null) backgroundMusic.Stop();
    }

    private IEnumerator PlayerHitRoutine()
    {
        isRestarting = true;

        playerLives--;

        StopBackgroundMusic();
        if (hitSound != null) audioSource.PlayOneShot(hitSound, hitSoundVolume * VolumeSettings.Sfx);

        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(freezeDuration);
        Time.timeScale = 1f;

        if (playerLives <= 0)
        {
            isGameOver = true;
            EndScreenUI.Instance.ShowGameOver();
            yield break;
        }

        timer = startTime;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        isRestarting = false;
    }
}