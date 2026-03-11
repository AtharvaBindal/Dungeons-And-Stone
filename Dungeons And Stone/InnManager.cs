using UnityEngine;

[System.Serializable]
public struct InnTier
{
    public string tierName;
    public int goldCost;
    public float healthRestorePercentage; // 0.0 to 1.0
    public float staminaRestorePercentage; // 0.0 to 1.0
    public int partyRecruitBonus; // Bonus applied to future tavern spawns
}

public class InnManager : MonoBehaviour
{
    public InnTier[] innTiers;

    [Header("Current Rest State")]
    public int lastRestedTierIndex = -1; // -1 means hasn't rested yet

    [Header("Dependencies")]
    public EconomyManager economyManager;
    public PlayerStats playerStats;
    public WorldClock worldClock;

    private void Awake()
    {
        // Define the 7 Tiers if not set in Inspector
        if (innTiers == null || innTiers.Length != 7)
        {
            InitializeDefaultTiers();
        }
    }

    private void InitializeDefaultTiers()
    {
        innTiers = new InnTier[7];

        innTiers[0] = new InnTier { tierName = "The Gutter", goldCost = 5, healthRestorePercentage = 0.2f, staminaRestorePercentage = 0.5f, partyRecruitBonus = 0 };
        innTiers[1] = new InnTier { tierName = "Common Backroom", goldCost = 15, healthRestorePercentage = 0.4f, staminaRestorePercentage = 0.7f, partyRecruitBonus = 5 };
        innTiers[2] = new InnTier { tierName = "Traveler's Cot", goldCost = 40, healthRestorePercentage = 0.6f, staminaRestorePercentage = 0.9f, partyRecruitBonus = 12 };
        innTiers[3] = new InnTier { tierName = "Merchant's Room", goldCost = 100, healthRestorePercentage = 0.8f, staminaRestorePercentage = 1.0f, partyRecruitBonus = 25 };
        innTiers[4] = new InnTier { tierName = "Guild Hall Bunks", goldCost = 250, healthRestorePercentage = 1.0f, staminaRestorePercentage = 1.0f, partyRecruitBonus = 45 };
        innTiers[5] = new InnTier { tierName = "Nobleman's Suite", goldCost = 600, healthRestorePercentage = 1.0f, staminaRestorePercentage = 1.0f, partyRecruitBonus = 75 };
        innTiers[6] = new InnTier { tierName = "King's Respite", goldCost = 1500, healthRestorePercentage = 1.0f, staminaRestorePercentage = 1.0f, partyRecruitBonus = 150 };
    }

    public void RestAtInn(int tierIndex)
    {
        if (tierIndex < 0 || tierIndex >= innTiers.Length)
        {
            Debug.LogWarning("Invalid Inn Tier selected.");
            return;
        }

        InnTier selectedTier = innTiers[tierIndex];

        // 1. Check if player has enough gold
        if (economyManager != null && economyManager.currentCurrency >= selectedTier.goldCost)
        {
            // 2. Deduct Currency
            economyManager.SpendCurrency(selectedTier.goldCost);

            // 3. Restore Stats
            if (playerStats != null)
            {
                float healAmount = playerStats.maxHp * selectedTier.healthRestorePercentage;
                float stamAmount = playerStats.maxStamina * selectedTier.staminaRestorePercentage;

                playerStats.health = (int)Mathf.Min(playerStats.health + healAmount, playerStats.maxHp);
                playerStats.stamina = Mathf.Min(playerStats.stamina + stamAmount, playerStats.maxStamina);
                
                // playerStats.UpdateUI(); // Uncomment if you have an UpdateUI method
            }

            // 4. Save the rest state for the Party system
            lastRestedTierIndex = tierIndex;
            Debug.Log($"Rested at {selectedTier.tierName}. Party Recruit Bonus is now +{selectedTier.partyRecruitBonus}.");

            // 5. Advance Time
            if (worldClock != null)
            {
                worldClock.AdvanceDays(1);
            }
        }
        else
        {
            Debug.Log("Not enough gold to rest at this Inn Tier.");
        }
    }

    // Helper method for the future Party Recruiting script
    public int GetCurrentPartyBonus()
    {
        if (lastRestedTierIndex >= 0 && lastRestedTierIndex < innTiers.Length)
        {
            return innTiers[lastRestedTierIndex].partyRecruitBonus;
        }
        return 0; // Default bonus if never rested
    }
}
