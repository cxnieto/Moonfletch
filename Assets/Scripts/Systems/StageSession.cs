using UnityEngine;

public static class StageSession
{
    private static int index;

    public static bool OpenStagesOnMenu;

    public static StageCatalog Catalog => StageCatalog.Load();
    public static int Count => Catalog.stages.Length;
    public static StageDefinition Current => Catalog.stages[Index];
    public static bool HasNext => Index + 1 < Count;

    public static int Index
    {
        get => Mathf.Clamp(index, 0, Count - 1);
        set => index = value;
    }
}
