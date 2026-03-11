using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ActiveSkill
{
    public string skillName;
    [TextArea] public string description;
    public float staminaCost;
    public int spiritCost;
    
    // In a full game, you might use UnityEvents or a string ID mapped to a SkillDictionary here
    // public UnityEvent OnSkillActivated;
}
using System.Collections.Generic;

public enum MutationRarity
{
    Common,
    Rare,
    Corrupted
}

[System.Serializable]
public class Mutation
{
    public string mutationName;
    public MutationRarity rarity;
    [TextArea] public string description;
    
    [Header("Gacha Settings")]
    public float dropWeight = 10f;

    [Header("Stat Changes")]
    public int flatStrengthChange;
    public int flatVitalityChange;
    public int flatAgilityChange;
    public int flatMaxHpChange;
    
    [Header("Drain Multipliers")]
    [Tooltip("1.0 = normal drain. 2.0 = drains twice as fast.")]
    public float hungerDrainMultiplier = 1f;
    public float staminaDrainMultiplier = 1f;

    [Header("Active Skill Granted")]
    public ActiveSkill grantedSkill; // Can be null if it's purely a stat mutation
}

[CreateAssetMenu(fileName = "NewEssenceLibrary", menuName = "Dungeon and Stone/Essence Library")]
public class EssenceLibrary : ScriptableObject
{
    public List<Mutation> availableMutations = new List<Mutation>();

    /// <summary>
    /// Rolls for a random mutation based on drop weights.
    /// Returns null if the library is empty.
    /// </summary>
    public Mutation RollRandomMutation()
    {
        if (availableMutations.Count == 0) return null;

        float totalWeight = 0f;
        foreach (var mut in availableMutations)
        {
            totalWeight += mut.dropWeight;
        }

        float randomVal = Random.Range(0f, totalWeight);
        float currentSum = 0f;

        foreach (var mut in availableMutations)
        {
            currentSum += mut.dropWeight;
            if (randomVal <= currentSum)
            {
                return mut;
            }
        }

        return availableMutations[0]; // Fallback
    }
}
