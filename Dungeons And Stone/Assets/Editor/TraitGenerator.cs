using UnityEngine;
using UnityEditor;

public class TraitGenerator : Editor
{
    [MenuItem("Dungeon and Stone/Generate Gacha Traits")]
    public static void GenerateDefaultTraits()
    {
        // 1. HUMAN TRAITS (Balanced, adaptable)
        CreateTrait("Human_Commoner", "An unremarkable background. 50% pull chance.", 50f, 1f, 1f, 1f, 1f, 1f, 0, 0, 0, 0, 0);
        CreateTrait("Human_Farmhand", "Grew up doing hard labor. 15% pull chance.", 15f, 1.1f, 1.2f, 0.9f, 1.1f, 1f, 2, 2, 0, 20, 0);
        CreateTrait("Human_Sickly", "Born with a weak constitution.", 10f, 0.8f, 0.7f, 0.9f, 0.8f, 1f, -2, -2, 0, -10, 0);
        CreateLine("Human", 4, 10, 1.2f, 1.2f, 1f, 1.2f, 1f, 5, 5, 0, 50, 0, "Veteran Soldier", "Survived multiple campaigns.", 5f);
        CreateLine("Human", 5, 10, 1.3f, 1.3f, 1f, 1.3f, 1f, 10, 10, 0, 60, 0, "Vanguard Recruit", "Trained by the Royal Guard.", 3f);
        CreateLine("Human", 6, 10, 1.4f, 1.4f, 1.2f, 1.4f, 1.2f, 15, 15, 5, 80, 20, "Noble Scion", "Wealthy, well-fed, and privately tutored.", 2f);
        CreateLine("Human", 7, 10, 1.5f, 1.5f, 1.3f, 1.5f, 1.3f, 20, 20, 10, 100, 30, "Hero of the Realm", "Renowned saviour of a fallen kingdom.", 1f);
        CreateLine("Human", 8, 10, 1.7f, 1.7f, 1.5f, 1.7f, 1.5f, 25, 25, 15, 150, 50, "Chosen One", "Marked by destiny.", 0.5f);
        CreateLine("Human", 9, 10, 2f, 2f, 2f, 2f, 2f, 30, 30, 30, 200, 100, "Once in a Century Genius", "A true prodigy.", 0.09f);
        CreateLine("Human", 10, 10, 3f, 3f, 3f, 0.5f, 0.1f, 50, 50, 50, -50, -100, "Cursed by the Labyrinth", "Destined to die, but given horrific strength.", 0.01f);

        // 2. DWARF TRAITS (Stout, strong, resilient)
        CreateLine("Dwarf", 1, 10, 1.1f, 1.1f, 0.9f, 1.1f, 1f, 5, 5, -2, 20, 0, "Miner", "Spent life swinging pickaxes.", 30f);
        CreateLine("Dwarf", 2, 10, 1.2f, 1.2f, 0.8f, 1.2f, 1f, 8, 8, -4, 40, 0, "Blacksmith Apprentice", "Forearms of steel.", 20f);
        CreateLine("Dwarf", 3, 10, 1.3f, 1.4f, 0.8f, 1.4f, 1f, 12, 15, -5, 60, 0, "Tunnel Guard", "Accustomed to defending narrow spaces.", 15f);
        CreateLine("Dwarf", 4, 10, 1.4f, 1.5f, 0.8f, 1.5f, 1f, 15, 20, -5, 80, 0, "Iron-breaker", "Armor is a second skin.", 10f);
        CreateLine("Dwarf", 5, 10, 1.5f, 1.6f, 0.7f, 1.6f, 1f, 20, 25, -8, 100, 0, "Mountain King's Guard", "Elite heavy infantry.", 5f);
        CreateLine("Dwarf", 6, 10, 1.6f, 1.8f, 0.7f, 1.8f, 1f, 25, 30, -10, 120, 0, "Rune-Smith", "Infuses gear with latent magic.", 3f);
        CreateLine("Dwarf", 7, 10, 1.8f, 2.0f, 0.6f, 2.0f, 1.2f, 30, 40, -15, 150, 20, "Earth-Bringer", "Connected to the deep stone.", 1.5f);
        CreateLine("Dwarf", 8, 10, 2.0f, 2.2f, 0.5f, 2.5f, 1.5f, 40, 50, -20, 200, 40, "Avatar of the Forge", "A living anvil.", 0.5f);
        CreateLine("Dwarf", 9, 10, 2.5f, 2.8f, 0.4f, 3.0f, 2.0f, 50, 70, -25, 300, 50, "First-born of the Core", "Ancient bloodline.", 0.09f);
        CreateLine("Dwarf", 10, 10, 4.0f, 0.1f, 0.1f, 0.1f, 0.1f, 100, -50, -50, -100, -100, "Petrified Heart", "Immense strength, but slowly turning to stone.", 0.01f);

        // 3. ELF TRAITS (Nimble, high spirit, fragile)
        CreateLine("Elf", 1, 10, 0.9f, 0.8f, 1.2f, 0.8f, 1.2f, -2, -5, 5, -10, 20, "Woodsman", "Familiar with the forest edges.", 30f);
        CreateLine("Elf", 2, 10, 0.9f, 0.8f, 1.3f, 0.8f, 1.3f, -2, -5, 8, -10, 30, "Scout", "Always watching, always moving.", 20f);
        CreateLine("Elf", 3, 10, 0.8f, 0.7f, 1.5f, 0.7f, 1.5f, -5, -10, 15, -20, 50, "Wind-Whisperer", "Moves silently as a breeze.", 15f);
        CreateLine("Elf", 4, 10, 1.0f, 0.8f, 1.6f, 0.8f, 1.6f, 0, -10, 20, -20, 60, "Ranger of the Deep Woods", "Deadly accurate.", 10f);
        CreateLine("Elf", 5, 10, 1.1f, 0.9f, 1.8f, 0.9f, 1.8f, 5, -5, 25, -10, 80, "Moon-Priest", "Bathed in lunar magic.", 5f);
        CreateLine("Elf", 6, 10, 1.2f, 1.0f, 2.0f, 1.0f, 2.0f, 10, 0, 30, 0, 100, "Blade-Dancer", "Combat is a performance.", 3f);
        CreateLine("Elf", 7, 10, 1.3f, 1.1f, 2.2f, 1.1f, 2.2f, 15, 5, 40, 20, 120, "Star-caller", "Channels astral energy.", 1.5f);
        CreateLine("Elf", 8, 10, 1.5f, 1.2f, 2.5f, 1.2f, 2.5f, 20, 10, 50, 40, 150, "Highborn", "Ancient and pure blood.", 0.5f);
        CreateLine("Elf", 9, 10, 2.0f, 1.5f, 3.0f, 1.5f, 3.0f, 30, 20, 70, 80, 200, "Incarnation of the Gale", "Untouchable.", 0.09f);
        CreateLine("Elf", 10, 10, 0.1f, 0.1f, 5.0f, 0.1f, 5.0f, -50, -50, 100, -100, 300, "Fata Morgana", "More illusion than physical body.", 0.01f);

        // 4. DARK ELF TRAITS (Shadow walkers, high spirit, fragile)
        CreateLine("DarkElf", 1, 10, 0.8f, 0.8f, 1.1f, 0.8f, 1.3f, -5, -5, 5, -10, 25, "Cavern Dweller", "Used to the dark.", 30f);
        CreateLine("DarkElf", 2, 10, 0.9f, 0.8f, 1.2f, 0.8f, 1.4f, -2, -5, 8, -10, 40, "Shadowfoot", "Never heard, rarely seen.", 20f);
        CreateLine("DarkElf", 3, 10, 1.0f, 0.8f, 1.3f, 0.8f, 1.6f, 0, -5, 12, -10, 60, "Poisoner", "Knows the lethal herbs.", 15f);
        CreateLine("DarkElf", 4, 10, 1.1f, 0.8f, 1.4f, 0.8f, 1.8f, 5, -5, 15, -10, 80, "Assassin", "Killing is a business.", 10f);
        CreateLine("DarkElf", 5, 10, 1.2f, 0.9f, 1.5f, 0.9f, 2.0f, 10, -2, 20, -5, 100, "Spider-Cultist", "Blessed by eight legs.", 5f);
        CreateLine("DarkElf", 6, 10, 1.3f, 0.9f, 1.7f, 0.9f, 2.2f, 15, -2, 25, -5, 120, "Void-Touched", "Stares into the abyss.", 3f);
        CreateLine("DarkElf", 7, 10, 1.4f, 1.0f, 1.9f, 1.0f, 2.5f, 20, 0, 30, 0, 150, "Matriarch's Blade", "Handpicked for elite duty.", 1.5f);
        CreateLine("DarkElf", 8, 10, 1.6f, 1.1f, 2.2f, 1.1f, 2.8f, 25, 5, 40, 20, 200, "Nyx-born", "Forged in absolute darkness.", 0.5f);
        CreateLine("DarkElf", 9, 10, 2.0f, 1.3f, 2.6f, 1.3f, 3.5f, 35, 15, 60, 40, 300, "Avatar of Shadows", "A myth given form.", 0.09f);
        CreateLine("DarkElf", 10, 10, 0.1f, 0.1f, 1.0f, 0.1f, 10.0f, -50, -50, 0, -100, 500, "Consumptive Ghost", "Physical body fading, all spirit.", 0.01f);

        // 5. DRAGON-KIN TRAITS (Massive, slow, high HP)
        CreateLine("DragonKin", 1, 10, 1.2f, 1.2f, 0.8f, 1.2f, 0.8f, 8, 8, -5, 30, -10, "Hatchling", "Just starting to grow scales.", 30f);
        CreateLine("DragonKin", 2, 10, 1.4f, 1.3f, 0.7f, 1.4f, 0.8f, 15, 12, -8, 50, -10, "Drake-blood", "Blood runs hot.", 20f);
        CreateLine("DragonKin", 3, 10, 1.6f, 1.5f, 0.6f, 1.6f, 0.8f, 25, 20, -12, 80, -10, "Scale-hardened", "Can deflect arrows bare-chested.", 15f);
        CreateLine("DragonKin", 4, 10, 1.8f, 1.7f, 0.5f, 1.8f, 0.9f, 35, 30, -15, 120, -5, "Wyrm-caller", "Breath weapon practitioner.", 10f);
        CreateLine("DragonKin", 5, 10, 2.0f, 1.9f, 0.5f, 2.1f, 0.9f, 45, 40, -15, 160, -5, "Elder-Spawn", "Nearing full adult size.", 5f);
        CreateLine("DragonKin", 6, 10, 2.2f, 2.2f, 0.4f, 2.4f, 1.0f, 60, 55, -20, 200, 0, "Sky-Terror", "Wings are fully developed.", 3f);
        CreateLine("DragonKin", 7, 10, 2.5f, 2.5f, 0.4f, 2.8f, 1.2f, 80, 75, -20, 250, 20, "Volcanic Sovereign", "Blood is literal magma.", 1.5f);
        CreateLine("DragonKin", 8, 10, 3.0f, 3.0f, 0.3f, 3.5f, 1.5f, 110, 100, -25, 350, 50, "Ancient Progeny", "Revering the old gods.", 0.5f);
        CreateLine("DragonKin", 9, 10, 4.0f, 4.0f, 0.2f, 4.5f, 2.0f, 150, 150, -30, 500, 100, "Aspect of Bahamut", "A walking calamity.", 0.09f);
        CreateLine("DragonKin", 10, 10, 10.0f, 0.1f, 0.1f, 0.1f, 0.1f, 300, -150, -50, -200, -50, "Greed Cursed", "Unimaginable power, but dying of mysterious rot.", 0.01f);

        // 6. BARBARIAN TRAITS (Brute strength, zero spirit)
        CreateLine("Barbarian", 1, 10, 1.1f, 1.1f, 1f, 1.1f, 0.5f, 5, 5, 0, 20, -10, "Tribal Reject", "Kicked out for being too weak.", 30f);
        CreateLine("Barbarian", 2, 10, 1.2f, 1.2f, 1f, 1.2f, 0.4f, 8, 8, 0, 40, -15, "Wanderer", "Survived alone in the wild.", 20f);
        CreateLine("Barbarian", 3, 10, 1.4f, 1.3f, 1f, 1.3f, 0.3f, 15, 12, 0, 60, -20, "Berserker", "Fights with no regard for safety.", 15f);
        CreateLine("Barbarian", 4, 10, 1.6f, 1.5f, 0.9f, 1.5f, 0.1f, 25, 20, -2, 80, -30, "Blood-Drinker", "Sustains on raw meat.", 10f);
        CreateLine("Barbarian", 5, 10, 1.8f, 1.7f, 0.9f, 1.7f, 0.1f, 35, 30, -5, 110, -40, "War-Chief", "Commanded dozens in battle.", 5f);
        CreateLine("Barbarian", 6, 10, 2.0f, 2.0f, 0.8f, 2.0f, 0f, 50, 50, -8, 150, -50, "Giant-Slayer", "Takes down Behemoths daily.", 3f);
        CreateLine("Barbarian", 7, 10, 2.5f, 2.5f, 0.8f, 2.5f, 0f, 75, 75, -10, 200, -50, "Son of the Chief", "Destined to lead.", 1.5f);
        CreateLine("Barbarian", 8, 10, 3.0f, 3.0f, 0.7f, 3.0f, 0f, 100, 100, -15, 300, -50, "God of War", "An avatar of slaughter.", 0.5f);
        CreateLine("Barbarian", 9, 10, 4.0f, 4.0f, 0.6f, 4.0f, 0f, 150, 150, -20, 500, -50, "World-Breaker", "Can shatter mountains.", 0.09f);
        CreateLine("Barbarian", 10, 10, 10.0f, 0.1f, 5.0f, 0.1f, 0f, 300, -150, 100, -200, -50, "Rabid Beast", "Untouchably fast and strong, but physically dying.", 0.01f);

        // 7. MAGE TRAITS (Frail, immense spirit)
        CreateLine("Mage", 1, 10, 0.8f, 0.8f, 0.9f, 0.8f, 1.2f, -5, -5, -2, -10, 20, "Apprentice", "Just learned the basics.", 30f);
        CreateLine("Mage", 2, 10, 0.7f, 0.7f, 0.9f, 0.7f, 1.4f, -8, -8, -2, -15, 40, "Scholar", "Read lots of books, threw zero punches.", 20f);
        CreateLine("Mage", 3, 10, 0.6f, 0.6f, 0.9f, 0.6f, 1.7f, -12, -12, -2, -20, 70, "Evoker", "Loves explosions.", 15f);
        CreateLine("Mage", 4, 10, 0.5f, 0.5f, 0.9f, 0.5f, 2.0f, -15, -15, -2, -25, 100, "Arcane Master", "Understands the weave.", 10f);
        CreateLine("Mage", 5, 10, 0.4f, 0.4f, 0.8f, 0.4f, 2.5f, -20, -20, -4, -30, 150, "Arch-Mage", "Lead a wizard council.", 5f);
        CreateLine("Mage", 6, 10, 0.3f, 0.3f, 0.8f, 0.3f, 3.0f, -25, -25, -4, -35, 200, "Void-Researcher", "Looked too deep.", 3f);
        CreateLine("Mage", 7, 10, 0.2f, 0.2f, 0.8f, 0.2f, 3.5f, -30, -30, -4, -40, 250, "Oracle", "Sees the flow of all mana.", 1.5f);
        CreateLine("Mage", 8, 10, 0.1f, 0.1f, 0.8f, 0.1f, 4.0f, -40, -40, -5, -50, 350, "Living Battery", "Basically pure energy.", 0.5f);
        CreateLine("Mage", 9, 10, 0.1f, 0.1f, 0.8f, 0.1f, 5.0f, -50, -50, -5, -60, 500, "God of Magic", "The weave bows to them.", 0.09f);
        CreateLine("Mage", 10, 10, 0.1f, 0.1f, 0.1f, 0.1f, 20.0f, -100, -100, -50, -100, 2000, "Mana-Rot", "Consumed entirely by spirit fire.", 0.01f);

        // 8. BEASTMAN TRAITS (Agile, wild, high hunger)
        CreateLine("Beastman", 1, 10, 1.1f, 1.0f, 1.1f, 1.0f, 1.0f, 2, 0, 2, 0, 0, "Stray", "Grew up on the streets.", 30f);
        CreateLine("Beastman", 2, 10, 1.2f, 1.0f, 1.2f, 1.0f, 1.0f, 5, 0, 5, 0, 0, "Pack-Hunter", "Used to hunting in groups.", 20f);
        CreateLine("Beastman", 3, 10, 1.3f, 1.0f, 1.4f, 1.0f, 0.9f, 8, 0, 12, 0, -5, "Apex Predator", "Top of the food chain.", 15f);
        CreateLine("Beastman", 4, 10, 1.4f, 1.1f, 1.6f, 1.1f, 0.9f, 12, 5, 20, 10, -5, "Moon-Crazed", "Frenzy takes over easily.", 10f);
        CreateLine("Beastman", 5, 10, 1.5f, 1.2f, 1.8f, 1.2f, 0.8f, 15, 10, 30, 20, -10, "Alpha", "Leads the entire pack.", 5f);
        CreateLine("Beastman", 6, 10, 1.7f, 1.3f, 2.0f, 1.3f, 0.8f, 20, 15, 40, 30, -10, "Spirit-Beast", "Blessed by animal totems.", 3f);
        CreateLine("Beastman", 7, 10, 1.9f, 1.4f, 2.3f, 1.4f, 0.7f, 25, 20, 55, 40, -15, "Mythic Chimera", "A mix of legendary bloods.", 1.5f);
        CreateLine("Beastman", 8, 10, 2.2f, 1.5f, 2.6f, 1.5f, 0.7f, 35, 30, 70, 50, -15, "Lord of the Wild", "Nature itself obeys.", 0.5f);
        CreateLine("Beastman", 9, 10, 2.6f, 1.8f, 3.2f, 1.8f, 0.6f, 50, 40, 100, 70, -20, "Primal God", "The first beast.", 0.09f);
        CreateLine("Beastman", 10, 10, 5f, 5f, 5f, 0.1f, 0.1f, 150, 150, 150, -100, -50, "Feral Abomination", "Incredible power, completely mindless.", 0.01f);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Generated 80 Gacha Traits in Assets/Resources/Traits!");
    }

