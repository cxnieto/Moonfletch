using TMPro;
using UnityEngine;

public class ResultReveal : MonoBehaviour
{
    [SerializeField] private float startDelay = 0.35f;
    [SerializeField] private float moonInterval = 0.32f;
    [SerializeField] private float countDuration = 0.9f;

    private RectTransform[] moons;
    private bool[] revealed;
    private TMP_Text scoreLabel;
    private int score;
    private float time;

    public void Begin(RectTransform moonRow, TMP_Text label, int finalScore)
    {
        moons = new RectTransform[moonRow.childCount];
        revealed = new bool[moons.Length];
        for (int i = 0; i < moons.Length; i++)
        {
            moons[i] = (RectTransform)moonRow.GetChild(i);
            moons[i].localScale = Vector3.zero;
        }
        scoreLabel = label;
        score = finalScore;
    }

    private void Update()
    {
        if (moons == null) return;
        time += Time.unscaledDeltaTime;

        float count = Mathf.Clamp01((time - startDelay) / countDuration);
        scoreLabel.text = Loc.F("final_score", Mathf.RoundToInt(score * (1f - Mathf.Pow(1f - count, 3f))));

        bool done = count >= 1f;
        for (int i = 0; i < moons.Length; i++)
        {
            float local = time - startDelay - countDuration * 0.5f - i * moonInterval;
            float t = Mathf.Clamp01(local / 0.3f);
            float overshoot = 1f + Mathf.Sin(t * Mathf.PI) * 0.25f;
            moons[i].localScale = Vector3.one * (t * overshoot);

            bool on = moons[i].name == "MoonOn";
            if (t > 0f && !revealed[i])
            {
                revealed[i] = true;
                if (on) AudioDirector.Play(Sfx.Chime, 0.45f, 1f + i * 0.12f);
            }
            if (t < 1f) done = false;
        }

        if (done) enabled = false;
    }
}
