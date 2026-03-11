using UnityEngine;
using System.Collections.Generic;

public class TownBlacksmith : MonoBehaviour
{
    [Header("Dependencies")]
    public EconomyManager economyManager;
    public PlayerStats playerStats;
    public GridInventory playerInventory;
    public DurabilityManager durabilityManager;

    [Header("Costs")]
    public int baseAppraisalCost = 50;
    
    // Repair cost multipliers based on weapon rank/tier
    // e.g., low tier = 1x multiplier, high tier = 5x multiplier
    [Header("Repair Scaling")]
    public float baseRepairCostPerDurabilityPoint = 0.5f;

    /// <summary>
    /// Appraises a specific item from the player's inventory, revealing its true stats.
    /// Higher rank items might cost more to appraise.
    /// </summary>
    public void AppraiseItem(ItemData itemToAppraise)
    {
        if (itemToAppraise == null)
        {
            Debug.LogWarning("No item selected for appraisal.");
            return;
        }

        if (itemToAppraise.isAppraised)
        {
            Debug.Log($"{itemToAppraise.itemName} is already appraised.");
            return;
        }

        // Cost scales slightly with the item's inherent value/weight
        int totalAppraisalCost = Mathf.RoundToInt(baseAppraisalCost + (itemToAppraise.weight * 2f));

        if (economyManager != null && economyManager.currentCurrency >= totalAppraisalCost)
        {
            economyManager.SpendCurrency(totalAppraisalCost);
            itemToAppraise.isAppraised = true;
            Debug.Log($"Successfully Appraised: {itemToAppraise.itemName}! Stats revealed.");
            
            // In a real UI, this is where you'd trigger a popup showing the newly revealed baseDamage/stats
        }
        else
        {
            Debug.LogWarning($"Not enough gold to appraise {itemToAppraise.itemName}. Cost: {totalAppraisalCost}g");
        }
    }

    /// <summary>
    /// Fully restores the currently equipped weapon's durability.
    /// Uses the existing DurabilityManager method, calculating the dynamic cost beforehand.
    /// </summary>
    public void PayToRepairEquippedWeapon()
    {
        if (durabilityManager == null || durabilityManager.equippedItem == null)
        {
            Debug.LogWarning("No weapon currently equipped to repair.");
            return;
        }

        ItemData weapon = durabilityManager.equippedItem;
        
        float missingDurability = weapon.maxDurability - durabilityManager.currentWeaponDurability;
        
        if (missingDurability <= 0)
        {
            Debug.Log($"{weapon.itemName} is already at maximum durability.");
            return;
        }

        // The more max durability a weapon has, AND the heavier it is, the more expensive it is to fix
        float tierMultiplier = 1f + (weapon.weight / 10f); // e.g. 50 weight weapon = 6x cost multiplier
        
        int totalRepairCost = Mathf.RoundToInt(missingDurability * baseRepairCostPerDurabilityPoint * tierMultiplier);

        // Attempt the repair via the DurabilityManager (which handles Dwarf bonuses and currency spending)
        bool success = durabilityManager.RepairWeapon(missingDurability, totalRepairCost, economyManager);

        if (success)
        {
            Debug.Log($"Paid {totalRepairCost}g to fully repair {weapon.itemName}.");
        }
        else
        {
            Debug.LogWarning($"Not enough gold to repair. Cost: {totalRepairCost}g");
        }
    }

    /// <summary>
    /// Looks through the player's GridInventory and tells them how many items are currently unappraised.
    /// Useful for UI prompts: "You have 3 unappraised items. Appraise all for 250g?"
    /// </summary>
    public int CountUnappraisedItems()
    {
        if (playerInventory == null) return 0;

        int count = 0;
        foreach (var item in playerInventory.storedItems)
        {
            if (item != null && !item.isAppraised)
            {
                count++;
            }
        }
        return count;
    }
}
