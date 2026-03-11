using UnityEngine;

public class BloodFeed : MonoBehaviour
{
    [Header("Dependencies")]
    public DurabilityManager durabilityManager;
    public PlayerStats playerStats;

    /// <summary>
    /// To be called by the Combat Manager or Enemy script exactly when an enemy dies.
    /// Feeds EXP into the equipped weapon if it is cursed/living.
    /// </summary>
    public void OnEnemySlain(int expReward)
    {
        if (durabilityManager == null || durabilityManager.equippedItem == null) return;

        ItemData weapon = durabilityManager.equippedItem;

        // If the player isn't using a living weapon, they just get normal player EXP
        if (!weapon.isLivingWeapon)
        {
            if (playerStats != null)
            {
                playerStats.GainExp(expReward);
            }
            return;
        }

        // --- LIVING WEAPON LOGIC ---
        Debug.LogWarning($"The {weapon.itemName} drinks the blood of the fallen...");
        
        int previousLevel = weapon.level;
        
        // Weapon absorbs the exp instead of the player
        weapon.GainExp(expReward);

        // If the weapon leveled up from that kill
        if (weapon.level > previousLevel)
        {
            ApplyWeaponLevelUpBonuses(weapon);
        }
    }

    /// <summary>
    /// Instantly increases the player's permanent stats when their Living Weapon levels up.
    /// </summary>
    private void ApplyWeaponLevelUpBonuses(ItemData weapon)
    {
        if (playerStats == null) return;

        Debug.LogWarning($"*** LIVING WEAPON LEVEL UP: {weapon.itemName} is now Level {weapon.level} ***");
        
        // In DurabilityManager, the strBonus is usually applied ON EQUIP.
        // Because the weapon just leveled up while already in our hands, 
        // we need to dynamically add the *difference* in strength to our current stats.
        
        playerStats.strength += weapon.strBonusPerLevel;
        
        Debug.LogWarning($"The weapon digs deeper into your arm. Permanent Strength +{weapon.strBonusPerLevel}! (Total: {playerStats.strength})");
        
        // Optional: It could also cost Max Sanity every time it levels up
        playerStats.maxSanity -= 5f;
        if (playerStats.sanity > playerStats.maxSanity)
        {
            playerStats.sanity = playerStats.maxSanity;
        }
        Debug.LogWarning("You feel a piece of your mind slip away... (Max Sanity -5)");
    }
}
