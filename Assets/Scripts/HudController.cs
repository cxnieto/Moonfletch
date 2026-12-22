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
        Pin(hudRoot != null ? hudRoot.transform : null, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Pin(scoreText, new Vector2(0f, 1f), new Vector2(60f, -44f), TextAlignmentOptions.TopLeft);
        Pin(arrowsText, new Vector2(1f, 1f), new Vector2(-60f, -44f), TextAlignmentOptions.TopRight);
        Pin(windText, new Vector2(0.5f, 1f), new Vector2(0f, -48f), TextAlignmentOptions.Top);
        foreach (Image bar in hudRoot != null ? hudRoot.GetComponentsInChildren<Image>(true) : new Image[0])
            if (bar.name.StartsWith("PowerBar")) Pin(bar.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(300f, 24f));
        if (powerBarFill != null) powerBarFill.color = UiKit.Paper;
        if (GameManager.Instance != null) arrows = GameManager.Instance.ArrowsLeft;
        Refresh();
    }

    private static void Pin(TMP_Text text, Vector2 corner, Vector2 offset, TextAlignmentOptions alignment)
    {
        if (text == null) return;
        text.alignment = alignment;
        text.rectTransform.pivot = corner;
        Pin(text.transform, corner, corner, offset, new Vector2(700f, 60f));
    }

    private static void Pin(Transform target, Vector2 min, Vector2 max, Vector2 offset, Vector2 size)
    {
        if (target is not RectTransform rect) return;
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.sizeDelta = size;
        rect.anchoredPosition = offset;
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
