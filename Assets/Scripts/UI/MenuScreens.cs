using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuScreens : MonoBehaviour
{
    private MenuController controller;
    private Canvas canvas;
    private GameObject current;

    public void Init(MenuController owner) => controller = owner;

    private void Start()
    {
        HideLegacyUi();
        canvas = UiKit.MakeCanvas("MenuUi", 50);
        MenuSky.Build(canvas.transform);
        AudioDirector.SetWind(0f);

        RectTransform version = UiKit.Anchored(canvas.transform, new Vector2(0.97f, 0.03f), new Vector2(300f, 40f));
        TMP_Text versionText = UiKit.Float(UiKit.Label(version, $"v{Application.version}", 22f, UiKit.Paper, TextAlignmentOptions.Right));
        UiKit.Stretch((RectTransform)versionText.transform);

        if (StageSession.OpenStagesOnMenu)
        {
            StageSession.OpenStagesOnMenu = false;
            ShowStages();
        }
        else
        {
            ShowMain();
        }
    }

    private static void HideLegacyUi()
    {
        foreach (Canvas legacy in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            foreach (Transform child in legacy.transform)
                child.gameObject.SetActive(false);
    }

    private RectTransform NewScreen(string name)
    {
        if (current != null) Destroy(current);
        RectTransform root = UiKit.Stretch(UiKit.Node(name, canvas.transform));
        current = root.gameObject;
        return root;
    }

    private void ShowMain()
    {
        RectTransform root = NewScreen("Main");
        RectTransform column = UiKit.Column(root, 640f, 16f);
        column.anchorMin = column.anchorMax = new Vector2(0.22f, 0.5f);

        TMP_Text title = UiKit.Label(column, "MOONFLETCH", 76f, UiKit.Ink, TextAlignmentOptions.Center, 96f, true);
        title.characterSpacing = 4f;
        title.textWrappingMode = TextWrappingModes.NoWrap;
        UiKit.Ornament(column);
        UiKit.Label(column, Loc.T("tagline"), 34f, UiKit.Ink, TextAlignmentOptions.Center, 48f, false, true);

        int count = StageSession.Count;
        UiKit.Label(column, Loc.F("moons_total", Progress.TotalMoons(count), count * 3), 26f, UiKit.Faded, TextAlignmentOptions.Center, 46f);

        bool started = Progress.Unlocked > 0 || Progress.Best(0) > 0;
        Button play = UiKit.MakeButton(column, Loc.T(started ? "continue" : "play"), controller.PlayGame);
        UiKit.MakeButton(column, Loc.T("stages"), ShowStages);
        UiKit.MakeButton(column, Loc.T("settings"), ShowSettings);
        UiKit.MakeButton(column, Loc.T("credits"), ShowCredits);
        UiKit.MakeButton(column, Loc.T("quit"), controller.QuitGame);
        UiKit.Select(play);
    }

    private void ShowStages()
    {
        RectTransform root = NewScreen("Stages");
        UiKit.Fill(root, UiKit.Scrim);
        RectTransform column = UiKit.Column(root, 1220f, 20f);
        UiKit.Title(column, Loc.T("stages"));

        RectTransform gridRect = UiKit.Node("Grid", column);
        var grid = gridRect.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(260f, 150f);
        grid.spacing = new Vector2(18f, 18f);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 4;
        grid.childAlignment = TextAnchor.UpperCenter;

        StageDefinition[] stages = StageSession.Catalog.stages;
        int rows = Mathf.CeilToInt(stages.Length / 4f);
        gridRect.gameObject.AddComponent<LayoutElement>().preferredHeight = rows * 150f + (rows - 1) * 18f;

        Button first = null;
        for (int i = 0; i < stages.Length; i++)
        {
            int index = i;
            bool locked = index > Progress.Unlocked;
            string subtitle = locked ? Loc.T("locked") : stages[index].title;

            Button button = UiKit.MakeButton(gridRect, $"<size=46>{index + 1}</size>\n<font=\"{UiKit.BodyFont.name}\"><size=26>{subtitle}</size></font>",
                () => controller.PlayStage(index), 150f);
            button.interactable = !locked;

            var label = (RectTransform)button.GetComponentInChildren<TMP_Text>().transform;
            label.offsetMin = new Vector2(0f, 30f);

            RectTransform moons = UiKit.Moons(button.transform, Progress.Moons(index), 3, 20f);
            moons.anchorMin = new Vector2(0.5f, 0f);
            moons.anchorMax = new Vector2(0.5f, 0f);
            moons.sizeDelta = new Vector2(120f, 26f);
            moons.anchoredPosition = new Vector2(0f, 22f);

            if (first == null && !locked) first = button;
        }

        UiKit.MakeButton(column, Loc.T("back"), ShowMain);
        UiKit.Select(first);
    }

    private void ShowSettings()
    {
        RectTransform root = NewScreen("Settings");
        UiKit.Fill(root, UiKit.Scrim);
        UiKit.Select(SettingsPanel.Build(root, ShowMain, ShowSettings));
    }

    private void ShowCredits()
    {
        RectTransform root = NewScreen("Credits");
        UiKit.Fill(root, UiKit.Scrim);
        RectTransform column = UiKit.Column(root, 900f);
        UiKit.Title(column, Loc.T("credits"));
        UiKit.Label(column, Loc.T("credits_body"), 32f, UiKit.Ink, TextAlignmentOptions.Center, 300f);
        UiKit.Select(UiKit.MakeButton(column, Loc.T("back"), ShowMain));
    }
}
