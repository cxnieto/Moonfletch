using System;
using UnityEngine;
using UnityEngine.UI;

public static class SettingsPanel
{
    public static Selectable Build(Transform parent, Action onBack, Action onRebuild)
    {
        RectTransform column = UiKit.Column(parent, 900f);
        UiKit.Title(column, Loc.T("settings"));

        Slider first = UiKit.SliderRow(column, Loc.T("volume"), 0f, 1f, GameSettings.Volume, v => GameSettings.Volume = v);
        UiKit.SliderRow(column, Loc.T("sensitivity"), 0.2f, 3f, GameSettings.Sensitivity, v => GameSettings.Sensitivity = v);

        Toggle(column, "invert_y", () => GameSettings.InvertY, v => GameSettings.InvertY = v);
        Toggle(column, "killcam", () => GameSettings.KillCamEnabled, v => GameSettings.KillCamEnabled = v);
        Toggle(column, "fullscreen", () => GameSettings.Fullscreen, v => GameSettings.Fullscreen = v);

        UiKit.MakeButton(column, $"{Loc.T("language")}: {Loc.T("language_name")}", () =>
        {
            GameSettings.Language = GameSettings.Language == Language.English ? Language.Spanish : Language.English;
            onRebuild?.Invoke();
        });

        UiKit.MakeButton(column, Loc.T("back"), () =>
        {
            GameSettings.Save();
            onBack?.Invoke();
        });

        return first;
    }

    private static void Toggle(Transform parent, string key, Func<bool> get, Action<bool> set)
    {
        Button button = null;
        button = UiKit.MakeButton(parent, Label(key, get()), () =>
        {
            bool value = !get();
            set(value);
            UiKit.SetLabel(button, Label(key, value));
        });
    }

    private static string Label(string key, bool on) => $"{Loc.T(key)}: {Loc.T(on ? "on" : "off")}";
}
