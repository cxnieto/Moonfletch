using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudController : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private BowController bow;
    [SerializeField] private Image powerBarFill;
    [SerializeField] private TMP_Text arrowsText;
    [SerializeField] private TMP_Text windText;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private GameObject hudRoot;

    private int score;
    private int arrows;

    private void OnEnable()
    {
        GameManager.ShotScored += HandleShot;
        GameManager.ArrowsChanged += HandleArrowsChanged;
        GameManager.GameEnded += HandleGameEnded;
        GameManager.PauseChanged += HandlePause;
        GameSettings.Changed += Refresh;
    }

    private void OnDisable()
    {
        GameManager.ShotScored -= HandleShot;
        GameManager.ArrowsChanged -= HandleArrowsChanged;
        GameManager.GameEnded -= HandleGameEnded;
        GameManager.PauseChanged -= HandlePause;
        GameSettings.Changed -= Refresh;
    }

    private void Start()
    {
        if (resultPanel != null) resultPanel.SetActive(false);
        UiKit.Style(scoreText, true);
        UiKit.Style(arrowsText, true);
        UiKit.Style(windText, false);
        if (windText != null) windText.textWrappingMode = TextWrappingModes.NoWrap;
        if (powerBarFill != null) powerBarFill.color = UiKit.Paper;
        if (GameManager.Instance != null) arrows = GameManager.Instance.ArrowsLeft;
        Refresh();
    }

    private void Update()
    {
        if (powerBarFill != null && bow != null)
            powerBarFill.fillAmount = Mathf.Clamp01(bow.ChargeRatio);
    }

    private void HandleShot(int points, int ring, int streak, int total)
    {
        score = total;
        Refresh();
    }

    private void HandleArrowsChanged(int arrowsLeft)
    {
        arrows = arrowsLeft;
        Refresh();
    }

    private void HandlePause(bool paused)
    {
        if (hudRoot != null) hudRoot.SetActive(!paused);
    }

    private void HandleGameEnded(StageResult result)
    {
        if (hudRoot != null) hudRoot.SetActive(false);
    }

    private void Refresh()
    {
        if (scoreText != null) scoreText.text = Loc.F("score", score);
        if (arrowsText != null) arrowsText.text = Loc.F("arrows", arrows);
        if (windText != null) windText.text = WindManager.Instance != null ? WindManager.Instance.Describe() : Loc.T("wind_calm");
    }
}
