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

    private void OnEnable()
    {
        TargetScorer.ScoreChanged += HandleScoreChanged;
        GameManager.ArrowsChanged += HandleArrowsChanged;
        GameManager.GameEnded += HandleGameEnded;
    }

    private void OnDisable()
    {
        TargetScorer.ScoreChanged -= HandleScoreChanged;
        GameManager.ArrowsChanged -= HandleArrowsChanged;
        GameManager.GameEnded -= HandleGameEnded;
    }

    private void Start()
    {
        HandleScoreChanged(0, 0);
        if (resultPanel != null) resultPanel.SetActive(false);
        UpdateWindLabel();
    }

    private void Update()
    {
        powerBarFill.fillAmount = Mathf.Clamp01(bow.ChargeRatio);
    }

    private void HandleScoreChanged(int hitScore, int totalScore)
    {
        scoreText.text = hitScore > 0
            ? $"Score: {totalScore}   +{hitScore}"
            : $"Score: {totalScore}";
    }

    private void HandleArrowsChanged(int arrowsLeft)
    {
        if (arrowsText != null) arrowsText.text = $"Arrows: {arrowsLeft}";
    }

    private void HandleGameEnded(int finalScore)
    {
        if (finalScoreText != null) finalScoreText.text = $"Puntaje final: {finalScore}";
        if (resultPanel != null) resultPanel.SetActive(true);
        if (hudRoot != null) hudRoot.SetActive(false);
    }

    private void UpdateWindLabel()
    {
        if (windText == null) return;

        if (WindManager.Instance == null || WindManager.Instance.IsCalm)
        {
            windText.text = "Viento: —";
            return;
        }

        float lateral = WindManager.Instance.LateralSpeed;
        string arrow = lateral < 0f ? "<<" : ">>";
        windText.text = $"Viento: {arrow} {Mathf.Abs(lateral):0.0} m/s";
    }
}
