using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(PlayerStats))]
public class SoulCircuit : MonoBehaviour
{
    [Header("Dependencies")]
    private PlayerStats playerStats;
    public EssenceLibrary essenceLibrary;

    [Header("Soul Storage & Skills")]
    public int currentSoulPower = 0;
    public int essenceSlotCapacity = 1;

    public List<ActiveSkill> acquiredSkills = new List<ActiveSkill>();

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    /// <summary>
    /// Looks at the Essence Library and previews the math to the player
    /// </summary>
    public void PreviewFate()
    {
        if (essenceLibrary == null || essenceLibrary.availableMutations.Count == 0)
        {
            Debug.Log("No Fate to preview. The Essence Library is empty.");
            return;
        }

        Debug.LogWarning("--- PREVIEWING FATE ---");
        
        float totalWeight = 0f;
        foreach (var mut in essenceLibrary.availableMutations)
        {
            totalWeight += mut.dropWeight;
        }

        foreach (var mut in essenceLibrary.availableMutations)
        {
            float percentage = (mut.dropWeight / totalWeight) * 100f;
            Debug.Log($"[{mut.rarity}] {mut.mutationName}: {Mathf.RoundToInt(percentage)}% Chance");
        }
        
        Debug.LogWarning("Will you gamble on your humanity?");
    }

    /// <summary>
    /// Attempts to absorb a soul value. 
    /// Rolls for a mutation if successful.
    /// </summary>
    public void AbsorbSoul(int soulValue)
    {
        if (playerStats == null || playerStats.CurrentClass == null)
        {
            Debug.LogError("SoulCircuit: Cannot absorb soul because PlayerStats or CharacterClass is missing.");
            return;
        }

        if (!playerStats.CurrentClass.hasSoulCircuit)
        {
            Debug.Log($"Soul Absorption Failed: The human body of a {playerStats.CurrentClass.className} lacks a Soul Circuit!");
            return;
        }

        // Add to pool
        currentSoulPower += soulValue;
        Debug.Log($"Absorbed Soul! (+{soulValue} Power). Total Soul Power: {currentSoulPower}");

        // Attempt Mutation Gacha
        if (essenceLibrary != null)
        {
            // Give it a 15% chance to mutate on any soul absorption
            float mutationChance = 0.15f; 
            if (Random.value <= mutationChance)
            {
                TriggerMutation();
            }
        }
    }

    private void TriggerMutation()
    {
        Mutation newMutation = essenceLibrary.RollRandomMutation();
        if (newMutation != null)
        {
            Debug.LogWarning($"*** ESSENCE MUTATION TRIGGERED! *** \nYou gained: {newMutation.mutationName} ({newMutation.rarity})!\n{newMutation.description}");

            // Check if it grants an Active Skill
            if (newMutation.grantedSkill != null && !string.IsNullOrEmpty(newMutation.grantedSkill.skillName))
            {
                HandleEssenceSkillGain(newMutation.grantedSkill);
            }
            
            // Apply it to the stats unconditionally
            playerStats.ApplyMutation(newMutation);
        }
    }

    private void HandleEssenceSkillGain(ActiveSkill newSkill)
    {
        if (acquiredSkills.Count < essenceSlotCapacity)
        {
            acquiredSkills.Add(newSkill);
            Debug.Log($"You carved the essence of {newSkill.skillName} into your soul!");
        }
        else
        {
            // The Gamble: Slots are full
            Debug.LogError("SOUL OVERLOAD IMMINENT! Your essence slots are full!");

            // For the sake of this mechanics demo, we force a random overwrite or overload logic
            bool chooseToOverwrite = Random.value > 0.5f; // Simulating player choice

            if (chooseToOverwrite)
            {
                int abandonIndex = Random.Range(0, acquiredSkills.Count);
                ActiveSkill lostSkill = acquiredSkills[abandonIndex];
                
                acquiredSkills[abandonIndex] = newSkill;
                Debug.LogWarning($"You forcefully overwrote {lostSkill.skillName} to absorb {newSkill.skillName}!");
            }
            else
            {
                TriggerSoulOverload();
            }
        }
    }

    private void TriggerSoulOverload()
    {
        Debug.LogError("--- SOUL OVERLOAD ---");
        Debug.LogError("The corrupted essence rejects your body. Massive bodily and mental damage sustained!");
        
        playerStats.health -= 50;
        if (playerStats.health < 1) playerStats.health = 1; // Leaves you at deaths door

        playerStats.DrainSanity(30f);
    }
}
