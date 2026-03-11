using UnityEngine;
using UnityEditor;

public class ConsumableGenerator : Editor
{
    [MenuItem("Dungeon and Stone/Generate All Consumables")]
    public static void GenerateConsumables()
    {
        // Low Tier Food
        CreateFood("Dried Labyrinth Jerky", "Tough preserved meat. It keeps you alive but tastes like boots.", 0.2f, 1, 1, 15f, 5, 0f);
        CreateFood("Stale Bread", "Hard enough to use as a bludgeoning weapon, but it fills the stomach.", 0.5f, 1, 2, 25f, 2, 0f);
        
        // Mid Tier Food
        CreateFood("Roasted Boar Ribs", "A heavy, greasy chunk of meat. Restores a lot of hunger but weighs you down.", 2.5f, 2, 2, 50f, 25, 0f);
        CreateFood("Glow-Shroom Stew", "A strange soup made from underground fungi. Very filling, but causes slight hallucinations (Sanity Drain).", 1.0f, 1, 2, 60f, 15, 10f);

        // High Tier Food
        CreateFood("Behemoth Steak", "A massive, bloody cut of a Floor Boss. Takes up a huge amount of bag space but keeps you fed for days.", 8.0f, 3, 3, 100f, 150, 0f);
        CreateFood("Ambrosia Drop", "A tiny vial of golden liquid found in ancient chests. Restores max hunger with zero weight.", 0.1f, 1, 1, 100f, 500, -20f); // Restores sanity!

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Generated Consumable/Food items in Assets/Resources/Consumables!");
    }

    private static void CreateFood(string name, string desc, float weight, int gW, int gH, float hungerRestore, int goldValue, float sanityDrain)
    {
        ItemData food = ScriptableObject.CreateInstance<ItemData>();
        
        food.itemName = name;
        food.description = desc;
        food.weight = weight;
        
        food.gridWidth = gW;
        food.gridHeight = gH;
        
        food.isConsumable = true;
        food.hungerRestore = hungerRestore;
        food.sanityDrain = sanityDrain;
        
        food.baseValue = goldValue; // Shop price base

        // Ensure directory exists
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Consumables"))
            AssetDatabase.CreateFolder("Assets/Resources", "Consumables");

        string path = $"Assets/Resources/Consumables/{name.Replace(" ", "_")}.asset";
        AssetDatabase.CreateAsset(food, path);
    }
}
