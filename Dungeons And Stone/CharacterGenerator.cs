using UnityEngine;

public class CharacterGenerator : MonoBehaviour
{
    [Header("Available Data")]
    public CharacterClass[] availableClasses;
    public CharacterTrait[] availableTraits;
    public CharacterTrait defaultStandardTrait; // The fallback if manually selecting

    [Header("Output")]
    public PlayerStats targetPlayerStats;

    /// <summary>
    /// Manually creates a character with the chosen class, but assigns a default standard trait.
    /// No high-tier pull chances.
    /// </summary>
    public void GenerateCharacter(CharacterClass selectedClass)
    {
        if (targetPlayerStats == null) return;
        
        Debug.Log($"Generating Manual Character: {selectedClass.className}");
        targetPlayerStats.Initialize(selectedClass, defaultStandardTrait);
        
        GridInventory grid = targetPlayerStats.GetComponent<GridInventory>();
        if (grid != null) grid.InitializeGrid();
    }

    /// <summary>
    /// Randomly rolls a class AND a random trait from the weighted pool.
    /// Has the chance to pull extremely high or low tier traits.
    /// </summary>
    public void GenerateRandomCharacter()
    {
        if (targetPlayerStats == null || availableClasses.Length == 0 || availableTraits.Length == 0) return;

        // 1. Pick Random Class based on Gacha Weights
        CharacterClass randomClass = RollRandomClass();

        // 2. Pick Random Trait based on Gacha Weights
        CharacterTrait randomTrait = RollRandomTrait();

        Debug.Log($"Generating Random Character! Class: {randomClass.className} | Trait Pulled: {randomTrait.traitName}");
        targetPlayerStats.Initialize(randomClass, randomTrait);

        GridInventory grid = targetPlayerStats.GetComponent<GridInventory>();
        if (grid != null) grid.InitializeGrid();
    }

    private CharacterClass RollRandomClass()
    {
        float totalWeight = 0f;
        foreach (var cls in availableClasses)
        {
            totalWeight += cls.dropWeight;
        }

        float randomVal = Random.Range(0f, totalWeight);
        float currentSum = 0f;

        foreach (var cls in availableClasses)
        {
            currentSum += cls.dropWeight;
            if (randomVal <= currentSum)
            {
                return cls;
            }
        }

        return availableClasses[0]; // safety fallback
    }

    private CharacterTrait RollRandomTrait()
    {
        float totalWeight = 0f;
        foreach (var trait in availableTraits)
        {
            totalWeight += trait.dropWeight;
        }

        float randomVal = Random.Range(0f, totalWeight);
        float currentSum = 0f;

        foreach (var trait in availableTraits)
        {
            currentSum += trait.dropWeight;
            if (randomVal <= currentSum)
            {
                return trait;
            }
        }

        return availableTraits[0]; // safety fallback
    }
}
