using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public struct ShopItem
{
    public ItemData itemData;
    public int goldCost;
}

public class TownRationShop : MonoBehaviour
{
    [Header("Inventory")]
    public ShopItem[] availableRations;

    [Header("Dependencies")]
    public EconomyManager economyManager;
    public GridInventory playerInventory;
    public PlayerStats playerStats;

    /// <summary>
    /// Attempts to purchase a specific ration from the shop.
    /// Fails if the player doesn't have enough Gold, or doesn't have enough Grid space in their bag.
    /// </summary>
    public void BuyRation(int shopIndex)
    {
        if (shopIndex < 0 || shopIndex >= availableRations.Length)
        {
            Debug.LogWarning("Invalid shop index selected.");
            return;
        }

        ShopItem selectedRation = availableRations[shopIndex];

        // 1. Check Gold
        if (economyManager == null || economyManager.currentCurrency < selectedRation.goldCost)
        {
            Debug.Log($"Not enough gold to buy {selectedRation.itemData.itemName}. Cost: {selectedRation.goldCost}g");
            return;
        }

        // 2. Check Grid Inventory Space (Tetris)
        if (playerInventory == null || !playerInventory.TryAddItem(selectedRation.itemData))
        {
            // The TryAddItem method already handles the Debug logs for failing to find space.
            return;
        }

        // 3. Complete Purchase
        economyManager.SpendCurrency(selectedRation.goldCost);
        Debug.Log($"Successfully purchased {selectedRation.itemData.itemName} for {selectedRation.goldCost}g! It was added to the Grid Inventory.");
    }

    /// <summary>
    /// Manual function to consume food directly from the inventory.
    /// In the future, this would be tied to clicking the item in the UI.
    /// </summary>
    public void ConsumeRationFromInventory(ItemData foodToEat)
    {
        if (foodToEat == null || !foodToEat.isConsumable) return;

        if (playerInventory != null && playerInventory.storedItems.Contains(foodToEat))
        {
            // Restore Hunger
            if (playerStats != null)
            {
                playerStats.hunger = Mathf.Min(playerStats.hunger + foodToEat.hungerRestore, playerStats.maxHunger);
                playerStats.DrainSanity(foodToEat.sanityDrain); // E.g., raw meat drains sanity

                Debug.Log($"Ate {foodToEat.itemName}. Restored {foodToEat.hungerRestore} Hunger. Sanity drain: {foodToEat.sanityDrain}");
            }

            // Remove from bag and free up weight
            playerInventory.storedItems.Remove(foodToEat);
            if (playerStats != null)
            {
                playerStats.currentCarryingWeight = Mathf.Max(0, playerStats.currentCarryingWeight - foodToEat.weight);
            }

            // NOTE: In a full project, you also need to set the `gridSlots` booleans back to `false` 
            // where this item was stored to free up the tetris blocks!
        }
    }
}
