using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public struct HouseLevelData
{
    public string levelName;      // e.g., "Run-down Shack", "Sturdy Cabin", "Manor"
    public int upgradeCost;       // How much gold to reach this level
    public int maintenanceCost;   // How much gold per month to maintain
    public float healthRestorePercentage;  // e.g., 0.4f, 0.8f, 1.0f
    public float staminaRestorePercentage; // e.g., 0.4f, 0.8f, 1.0f
}

public class PlayerHousing : MonoBehaviour
{
    [Header("Housing Tiers")]
    public HouseLevelData[] houseLevels;

    [Header("Current State")]
    public bool isOwned = false;
    public int currentLevelIndex = 0;
    public bool isLockedForMaintenance = false; // True if player missed a payment

    [Header("Dependencies")]
    public EconomyManager economyManager;
    public PlayerStats playerStats;
    public WorldClock worldClock;
    
    // An event you can hook UI or particle effects into when resting
    public UnityEvent OnRestedAtHome; 

    private void Awake()
    {
        if (houseLevels == null || houseLevels.Length == 0)
        {
            InitializeDefaultHouseLevels();
        }
    }

    private void Start()
    {
        // Hook into the WorldClock's monthly event to charge maintenance
        if (worldClock != null)
        {
            worldClock.OnMonthEnded.AddListener(ChargeMonthlyMaintenance);
        }
    }

    private void InitializeDefaultHouseLevels()
    {
        houseLevels = new HouseLevelData[3];
        houseLevels[0] = new HouseLevelData { levelName = "Abandoned Shack", upgradeCost = 5000, maintenanceCost = 50, healthRestorePercentage = 0.4f, staminaRestorePercentage = 0.4f };
        houseLevels[1] = new HouseLevelData { levelName = "Reinforced Cabin", upgradeCost = 25000, maintenanceCost = 200, healthRestorePercentage = 0.8f, staminaRestorePercentage = 0.8f };
        houseLevels[2] = new HouseLevelData { levelName = "Labyrinth Manor", upgradeCost = 100000, maintenanceCost = 1000, healthRestorePercentage = 1.0f, staminaRestorePercentage = 1.0f };
    }

    /// <summary>
    /// Purchases the initial property if the player doesn't already own it.
    /// </summary>
    public void BuyHouse()
    {
        if (isOwned)
        {
            Debug.Log("House is already owned.");
            return;
        }

        int initialCost = houseLevels[0].upgradeCost;
        if (economyManager != null && economyManager.currentCurrency >= initialCost)
        {
            economyManager.SpendCurrency(initialCost);
            isOwned = true;
            currentLevelIndex = 0;
            isLockedForMaintenance = false;
            Debug.Log($"Successfully purchased the {houseLevels[0].levelName}!");
        }
        else
        {
            Debug.Log("Not enough gold to buy the house.");
        }
    }

    /// <summary>
    /// Spends gold to upgrade the house to the next level.
    /// </summary>
    public void UpgradeHouse()
    {
        if (!isOwned)
        {
            Debug.Log("Must buy the house first.");
            return;
        }

        if (currentLevelIndex >= houseLevels.Length - 1)
        {
            Debug.Log("House is fully upgraded.");
            return;
        }

        int nextLevel = currentLevelIndex + 1;
        int cost = houseLevels[nextLevel].upgradeCost;

        if (economyManager != null && economyManager.currentCurrency >= cost)
        {
            economyManager.SpendCurrency(cost);
            currentLevelIndex = nextLevel;
            Debug.Log($"House Upgraded to: {houseLevels[currentLevelIndex].levelName}");
        }
        else
        {
            Debug.Log("Not enough gold to upgrade the house.");
        }
    }

    /// <summary>
    /// Resting at home is free per-night, restores stats based on house quality, 
    /// but provides NO party bonus and NO rumors. Advances time by 1 day.
    /// </summary>
    public void RestAtHouse()
    {
        if (!isOwned)
        {
            Debug.Log("You do not own a house to rest in.");
            return;
        }

        if (isLockedForMaintenance)
        {
            Debug.LogError("House is locked due to unpaid maintenance! Pay your debts first.");
            return;
        }

        if (playerStats != null)
        {
            HouseLevelData currentData = houseLevels[currentLevelIndex];
            
            float healAmount = playerStats.maxHp * currentData.healthRestorePercentage;
            float stamAmount = playerStats.maxStamina * currentData.staminaRestorePercentage;

            playerStats.health = (int)Mathf.Min(playerStats.health + healAmount, playerStats.maxHp);
            playerStats.stamina = Mathf.Min(playerStats.stamina + stamAmount, playerStats.maxStamina);

            Debug.Log($"Rested at {currentData.levelName}. Restored {currentData.healthRestorePercentage * 100}% HP.");

            if (OnRestedAtHome != null) OnRestedAtHome.Invoke();
        }

        if (worldClock != null)
        {
            worldClock.AdvanceDays(1);
        }
    }

    /// <summary>
    /// Triggers when the WorldClock hits a new month. Deducts the maintenance fee.
    /// If the player can't afford it, the house gets locked out.
    /// </summary>
    public void ChargeMonthlyMaintenance()
    {
        if (!isOwned) return;

        int cost = houseLevels[currentLevelIndex].maintenanceCost;
        
        if (economyManager != null)
        {
            if (economyManager.currentCurrency >= cost)
            {
                economyManager.SpendCurrency(cost);
                isLockedForMaintenance = false;
                Debug.Log($"Paid {cost}g for monthly house maintenance.");
            }
            else
            {
                isLockedForMaintenance = true;
                Debug.LogWarning($"FAILED TO PAY MAINTENANCE ({cost}g required). House is locked!");
            }
        }
    }

    /// <summary>
    /// Called manually by the player to clear their debt and unlock the house if they missed the monthly payment.
    /// </summary>
    public void PayOverdueMaintenance()
    {
        if (!isLockedForMaintenance)
        {
            Debug.Log("Maintenance is already paid up.");
            return;
        }

        int cost = houseLevels[currentLevelIndex].maintenanceCost;
        if (economyManager != null && economyManager.currentCurrency >= cost)
        {
            economyManager.SpendCurrency(cost);
            isLockedForMaintenance = false;
            Debug.Log("Maintenance debt cleared! House is unlocked.");
        }
        else
        {
            Debug.Log("Still not enough gold to clear maintenance debt.");
        }
    }
}
