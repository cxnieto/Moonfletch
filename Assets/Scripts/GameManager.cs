using System;
using Moonfletch.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

public struct StageResult
{
    public int stage;
    public int score;
    public int moons;
    public int best;
    public bool newRecord;
    public bool hasNext;
    public bool allClear;
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public static event Action<int> ArrowsChanged;
    public static event Action<int, int, int, int> ShotScored;
    public static event Action<StageResult> GameEnded;
    public static event Action<bool> PauseChanged;

    [SerializeField] private int maxArrows = 5;
    [SerializeField] private float settleDelay = 1.5f;
    [SerializeField] private float maxWaitAfterLastArrow = 12f;
    [SerializeField] private string menuSceneName = "Menu";

    private int arrowsLeft;
    private int arrowsInFlight;
    private int totalScore;
    private int streak;
    private bool gameOver;
    private bool paused;
    private bool waitingForEnd;
    private float endTimer;
    private float waitedTime;

    public bool GameOver => gameOver;
    public bool Paused => paused;
    public int ArrowsLeft => arrowsLeft;
    public int MaxArrows => maxArrows;
    public int TotalScore => totalScore;
    public bool HasArrows => !gameOver && arrowsLeft > 0;

    private void Awake()
    {
        Instance = this;
        arrowsLeft = maxArrows;
        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        ArrowProjectile.Landed += OnArrowLanded;
    }

    private void OnDisable()
    {
        ArrowProjectile.Landed -= OnArrowLanded;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        ArrowsChanged?.Invoke(arrowsLeft);
    }

    public void Configure(int arrows)
    {
        maxArrows = Mathf.Max(1, arrows);
        arrowsLeft = maxArrows;
        ArrowsChanged?.Invoke(arrowsLeft);
    }

    private void Update()
    {
        if (gameOver) return;

        if (GameInput.Pause.WasPressedThisFrame())
        {
            SetPaused(!paused);
            return;
        }

        if (paused || !waitingForEnd) return;

        waitedTime += Time.deltaTime;
        bool busy = arrowsInFlight > 0 || (KillCam.Instance != null && KillCam.Instance.IsActive);
        if (busy && waitedTime < maxWaitAfterLastArrow) return;

        endTimer -= Time.deltaTime;
        if (endTimer <= 0f) EndGame();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && !gameOver && !paused && !Application.isEditor) SetPaused(true);
    }

    public void SetPaused(bool value)
    {
        if (gameOver || paused == value) return;

        paused = value;
        Time.timeScale = paused ? 0f : 1f;
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
        if (!paused) GameSettings.Save();
        PauseChanged?.Invoke(paused);
    }

    public bool TryConsumeArrow()
    {
        if (gameOver || paused || arrowsLeft <= 0) return false;

        arrowsLeft--;
        arrowsInFlight++;
        ArrowsChanged?.Invoke(arrowsLeft);

        if (arrowsLeft == 0)
        {
            waitingForEnd = true;
            endTimer = settleDelay;
            waitedTime = 0f;
        }
        return true;
    }

    private void OnArrowLanded(int ring)
    {
        arrowsInFlight = Mathf.Max(0, arrowsInFlight - 1);
        if (gameOver) return;

        int points = 0;
        if (ring <= 0)
        {
            streak = 0;
        }
        else
        {
            streak = ring >= 9 ? streak + 1 : 0;
            points = ring + Scoring.StreakBonus(streak, StageSession.Catalog.streakBonus);
        }

        totalScore += points;
        ShotScored?.Invoke(points, ring, streak, totalScore);
    }

    private void EndGame()
    {
        waitingForEnd = false;
        gameOver = true;

        if (KillCam.Instance != null) KillCam.Instance.Stop();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StageCatalog catalog = StageSession.Catalog;
        int stage = StageSession.Index;
        int moons = Scoring.Moons(totalScore, maxArrows * 10, catalog.oneMoon, catalog.twoMoons, catalog.threeMoons);
        int previousBest = Progress.Best(stage);
        bool record = Progress.Submit(stage, totalScore, moons, StageSession.Count);

        GameEnded?.Invoke(new StageResult
        {
            stage = stage,
            score = totalScore,
            moons = moons,
            best = Mathf.Max(previousBest, totalScore),
            newRecord = record && previousBest > 0,
            hasNext = StageSession.HasNext,
            allClear = moons > 0 && !StageSession.HasNext
        });
    }

    public void Replay()
    {
        Time.timeScale = 1f;
        SceneFlow.Load(SceneManager.GetActiveScene().name);
    }

    public void NextStage()
    {
        StageSession.Index = StageSession.Index + 1;
        Replay();
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        GameSettings.Save();
        SceneFlow.Load(menuSceneName);
    }

    public void ReturnToStageSelect()
    {
        StageSession.OpenStagesOnMenu = true;
        ReturnToMenu();
    }
}
