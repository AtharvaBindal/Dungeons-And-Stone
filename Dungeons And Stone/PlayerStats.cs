using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public CharacterClass CurrentClass { get; private set; }
    public CharacterTrait CurrentTrait { get; private set; }

    [Header("Attributes")]
    public int strength = 5;
    public int vitality = 5;
    public int agility = 5;

    [Header("Survival Bars")]
    public float hunger = 100f;
    public float maxHunger = 100f;
    public float stamina = 100f;
    public float maxStamina = 100f;

    [Header("Health & Spirit")]
    public int health = 100;
    public int maxHp = 100;
    public int spirit = 50;
    public int maxSpirit = 50;
    
    [Header("Progression Status")]
    public int playerExp = 0;
    public int fame = 0; // Increases scouting chances and shop unlocks

    [Header("Defense")]
    public float totalArmorClass = 0f;

    [Header("Mental Status")]
    public float sanity = 100f;
    public float maxSanity = 100f;

    [Header("Labyrinth Weight")]
    public float currentCarryingWeight = 0f;
    public float maxCarryCapacity => strength * 5f;

    [Header("Decay Modifiers & Settings")]
    [SerializeField] private float baseHungerDecayRate = 0.5f;
    public float currentHungerDecayMultiplier = 1f;

    [SerializeField] private float staminaRechargeRate = 5f;
    public float currentStaminaDrainMultiplier = 1f;

    [SerializeField] private float starvationDamageInterval = 2f;
    [SerializeField] private int starvationDamage = 1;

    private float starvationTimer = 0f;

    /// <summary>
    /// Initializes the player using the Class and Trait provided by the CharacterGenerator.
    /// </summary>
    public void Initialize(CharacterClass characterClass, CharacterTrait trait)
    {
        CurrentClass = characterClass;
        CurrentTrait = trait;

        // Apply Class Base + Trait Multipliers & Flats
        strength = Mathf.RoundToInt((characterClass.baseStrength * trait.strengthMultiplier) + trait.flatStrengthBonus);
        vitality = Mathf.RoundToInt((characterClass.baseVitality * trait.vitalityMultiplier) + trait.flatVitalityBonus);
        agility = Mathf.RoundToInt((characterClass.baseAgility * trait.agilityMultiplier) + trait.flatAgilityBonus);

        maxHp = Mathf.RoundToInt((characterClass.baseMaxHP * trait.maxHpMultiplier) + trait.flatHpBonus);
        health = maxHp;

        maxSpirit = Mathf.RoundToInt((characterClass.baseMaxSpirit * trait.maxSpiritMultiplier) + trait.flatSpiritBonus);
        spirit = maxSpirit;

        // Reset survivability
        hunger = maxHunger;
        stamina = maxStamina;
        sanity = maxSanity;
        currentHungerDecayMultiplier = 1f;
        currentStaminaDrainMultiplier = 1f;

        Debug.Log($"Player Initialized! Class: {characterClass.className}, Trait: {trait.traitName}");
        Debug.Log($"Final Stats -> Str: {strength}, Vit: {vitality}, Agi: {agility}, HP: {maxHp}");
    }

    private void Update()
    {
        HandleHunger();
        HandleStaminaRecharge();
    }

    private void HandleHunger()
    {
        // Check Weight Penalty
        float weightPenaltyMultiplier = currentCarryingWeight > maxCarryCapacity ? 1.5f : 1f;
        
        float finalDecayRate = baseHungerDecayRate * currentHungerDecayMultiplier * weightPenaltyMultiplier;

        if (hunger > 0)
        {
            hunger -= finalDecayRate * Time.deltaTime;

            if (hunger <= 0)
            {
                hunger = 0;
                Debug.LogWarning("Starving! Player has run out of hunger.");
            }
        }
        else
        {
            starvationTimer += Time.deltaTime;

            if (starvationTimer >= starvationDamageInterval)
            {
                starvationTimer -= starvationDamageInterval;
                health -= starvationDamage;
                sanity -= 2f; // Starving hurts the mind too
                Debug.LogWarning($"Starving! Lost {starvationDamage} Health. Current Health: {health} | Sanity: {sanity}");

                if (health <= 0)
                {
                    health = 0;
                    Debug.Log("Player has died from starvation!");
                }
            }
        }
    }

    public void DrainSanity(float amount)
    {
        sanity -= amount;
        if (sanity <= 0)
        {
            sanity = 0;
            Debug.LogError("SANITY DEPLETED! You begin hallucinating...");
            // Trigger visual glitches, inverted controls, or phantom spawns here
        }
    }

    private void HandleStaminaRecharge()
    {
        // Simple recharge if we aren't at max
        if (stamina < maxStamina)
        {
            stamina += staminaRechargeRate * Time.deltaTime;
            if (stamina > maxStamina) stamina = maxStamina;
        }
    }

    /// <summary>
    /// Reduces raw incoming physical damage by the total Armor Class.
    /// Minimum damage taken is always 1.
    /// </summary>
    public void TakePhysicalDamage(float rawDamage)
    {
        float mitigatedDamage = Mathf.Max(1f, rawDamage - totalArmorClass);
        health -= (int)mitigatedDamage;
        if (health <= 0)
        {
            health = 0;
            Debug.Log("Player has been slain!");
        }
    }

    /// <summary>
    /// Grants EXP to the player.
    /// </summary>
    public void GainExp(int amount)
    {
        playerExp += amount;
        Debug.Log($"Gained {amount} EXP! Total EXP: {playerExp}");
        // Note: Level up logic would go here if player levels exist separate from Traits/Weapons
    }

    /// <summary>
    /// Grants Fame to the player, usually from defeating Bosses.
    /// </summary>
    public void GainFame(int amount)
    {
        fame += amount;
        Debug.LogWarning($"Your legend grows! Gained {amount} Fame. Current Fame: {fame}");
    }
        }
    }

    /// <summary>
    /// Used by SoulCircuit. Triggered from an Essence Mutation pull.
    /// </summary>
    public void ApplyMutation(Mutation mutation)
    {
        strength += mutation.flatStrengthChange;
        vitality += mutation.flatVitalityChange;
        agility += mutation.flatAgilityChange;
        
        maxHp += mutation.flatMaxHpChange;
        health += mutation.flatMaxHpChange; // Heal the new hp

        currentHungerDecayMultiplier *= mutation.hungerDrainMultiplier;
        currentStaminaDrainMultiplier *= mutation.staminaDrainMultiplier;
    }

    // --- Controller Link Methods ---

    public bool HasStamina(float baseAmount)
    {
        float weightPenalty = currentCarryingWeight > maxCarryCapacity ? 2f : 1f;
        float actualCost = baseAmount * currentStaminaDrainMultiplier * weightPenalty;
        
        // Blood Debt: If we don't have stamina but do have health, we can still perform the action
        if (stamina >= actualCost) return true;
        
        if (health > 1) // Need at least 1 HP remaining to pay the debt safely
        {
            return true;
        }

        return false;
    }

    public void DrainStamina(float baseAmount)
    {
        float weightPenalty = currentCarryingWeight > maxCarryCapacity ? 2f : 1f;
        float actualCost = baseAmount * currentStaminaDrainMultiplier * weightPenalty;
        
        if (stamina >= actualCost)
        {
            stamina -= actualCost;
        }
        else
        {
            // Blood Debt mechanic
            float remainingCost = actualCost - stamina;
            stamina = 0f;
            
            // Convert remaining stamina cost to health damage (rounded up)
            int healthCost = Mathf.CeilToInt(remainingCost * 0.5f); // 1 health = 2 stamina
            health -= healthCost;
            
            // Permanent Sanity Penalty
            float sanityPenalty = 2f; 
            maxSanity -= sanityPenalty;
            if (sanity > maxSanity) sanity = maxSanity;
            
            Debug.LogError($"--- BLOOD DEBT --- \nYou push past your physical limits! Lost {healthCost} Health and permanently lost {sanityPenalty} Max Sanity!");

            if (health <= 0)
            {
                health = 0;
                Debug.LogError("You have pushed your body to its breaking point and collapsed.");
            }
        }
    }

    public void AddCarryWeight(float itemWeight)
    {
        currentCarryingWeight += itemWeight;
        if (currentCarryingWeight > maxCarryCapacity)
        {
            Debug.LogWarning($"OVERBURDENED! ({currentCarryingWeight} / {maxCarryCapacity}). Stamina and Hunger fall much faster!");
        }
    }
}
