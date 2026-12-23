using UnityEngine;

/// Everything the game puts in front of the archer.
[CreateAssetMenu(menuName = "Moonfletch/Catalog")]
public class Catalog : ScriptableObject
{
    public PlaceCard[] places;
    [Tooltip("In the order of Kind")] public MarkView[] marks;
    public BossView[] bosses;
    public BowRig[] bows;
    public ArrowView arrow;
    public AudioClip menuSong, bossSong;

    public static readonly string[] MarkIcons = { "Face", "Balloon", "Lantern", "Hare", "Boar", "Stag", "Owl", "Shield", "Lantern" };
    public static readonly string[] BossIcons = { "Scarecrow", "AntlerKing", "DeepOne", "Gargoyle", "MoonHare" };
    public static readonly string[] BowIcons = { "BowYew", "BowHunter", "BowLong", "BowRecurve", "BowHorn", "BowArbalest" };
    public static readonly string[] ShaftIcons = { "ShaftField", "ShaftBroadhead", "ShaftFlight", "ShaftBodkin", "ShaftTwin", "ShaftWhistler", "ShaftEmber", "ShaftMoon" };
}