    private static void CreateLine(string prefix, int rank, int totalRanks, 
        float strM, float vitM, float agiM, float hpM, float spM,
        int strF, int vitF, int agiF, int hpF, int spF, 
        string subName, string desc, float chance)
    {
        CreateTrait($"{prefix} T{rank} - {subName}", desc, chance, strM, vitM, agiM, hpM, spM, strF, vitF, agiF, hpF, spF);
    }

    private static void CreateTrait(string name, string desc, float weight, 
        float strMult, float vitMult, float agiMult, float hpMult, float spMult,
        int strFlat, int vitFlat, int agiFlat, int hpFlat, int spFlat)
    {
        CharacterTrait trait = ScriptableObject.CreateInstance<CharacterTrait>();
        
        trait.traitName = name;
        trait.description = desc;
        trait.dropWeight = weight;
        
        trait.strengthMultiplier = strMult;
        trait.vitalityMultiplier = vitMult;
        trait.agilityMultiplier = agiMult;
        trait.maxHpMultiplier = hpMult;
        trait.maxSpiritMultiplier = spMult;
        
        trait.flatStrengthBonus = strFlat;
        trait.flatVitalityBonus = vitFlat;
        trait.flatAgilityBonus = agiFlat;
        trait.flatHpBonus = hpFlat;
        trait.flatSpiritBonus = spFlat;

        // Ensure directory exists
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Traits"))
            AssetDatabase.CreateFolder("Assets/Resources", "Traits");

        string path = $"Assets/Resources/Traits/{name.Replace(" ", "_")}.asset";
        AssetDatabase.CreateAsset(trait, path);
    }
}
