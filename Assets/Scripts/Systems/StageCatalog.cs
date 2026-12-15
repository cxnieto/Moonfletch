using System;
using UnityEngine;

[Serializable]
public class StageDefinition
{
    public string title = "Stage";
    public float distance = 30f;
    public float windMin;
    public float windMax;
    public int arrows = 5;
    public float targetDiameter = 2f;
    public float moveAmplitude;
    public float moveSpeed;

    public StageDefinition() { }

    public StageDefinition(string title, float distance, float windMin, float windMax, int arrows,
                           float targetDiameter, float moveAmplitude = 0f, float moveSpeed = 0f)
    {
        this.title = title;
        this.distance = distance;
        this.windMin = windMin;
        this.windMax = windMax;
        this.arrows = arrows;
        this.targetDiameter = targetDiameter;
        this.moveAmplitude = moveAmplitude;
        this.moveSpeed = moveSpeed;
    }

    public bool Moves => moveAmplitude > 0f && moveSpeed > 0f;
}

[CreateAssetMenu(menuName = "Moonfletch/Stage Catalog", fileName = "StageCatalog")]
public class StageCatalog : ScriptableObject
{
    public StageDefinition[] stages = Defaults();
    [Range(0f, 1f)] public float oneMoon = 0.4f;
    [Range(0f, 1f)] public float twoMoons = 0.65f;
    [Range(0f, 1f)] public float threeMoons = 0.85f;
    public int streakBonus = 5;

    private static StageCatalog cached;

    public static StageCatalog Load()
    {
        if (cached != null) return cached;

        cached = Resources.Load<StageCatalog>("StageCatalog");
        if (cached == null) cached = CreateInstance<StageCatalog>();
        if (cached.stages == null || cached.stages.Length == 0) cached.stages = Defaults();
        return cached;
    }

    public static StageDefinition[] Defaults() => new[]
    {
        new StageDefinition("First Light", 20f, 0f, 0f, 5, 2.2f),
        new StageDefinition("Still Air", 25f, 0f, 3f, 5, 2f),
        new StageDefinition("Crosswind", 30f, 2f, 5f, 5, 2f),
        new StageDefinition("Owl's Watch", 35f, 3f, 6f, 5, 1.8f),
        new StageDefinition("Drifting Mark", 35f, 0f, 0f, 5, 1.8f, 2f, 0.35f),
        new StageDefinition("Gale Line", 40f, 4f, 8f, 6, 1.8f),
        new StageDefinition("Wandering Moon", 45f, 3f, 6f, 6, 1.7f, 2.5f, 0.4f),
        new StageDefinition("Long Shadow", 50f, 5f, 9f, 6, 1.6f),
        new StageDefinition("Cold Front", 55f, 6f, 10f, 6, 1.5f),
        new StageDefinition("Restless Target", 55f, 4f, 8f, 6, 1.5f, 3.5f, 0.5f),
        new StageDefinition("Hunter's Moon", 60f, 7f, 11f, 7, 1.4f, 2f, 0.45f),
        new StageDefinition("Moonfall", 65f, 8f, 12f, 7, 1.3f, 4f, 0.55f),
    };
}
