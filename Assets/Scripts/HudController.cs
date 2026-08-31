using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudController : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private BowController bow;
    [SerializeField] private Image powerBarFill;

    private void OnEnable() => TargetScorer.ScoreChanged += HandleScoreChanged;
    private void OnDisable() => TargetScorer.ScoreChanged -= HandleScoreChanged;

    private void Start() => HandleScoreChanged(0, 0);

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
}
