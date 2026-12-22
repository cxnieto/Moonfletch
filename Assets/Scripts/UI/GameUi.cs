using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUi : MonoBehaviour
{
    [SerializeField] private float bannerDuration = 3.5f;
    [SerializeField] private float hintDuration = 8f;
    [SerializeField] private float toastDuration = 1.6f;

    private Canvas canvas;
    private CanvasGroup bannerGroup;
    private CanvasGroup hintGroup;
    private CanvasGroup toastGroup;
    private TMP_Text toast;
    private TMP_Text skipHint;
    private AimReticle reticle;
    private CanvasGroup crosshairGroup;
    private readonly RectTransform[] ticks = new RectTransform[4];
    private GameObject overlay;
    private float bannerTimer;
    private float hintTimer;
    private float toastTimer;

    private void OnEnable()
    {
        GameManager.ShotScored += OnShotScored;
        GameManager.PauseChanged += OnPauseChanged;
        GameManager.GameEnded += OnGameEnded;
    }

    private void OnDisable()
    {
        GameManager.ShotScored -= OnShotScored;
        GameManager.PauseChanged -= OnPauseChanged;
        GameManager.GameEnded -= OnGameEnded;
    }

    private void Start()
    {
        canvas = UiKit.MakeCanvas("GameUi", 50);
        StageDefinition stage = StageSession.Current;

        RectTransform banner = UiKit.Anchored(canvas.transform, new Vector2(0.5f, 0.74f), new Vector2(1400f, 260f));
        bannerGroup = UiKit.Group(banner);
        string details = $"{stage.distance:0} m   ·   {(WindManager.Instance != null ? WindManager.Instance.Describe() : Loc.T("wind_calm"))}";
        if (stage.Moves) details += $"   ·   {Loc.T("moving")}";
        TMP_Text bannerText = UiKit.Label(banner,
            $"<size=50%>{Loc.F("stage_n", StageSession.Index + 1)}</size>\n{stage.title}\n<size=40%>{details}</size>",
            80f, UiKit.Paper, TextAlignmentOptions.Center, -1f, true);
        UiKit.Float(bannerText);
        UiKit.Stretch((RectTransform)bannerText.transform);
        bannerTimer = bannerDuration;

        RectTransform hint = UiKit.Anchored(canvas.transform, new Vector2(0.5f, 0.13f), new Vector2(1600f, 60f));
        hintGroup = UiKit.Group(hint);
        TMP_Text hintText = UiKit.Float(UiKit.Label(hint, Loc.T(GameInput.UsingGamepad ? "controls_pad" : "controls"), 30f, UiKit.Paper));
        UiKit.Stretch((RectTransform)hintText.transform);
        hintTimer = hintDuration;

        RectTransform toastRect = UiKit.Anchored(canvas.transform, new Vector2(0.5f, 0.62f), new Vector2(1000f, 160f));
        toastGroup = UiKit.Group(toastRect);
        toastGroup.alpha = 0f;
        toast = UiKit.Float(UiKit.Label(toastRect, string.Empty, 64f, UiKit.Paper, TextAlignmentOptions.Center, -1f, true));
        UiKit.Stretch((RectTransform)toast.transform);

        RectTransform skipRect = UiKit.Anchored(canvas.transform, new Vector2(0.84f, 0.08f), new Vector2(520f, 50f));
        skipHint = UiKit.Float(UiKit.Label(skipRect, string.Empty, 28f, UiKit.Paper, TextAlignmentOptions.Right));
        UiKit.Stretch((RectTransform)skipHint.transform);

        reticle = FindFirstObjectByType<AimReticle>();
        RectTransform crosshair = UiKit.Anchored(canvas.transform, new Vector2(0.5f, 0.5f), Vector2.one * 120f);
        crosshairGroup = UiKit.Group(crosshair);
        Image dot = UiKit.Anchored(crosshair, new Vector2(0.5f, 0.5f), Vector2.one * 6f).gameObject.AddComponent<Image>();
        dot.sprite = UiKit.Disc;
        dot.color = UiKit.Paper;
        for (int i = 0; i < ticks.Length; i++)
        {
            ticks[i] = UiKit.Anchored(crosshair, new Vector2(0.5f, 0.5f), new Vector2(3f, 14f));
            ticks[i].localRotation = Quaternion.Euler(0f, 0f, i * 90f);
            Image tick = ticks[i].gameObject.AddComponent<Image>();
            tick.sprite = UiKit.Rounded;
            tick.color = UiKit.Paper;
            tick.raycastTarget = false;
        }
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;

        bannerTimer -= dt;
        bannerGroup.alpha = Mathf.Clamp01(bannerTimer / 0.6f);

        hintTimer -= dt;
        hintGroup.alpha = Mathf.Clamp01(hintTimer / 1f);

        toastTimer -= dt;
        toastGroup.alpha = Mathf.Clamp01(toastTimer / 0.4f);
        toast.transform.localScale = Vector3.one * (1f + Mathf.Clamp01(toastTimer - (toastDuration - 0.15f)) * 2f);

        bool watching = KillCam.Instance != null && KillCam.Instance.IsActive;
        bool showSkip = watching && overlay == null;
        UpdateCrosshair(dt, !watching && overlay == null);
        skipHint.enabled = showSkip;
        if (showSkip) skipHint.text = Loc.T(GameInput.UsingGamepad ? "skip_pad" : "skip");
    }

    private void UpdateCrosshair(float dt, bool visible)
    {
        crosshairGroup.alpha = Mathf.MoveTowards(crosshairGroup.alpha, visible ? 1f : 0f, dt * 6f);
        float spread = reticle != null ? reticle.SpreadRatio : 1f;
        float radius = Mathf.Lerp(9f, 34f, spread);
        for (int i = 0; i < ticks.Length; i++)
        {
            float angle = i * 90f * Mathf.Deg2Rad;
            ticks[i].anchoredPosition = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
        }
    }

    private void OnShotScored(int points, int ring, int streak, int total)
    {
        if (toast == null) return;

        if (ring <= 0)
        {
            toast.text = $"<color=#AEB0BD>{Loc.T("miss")}</color>";
        }
        else
        {
            string headline = ring >= 10 ? $"+{points}  {Loc.T("bullseye")}" : $"+{points}";
            toast.text = streak > 1
                ? $"{headline}\n<size=55%><color=#F8EDD1>{Loc.F("streak", streak)}</color></size>"
                : headline;
        }

        toastTimer = toastDuration;
    }

    private void OnPauseChanged(bool paused)
    {
        if (canvas == null) return;
        if (paused) ShowPause();
        else ClearOverlay();
    }

    private void OnGameEnded(StageResult result)
    {
        if (canvas == null) return;
        ShowResult(result);
    }

    private RectTransform NewOverlay()
    {
        ClearOverlay();
        RectTransform root = UiKit.Stretch(UiKit.Node("Overlay", canvas.transform));
        UiKit.Fill(root, UiKit.Scrim);
        overlay = root.gameObject;
        return root;
    }

    private void ClearOverlay()
    {
        if (overlay != null) Destroy(overlay);
        overlay = null;
    }

    private void ShowPause()
    {
        RectTransform root = NewOverlay();
        RectTransform column = UiKit.Column(root, 640f);
        UiKit.Title(column, Loc.T("paused"));

        GameManager gm = GameManager.Instance;
        Button resume = UiKit.MakeButton(column, Loc.T("resume"), () => gm.SetPaused(false));
        UiKit.MakeButton(column, Loc.T("restart"), gm.Replay);
        UiKit.MakeButton(column, Loc.T("settings"), ShowSettings);
        UiKit.MakeButton(column, Loc.T("menu"), gm.ReturnToMenu);
        UiKit.Select(resume);
    }

    private void ShowSettings()
    {
        RectTransform root = NewOverlay();
        UiKit.Select(SettingsPanel.Build(root, ShowPause, ShowSettings));
    }

    private void ShowResult(StageResult result)
    {
        RectTransform root = NewOverlay();
        RectTransform column = UiKit.Column(root, 760f, 14f);
        GameManager gm = GameManager.Instance;

        string title = result.allClear ? Loc.T("all_clear") : Loc.T(result.moons > 0 ? "stage_clear" : "try_again");
        UiKit.Label(column, Loc.F("stage_n", result.stage + 1), 28f, UiKit.Faded, TextAlignmentOptions.Center, -1f, true);
        UiKit.Title(column, title);
        RectTransform moons = UiKit.Moons(column, result.moons, 3, 64f);
        TMP_Text score = UiKit.Label(column, Loc.F("final_score", 0), 48f, UiKit.Ink, TextAlignmentOptions.Center, -1f, true);
        column.gameObject.AddComponent<ResultReveal>().Begin(moons, score, result.score);
        UiKit.Label(column, result.newRecord ? Loc.T("new_record") : Loc.F("best", result.best), 32f,
            result.newRecord ? UiKit.Ink : UiKit.Faded, TextAlignmentOptions.Center, -1f, false, true);

        if (result.allClear) UiKit.Label(column, Loc.T("all_clear_body"), 28f, UiKit.Ink, TextAlignmentOptions.Center, 80f);
        else if (result.moons == 0) UiKit.Label(column, Loc.T("need_moon"), 28f, UiKit.Faded, TextAlignmentOptions.Center, 70f);

        Button primary = null;
        if (result.moons > 0 && result.hasNext) primary = UiKit.MakeButton(column, Loc.T("next"), gm.NextStage);
        Button retry = UiKit.MakeButton(column, Loc.T("retry"), gm.Replay);
        UiKit.MakeButton(column, Loc.T("stages"), gm.ReturnToStageSelect);
        UiKit.Select(primary != null ? primary : retry);
    }
}
