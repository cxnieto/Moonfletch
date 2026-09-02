using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public static event System.Action<int> ArrowsChanged;
    public static event System.Action<int> GameEnded;

    [SerializeField] private int maxArrows = 5;
    [SerializeField] private float endDelay = 3f;
    [SerializeField] private string menuSceneName = "Menu";

    private int arrowsLeft;
    private int finalScore;
    private bool gameOver;
    private float endTimer;
    private bool waitingForEnd;

    public bool GameOver => gameOver;

    private void Awake()
    {
        Instance = this;
        arrowsLeft = maxArrows;
        gameOver = false;
        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        TargetScorer.ScoreChanged += OnScoreChanged;
    }

    private void OnDisable()
    {
        TargetScorer.ScoreChanged -= OnScoreChanged;
    }

    private void Start()
    {
        ArrowsChanged?.Invoke(arrowsLeft);
    }

    private void Update()
    {
        if (!gameOver && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ReturnToMenu();
            return;
        }

        if (!waitingForEnd) return;

        endTimer -= Time.deltaTime;
        if (endTimer <= 0f) EndGame();
    }

    public bool TryConsumeArrow()
    {
        if (gameOver || arrowsLeft <= 0) return false;

        arrowsLeft--;
        ArrowsChanged?.Invoke(arrowsLeft);

        if (arrowsLeft == 0)
        {
            waitingForEnd = true;
            endTimer = endDelay;
        }
        return true;
    }

    private void OnScoreChanged(int hitScore, int totalScore)
    {
        finalScore = totalScore;
    }

    private void EndGame()
    {
        waitingForEnd = false;
        gameOver = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GameEnded?.Invoke(finalScore);
    }

    public void Replay()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
