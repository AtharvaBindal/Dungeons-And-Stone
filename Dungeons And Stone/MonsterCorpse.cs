using UnityEngine;

public class MonsterCorpse : MonoBehaviour
{
    [Header("Harvest Setup")]
    public string monsterName = "Unknown Beast";
    public ItemData[] possibleDrops;
    
    public bool isHarvested = false;

    /// <summary>
    /// Player calls this when interacting. Player must have dagger.
    /// </summary>
    public void Harvest(DurabilityManager playerDurability, GridInventory playerInventory)
    {
        if (isHarvested)
        {
            Debug.Log("This corpse has already been stripped bare.");
            return;
        }

        if (playerDurability == null || playerDurability.equippedItem == null)
        {
            Debug.LogError("You need a weapon to harvest the corpse!");
            return;
        }

        // Simulating the dagger losing durability during carving
        // In the novel, carving a tough monster ruins cheap knives.
        Debug.Log($"Carving up the {monsterName}...");

        if (playerDurability.equippedItem.isLivingWeapon)
        {
            Debug.Log($"The {playerDurability.equippedItem.itemName} drinks the monster's blood.");
            playerDurability.equippedItem.GainExp(25); // Hardcoded amount for now
            // Living weapons repair themselves by drinking blood
            if (playerDurability.currentWeaponDurability < playerDurability.equippedItem.maxDurability)
            {
                playerDurability.currentWeaponDurability += 5f;
            }
        }
        else
        {
            playerDurability.HandleAttackDegradation(); // Degrades normal weapon
        }

        isHarvested = true;

        if (possibleDrops.Length == 0)
        {
            Debug.Log("It yielded nothing of value.");
            return;
        }

        // Give a random drop
        ItemData drop = possibleDrops[Random.Range(0, possibleDrops.Length)];
        
        // Attempt to store it in the backpack grid
        if (playerInventory != null)
        {
            bool success = playerInventory.TryAddItem(drop);
            if (!success)
            {
                Debug.LogWarning($"You dropped the {drop.itemName} on the floor. No space in backpack.");
                // Would spawn physical item prefb here
            }
        }
        
        // Visual cleanup
        Destroy(gameObject, 2f); 
    }
}
