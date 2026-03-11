using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterClass", menuName = "Dungeon and Stone/Character Class")]
public class CharacterClass : ScriptableObject
{
    [Header("Basic Info")]
    public string className;
    [TextArea] public string description;
    public bool isRandomOnly = false;
    public float dropWeight = 10f;

    [Header("Base Stats")]
    public int baseStrength;
    public int baseVitality;
    public int baseAgility;
    public int baseMaxHP;
    public int baseMaxSpirit;

    [Header("Inventory Limit")]
    [Tooltip("How wide the player's Grid Inventory starts out.")]
    public int baseGridWidth = 10;
    [Tooltip("How tall the player's Grid Inventory starts out.")]
    public int baseGridHeight = 10;

    [Header("Mechanics")]
    [TextArea] public string specialMechanicsDescription;
    public bool hasSoulCircuit = true; // True for all except Human usually
    public int baseEssenceCapacity = 1; 

    [Header("Leveling")]
    public string levelUpMechanicName = "Default Level Up";
    public int[] xpMilestones = { 100, 300, 600, 1000, 1500 }; // Example XP needed per rank
}
