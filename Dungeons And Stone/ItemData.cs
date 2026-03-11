using UnityEngine;

public enum EquipmentSlot
{
    Weapon,
    Head,
    Chest,
    Legs,
    Accessory
}

[CreateAssetMenu(fileName = "NewItemData", menuName = "Dungeon and Stone/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemName;
    [TextArea] public string description;

    [Header("Labyrinth Stats")]
    public float weight = 1f;
    
    [Header("Town & Economy Stats")]
    public int baseValue = 10;
    public bool isAppraised = true; // High rank items drop as false

    [Header("Equipment Settings")]
    public EquipmentSlot equipSlot = EquipmentSlot.Weapon;
    
    [Header("Grid Inventory (Tetris)")]
    public int gridWidth = 1;
    public int gridHeight = 1;

    [Header("Combat Stats")]
    public float baseDamage = 10f;
    public float staminaCost = 20f; // Uniquely assigned per weapon
    
    [Header("Defense Stats (Armor)")]
    public float armorClass = 0f; // Raw damage reduction
    public float movementSpeedPenalty = 0f; // e.g., -0.5 for heavy chests
    
    [Header("Durability")]
    public float maxDurability = 100f;
    public float startingDurability = 100f; 

    [Header("Consumable (e.g. Beast Meat)")]
    public bool isConsumable = false;
    public float hungerRestore = 0f;
    public float sanityDrain = 0f; // Raw meat drains sanity

    [Header("Living Weapon / Cursed Equipment")]
    public bool isLivingWeapon = false;
    public int currentExp = 0;
    public int level = 1;
    public int maxExp = 100;
    
    // How many stats you gain per level of the weapon
    public int strBonusPerLevel = 1;

    public void GainExp(int amount)
    {
        if (!isLivingWeapon) return;

        currentExp += amount;
        if (currentExp >= maxExp)
        {
            currentExp -= maxExp;
            level++;
            // Weapon level scales exponentially
            maxExp = Mathf.RoundToInt(maxExp * 1.5f);
            
            Debug.LogWarning($"Your {itemName} has consumed enough blood and grown to Level {level}!");
        }
    }
}
