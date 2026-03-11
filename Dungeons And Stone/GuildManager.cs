using UnityEngine;

public enum GuildTag
{
    None,
    Stone,
    Copper,
    Iron,
    Silver,
    Gold
}

[RequireComponent(typeof(EconomyManager))]
public class GuildManager : MonoBehaviour
{
    [Header("Player Rank")]
    public GuildTag currentTag = GuildTag.Stone;

    [Header("Testing Fees")]
    public int copperTestFee = 2000;
    public int ironTestFee = 10000;

    private EconomyManager economy;

    private void Awake()
    {
        economy = GetComponent<EconomyManager>();
    }

    /// <summary>
    /// Player requests to take the Guild Exam to rank up.
    /// Deducts fee and triggers the Maw entry to a Boss room.
    /// </summary>
    public void RequestPromotionExam()
    {
        int requiredFee = 0;
        GuildTag nextRank = currentTag;

        switch (currentTag)
        {
            case GuildTag.Stone: 
                requiredFee = copperTestFee; 
                nextRank = GuildTag.Copper; 
                break;
            case GuildTag.Copper: 
                requiredFee = ironTestFee; 
                nextRank = GuildTag.Iron; 
                break;
            default:
                Debug.Log("Guild: There are no further exams available at this branch.");
                return;
        }

        if (economy.SpendCurrency(requiredFee))
        {
            Debug.LogWarning($"--- PROMOTION EXAM --- \nFee of {requiredFee} Silver paid. You are now being summoned to the Boss Floor. Survive, and you will become a {nextRank} tag.");
            // Here you would hook into the SceneManager to load a specific Boss Floor scene
        }
        else
        {
            Debug.LogError($"Guild: You cannot afford the {requiredFee} Silver exam fee.");
        }
    }

    /// <summary>
    /// Called when the player successfully beats a Boss Floor.
    /// </summary>
    public void CompleteExam(GuildTag newTag)
    {
        currentTag = newTag;
        Debug.LogWarning($"--- EXAM CLEARED --- \nYou are now a certified {currentTag} Rank Adventurer! New items unlocked at the Guild Shop.");
    }
}
