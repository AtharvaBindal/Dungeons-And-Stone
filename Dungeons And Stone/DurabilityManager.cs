using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class DurabilityManager : MonoBehaviour
{
    private PlayerStats playerStats;

    [Header("Current Equipment")]
    public ItemData equippedItem;
    public float currentWeaponDurability = 0f;

    [Header("Penalties")]
    public bool isShatteredPenaltyActive = false;

    // Keep track of applied living weapon bonuses to remove them later
    private int currentLivingWeaponStrBonus = 0;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    /// <summary>
    /// Equips a new item, resetting its durability to its max/starting value.
    /// Clears any shattered penalties.
    /// </summary>
    public void EquipWeapon(ItemData newItem)
    {
        // Handle unequipping
        if (equippedItem != null)
        {
            // Remove previous item weight
            playerStats.currentCarryingWeight -= equippedItem.weight;

            if (equippedItem.isLivingWeapon)
            {
                Debug.LogError($"--- CURSE OF THE LIVING WEAPON --- \nYou abandoned the {equippedItem.itemName}! It tears at your soul as you put it away.");
                playerStats.health -= 50; // Huge damage penalty
                playerStats.DrainSanity(30f); // Huge sanity penalty
                
                // Remove its stat bonuses
                playerStats.strength -= currentLivingWeaponStrBonus;
                currentLivingWeaponStrBonus = 0;
                
                if (playerStats.health <= 0)
                {
                    playerStats.health = 0;
                    Debug.LogError("The weapon's curse killed you.");
                }
            }
        }

        equippedItem = newItem;
        
        // Only reset durability if it's NOT a living weapon (living weapons keep their state)
        if (!newItem.isLivingWeapon)
        {
            currentWeaponDurability = newItem.startingDurability;
        }
        
        playerStats.AddCarryWeight(newItem.weight);

        // Remove shattered stat penalty when equipping a brand new item
        if (isShatteredPenaltyActive)
        {
            isShatteredPenaltyActive = false;
            playerStats.strength += 5; // Example penalty removal
            Debug.Log("Shattered penalty removed! You feel confident again.");
        }

        // Apply new living weapon bonuses
        if (newItem.isLivingWeapon)
        {
            currentLivingWeaponStrBonus = newItem.strBonusPerLevel * newItem.level;
            playerStats.strength += currentLivingWeaponStrBonus;
            Debug.LogWarning($"Equipped the living weapon {newItem.itemName}. You feel it bonding with your flesh. (Strength +{currentLivingWeaponStrBonus})");
        }

        Debug.Log($"Equipped {newItem.itemName}. Durability: {currentWeaponDurability}/{newItem.maxDurability}");
    }

    /// <summary>
    /// Handled when the player attacks things. Scales based on Player's Class.
    /// </summary>
    public void HandleAttackDegradation()
    {
        if (equippedItem == null || currentWeaponDurability <= 0f) return;

        float baseLoss = 1f;

        // Class specific rules
        if (playerStats.CurrentClass != null)
        {
            if (playerStats.CurrentClass.className.Contains("Barbarian"))
            {
                baseLoss *= 2f; // Barbarians hit harder, reducing lifespan
            }
        }

        currentWeaponDurability -= baseLoss;
        Debug.Log($"Weapon degraded by {baseLoss}. Current: {currentWeaponDurability}/{equippedItem.maxDurability}");

        if (currentWeaponDurability <= 0f)
        {
            TriggerShatterEvent();
        }
    }

    private void TriggerShatterEvent()
    {
        currentWeaponDurability = 0f;
        
        Debug.LogError($"--- *SHATTER* ---");
        Debug.LogError($"Your {equippedItem.itemName} broke into pieces!");
        
        // Permanent stat penalty until a new weapon is swapped in
        if (!isShatteredPenaltyActive)
        {
            isShatteredPenaltyActive = true;
            playerStats.strength -= 5; // Heavy blow to offense functionality
            Debug.LogWarning("You are suffering from the 'Shattered' penalty. (Strength -5)");
        }
    }

    /// <summary>
    /// Uses materials to fix the weapon. Dwarves gain an enormous bonus.
    /// Returns true if repaired successfully.
    /// </summary>
    public bool RepairWeapon(float repairAmount, int materialCost, EconomyManager economy)
    {
        if (equippedItem == null) return false;

        // Enforce payment
        if (economy != null && !economy.SpendCurrency(materialCost))
        {
            Debug.LogWarning("Not enough materials/currency to repair this item!");
            return false;
        }

        // Dwarf racial bonus calculation
        if (playerStats.CurrentClass != null && playerStats.CurrentClass.className.Contains("Dwarf"))
        {
            Debug.Log($"Dwarf Craftsmanship! Bonus repair multiplier applied.");
            repairAmount *= 1.5f; // +50% extra durability restored
        }

        currentWeaponDurability += repairAmount;

        if (currentWeaponDurability > equippedItem.maxDurability)
        {
            currentWeaponDurability = equippedItem.maxDurability;
        }

        Debug.Log($"Weapon Repaired. New Durability: {currentWeaponDurability}");
        return true;
    }
}
