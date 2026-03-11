using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class ClassLevelSystem : MonoBehaviour
{
    private PlayerStats playerStats;

    [Header("Leveling Data")]
    public int currentRankIndex = 0;
    public int currentXP = 0;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    public void AddXP(int amount)
    {
        currentXP += amount;
        Debug.Log($"Gained {amount} XP. Total: {currentXP}");
        CheckLevelUp();
    }

    private void CheckLevelUp()
    {
        if (playerStats == null || playerStats.CurrentClass == null) return;

        CharacterClass cClass = playerStats.CurrentClass;

        // Check if we haven't maxed out the milestones
        if (currentRankIndex < cClass.xpMilestones.Length)
        {
            int requiredXP = cClass.xpMilestones[currentRankIndex];

            if (currentXP >= requiredXP)
            {
                // Level Up!
                currentXP -= requiredXP;
                currentRankIndex++;

                TriggerClassRankUpMechanic(cClass);
                
                // Recursively check in case they gained enough XP to level up multiple times
                CheckLevelUp(); 
            }
        }
    }

    private void TriggerClassRankUpMechanic(CharacterClass cClass)
    {
        string mechanicName = cClass.levelUpMechanicName;
        
        Debug.LogWarning($"--- RANK UP! --- \nReached Rank {currentRankIndex + 1}!");
        Debug.LogWarning($"Class Mechanic Triggered: {mechanicName}");

        // Apply a basic stat boost for leveling up
        playerStats.strength += 2;
        playerStats.vitality += 2;
        playerStats.agility += 2;
        playerStats.maxHp += 10;
        playerStats.health = playerStats.maxHp; // Heal on level up

        // In a fully developed game, you would use a switch statement or interface 
        // here to trigger specific visual/gameplay logic based on the class.
        if (cClass.className.Contains("Barbarian"))
        {
            Debug.Log("The tribal shaman grants you a new Tattoo. Physical resilience increased!");
        }
        else if (cClass.className.Contains("Fairy"))
        {
            Debug.Log("The Ritual of the Queen is complete. Your spirit capacity expands!");
            playerStats.maxSpirit += 20;
        }
        else if (cClass.className.Contains("Mage"))
        {
            Debug.Log("The academy awards you a new Artifact of power!");
        }
    }
}
