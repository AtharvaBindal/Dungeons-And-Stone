using UnityEngine;
using UnityEditor;

public class ClassGenerator : Editor
{
    [MenuItem("Dungeon and Stone/Generate Base Classes")]
    public static void GenerateDefaultClasses()
    {
        CreateClass("Human", "The most balanced and adaptable race. Average in all regards but possesses no fatal weaknesses.", 5, 5, 5, 100, 50, 10, 10, true, 2, false, 15f);
        CreateClass("Dwarf", "A stout, subterranean warrior. Exceptional strength and resilience, with a slightly smaller bag for focused equipment.", 10, 8, 3, 150, 30, 8, 8, true, 1, false, 12f);
        CreateClass("Elf", "A nimble woodland scout that relies on speed to avoid damage entirely.", 3, 3, 10, 70, 70, 12, 10, true, 3, false, 12f); 
        CreateClass("Dark Elf", "A ruthless offshoot that communes with shadow. High spirit, but fragile in direct combat.", 4, 3, 8, 80, 120, 10, 10, true, 4, false, 8f);
        CreateClass("Dragon-kin", "A massive entity of draconic descent. Huge HP and carry capacity, but severely lacking in agility.", 12, 12, 2, 250, 40, 6, 6, true, 5, true, 0.5f); // Random ONLY, extremely rare!
        CreateClass("Barbarian", "A human variant lacking magical affinity but possessing extreme brute strength.", 10, 8, 3, 150, 10, 8, 8, false, 0, false, 10f); 
        CreateClass("Mage", "A fragile scholar who communes with the Labyrinth's raw spirit energy.", 2, 3, 5, 60, 180, 10, 10, true, 5, false, 10f); 
        CreateClass("Beastman", "A wild combatant who relies on natural agility and instincts. High hunger drain.", 6, 6, 12, 120, 40, 9, 9, true, 1, false, 10f);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Generated base Character Classes in Assets/Resources/Classes!");
    }

    private static void CreateClass(string name, string desc, int str, int vit, int agi, int hp, int spirit, int gridW, int gridH, bool hasSoul, int essence, bool isRandomOnly, float weight)
    {
        CharacterClass newClass = ScriptableObject.CreateInstance<CharacterClass>();
        
        newClass.className = name;
        newClass.description = desc;
        newClass.isRandomOnly = isRandomOnly;
        newClass.dropWeight = weight;
        
        newClass.baseStrength = str;
        newClass.baseVitality = vit;
        newClass.baseAgility = agi;
        newClass.baseMaxHP = hp;
        newClass.baseMaxSpirit = spirit;

        newClass.baseGridWidth = gridW;
        newClass.baseGridHeight = gridH;

        newClass.hasSoulCircuit = hasSoul;
        newClass.baseEssenceCapacity = essence;

        // Ensure directory exists
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Classes"))
            AssetDatabase.CreateFolder("Assets/Resources", "Classes");

        string path = $"Assets/Resources/Classes/{name.Replace(" ", "_")}.asset";
        AssetDatabase.CreateAsset(newClass, path);
    }
}
