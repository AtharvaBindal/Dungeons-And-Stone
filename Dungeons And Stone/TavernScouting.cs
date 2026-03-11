using UnityEngine;

public class TavernScouting : MonoBehaviour
{
    [Header("Dependencies")]
    public PlayerStats playerStats;
    public InnManager innManager;

    [Header("Scouting Settings")]
    public float baseScoutChance = 5f; // Base 5% chance every night
    
    // How much each point of Fame increases the chance by (e.g. 100 Fame = +10% chance)
    public float fameScoutModifier = 0.1f; 

    // We can use the 'partyRecruitBonus' from the InnManager
    // e.g. Resting at a level 7 inn gives a massive flat +150 to the roll.

    /// <summary>
    /// To be called by the InnManager whenever the player Rests.
    /// It rolls to see if an elite mercenary or high-tier guild approaches the player.
    /// </summary>
    public void RollForScouting()
    {
        if (playerStats == null || innManager == null) return;

        // 1. Calculate the player's total recruitment appeal
        // Fame is permanent, partyRecruitBonus depends on which tier of Inn they just slept at.
        float totalAppeal = (playerStats.fame * fameScoutModifier) + innManager.GetCurrentPartyBonus();
        
        float finalScoutChance = baseScoutChance + totalAppeal;
        
        // 2. Roll a 100-sided die
        float roll = Random.Range(0f, 100f);

        Debug.Log($"Scouting Roll: {roll} vs target {finalScoutChance}% (Fame: {playerStats.fame}, Inn Bonus: {innManager.GetCurrentPartyBonus()})");

        if (roll <= finalScoutChance)
        {
            TriggerScoutingEvent();
        }
        else
        {
            Debug.Log("No one approached you in the Tavern tonight.");
        }
    }

    private void TriggerScoutingEvent()
    {
        Debug.LogWarning("--- SCOUTING EVENT TRIGGERED ---");
        
        // In a full game, this would open a UI letting you hire an NPC companion or join a guild.
        // For now, depending on the player's fame, we'll log different qualities of scouts.

        if (playerStats.fame > 500)
        {
            Debug.LogWarning("A representative from the Royal Vanguard has offered you a lucrative contract!");
        }
        else if (playerStats.fame > 100)
        {
            Debug.LogWarning("An experienced Labyrinth Mercenary offers to join your party for half their usual fee.");
        }
        else
        {
            Debug.LogWarning("A novice adventurer asks if they can tag along behind you for safety.");
        }
    }
}
