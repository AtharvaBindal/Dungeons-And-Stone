using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterTrait", menuName = "Dungeon and Stone/Character Trait")]
public class CharacterTrait : ScriptableObject
{
    [Header("Basic Info")]
    public string traitName;
    [TextArea] public string description;

    [Header("Gacha Settings")]
    [Tooltip("Higher weight means it is more likely to be pulled when randomizing.")]
    public float dropWeight = 10f; 

    [Header("Stat Multipliers")]
    public float strengthMultiplier = 1f;
    public float vitalityMultiplier = 1f;
    public float agilityMultiplier = 1f;
    public float maxHpMultiplier = 1f;
    public float maxSpiritMultiplier = 1f;

    [Header("Flat Bonuses")]
    public int flatStrengthBonus = 0;
    public int flatVitalityBonus = 0;
    public int flatAgilityBonus = 0;
    public int flatHpBonus = 0;
    public int flatSpiritBonus = 0;
}
