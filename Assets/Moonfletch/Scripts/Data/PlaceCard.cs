using System;
using Moonfletch.Core;
using UnityEngine;

/// One of the five places with its eight stages.
[CreateAssetMenu(menuName = "Moonfletch/Place")]
public class PlaceCard : ScriptableObject
{
    [Serializable]
    public class StageLine
    {
        public string title;
        [Tooltip("arrows, wind and marks, with a | between them. Mark.Read knows the words")] [TextArea(2, 6)] public string line;
        [Tooltip("Points for one, two and three moons. In a stage with a big one, arrows left")] public int[] goals = { 1, 3, 6 };
    }

    public string scene, title;
    [TextArea] public string text;
    public Color ink, paper;
    [Tooltip("Where the moon is, and how big")] public Vector3 moon = new(0.3f, 0.34f, 0.9f);
    public float moonSize = 0.035f;
    [Tooltip("What floats in the air: fireflies, spray, snow")] public Color fleck = Color.white;
    public float fleckFall = -0.01f, fleckSize = 0.09f, fleckRate = 9f;
    public AudioClip song;
    public StageLine[] stages;

    public Stage Read(int place, int i)
    {
        var s = Stage.Read(stages[i].line);
        (s.mode, s.place, s.step, s.goals, s.seed) = (Mode.Campaign, place, place * Profile.Each + i, stages[i].goals, 300 + place * Profile.Each + i);
        return s;
    }
}
