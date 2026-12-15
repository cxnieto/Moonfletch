using UnityEngine;

public static class Progress
{
    private const string UnlockedKey = "mf.unlocked";

    public static int Unlocked => PlayerPrefs.GetInt(UnlockedKey, 0);

    public static int Best(int stage) => PlayerPrefs.GetInt($"mf.best.{stage}", 0);

    public static int Moons(int stage) => PlayerPrefs.GetInt($"mf.moons.{stage}", 0);

    public static int TotalMoons(int stageCount)
    {
        int total = 0;
        for (int i = 0; i < stageCount; i++) total += Moons(i);
        return total;
    }

    public static bool Submit(int stage, int score, int moons, int stageCount)
    {
        bool record = score > Best(stage);
        if (record) PlayerPrefs.SetInt($"mf.best.{stage}", score);
        if (moons > Moons(stage)) PlayerPrefs.SetInt($"mf.moons.{stage}", moons);
        if (moons > 0 && stage + 1 < stageCount && stage + 1 > Unlocked) PlayerPrefs.SetInt(UnlockedKey, stage + 1);
        PlayerPrefs.Save();
        return record;
    }
}
