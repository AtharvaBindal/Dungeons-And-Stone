using UnityEngine;
using UnityEditor;

public class WeaponGenerator
{
    [MenuItem("Dungeon and Stone/Generate Weapons")]
    public static void GenerateWeapons()
    {
        CreateWeapon("Stone-Biter Cleaver", "A jagged shard of Labyrinth stone lashed to a heavy bone handle. Crude but effective for basic butchery.", 8.5f, 2, 3, 40f, 40f, false, 0, 1);
        CreateWeapon("The Thirsty Club", "Wrapped in monster leather that seems to pulse when held. It feels lighter once it has tasted blood.", 12.0f, 2, 4, 100f, 100f, true, 3, 1);
        CreateWeapon("Orc-Bone Mallet", "Heavy and reliable. It’s essentially a giant femur, though the marrow has long since dried out.", 15.0f, 3, 4, 60f, 60f, false, 0, 1);
        CreateWeapon("Rusted Halberd", "A long-reach weapon recovered from a fallen city guard. The tip is chipped, making it prone to snagging.", 10.0f, 1, 5, 50f, 35f, false, 0, 1);
        CreateWeapon("Ancient Sunderer", "Once a simple tool for mining, now it yearns for the \"essence\" found within living things.", 9.0f, 2, 3, 120f, 120f, true, 2, 1);
        CreateWeapon("Bastion Plank", "A shield that doubles as a blunt instrument. It takes up a lot of space but protects the vitals.", 20.0f, 4, 4, 200f, 200f, false, 0, 1);
        CreateWeapon("The Stubborn Hilt", "The blade is gone, but the metal remains. It’s heavy, short, and hits like a falling anvil.", 11.0f, 2, 2, 150f, 150f, false, 0, 1);
        CreateWeapon("Maw-Axe", "An axe head carved from a giant beetle’s mandible. It seems to \"chew\" through armor.", 13.0f, 3, 3, 80f, 80f, true, 4, 1);
        CreateWeapon("Peasant’s Pride", "A simple wooden board with rusted nails driven through it. Cheap to make, painful to use.", 5.0f, 1, 4, 30f, 30f, false, 0, 1);
        CreateWeapon("Lead-Hook", "A heavy metal hook attached to a short chain. It’s cumbersome and adds significant weight to your pack.", 18.0f, 3, 2, 90f, 90f, false, 0, 1);

        // Low-Mid Rank Weapons (Tier 2)
        CreateWeapon("Iron-Grip Handaxe", "A reliable steel axe with a handle wrapped in reinforced monster hide. Great for quick, repetitive strikes.", 6.0f, 2, 2, 110f, 110f, false, 0, 2);
        CreateWeapon("The Gnawer", "A single-edged blade that hums when near fresh blood. It seems to \"bite\" deeper into soft tissue.", 4.5f, 1, 3, 90f, 90f, true, 2, 2);
        CreateWeapon("Reinforced Sledge", "A massive chunk of granite reinforced with iron bands. It’s heavy but nearly impossible to shatter.", 22.0f, 3, 3, 300f, 300f, false, 0, 2);
        CreateWeapon("Chitin Falchion", "Crafted from the leg of a Floor 2 Giant Beetle. The natural barbs make it difficult for enemies to parry.", 7.5f, 2, 4, 75f, 75f, false, 0, 2);
        CreateWeapon("Ascribed Broadsword", "A heavy blade etched with ancient tribal runes. It draws strength from the user’s own vitality during combat.", 11.5f, 2, 4, 140f, 140f, true, 3, 2);
        CreateWeapon("Trench Morningstar", "A spiked ball of solid iron on a short, reinforced handle. Designed for the cramped corridors of the lower levels.", 14.0f, 2, 3, 180f, 180f, false, 0, 2);
        CreateWeapon("The Pulsing Glaive", "A polearm that vibrates in your hands. It feels more like a living limb than a weapon.", 13.0f, 1, 5, 100f, 100f, true, 4, 2);
        CreateWeapon("Bone Greataxe", "Two massive ribs from a Behemoth larva fused to a metal core. It tears through leather armor with ease.", 19.0f, 3, 4, 120f, 120f, false, 0, 2);
        CreateWeapon("Lead-Cudgel", "A wooden club with a lead core. It looks deceptively light but carries a massive weight penalty.", 16.5f, 1, 4, 200f, 200f, false, 0, 2);
        CreateWeapon("Leeching Spear", "A spear with a translucent tip. As it strikes, you can see \"essence\" flowing up the shaft toward your hands.", 9.0f, 1, 5, 85f, 85f, true, 2, 2);

        // Mid-Rank Weapons (Tier 3)
        CreateWeapon("Stone-Eater Great-Axe", "Forged from blackened iron, this axe is designed to cleave through the armor of Floor 3 Stone Golems.", 22.0f, 3, 5, 250f, 250f, false, 0, 3);
        CreateWeapon("Blood-Thirster Flail", "A spiked ball attached to a chain made of vertebrae. It pulses with every kill, demanding more \"essence.\"", 14.0f, 2, 4, 180f, 180f, true, 5, 3);
        CreateWeapon("Siege-Breaker Maul", "A massive block of lead-infused steel. It is so heavy it naturally ignores 20% of an enemy's defense.", 35.0f, 4, 4, 400f, 400f, false, 0, 3);
        CreateWeapon("Spine-Ripper", "A curved blade fashioned from a Corrupted Behemoth's rib. It hooks into flesh, making escapes impossible.", 18.0f, 2, 6, 150f, 150f, false, 0, 3);
        CreateWeapon("Heart-Seeker Javelin", "A rare living projectile. If it tastes blood, it magically teleports back to the user's hand, consuming 2 Hunger.", 4.0f, 1, 4, 80f, 80f, true, 2, 3);
        CreateWeapon("Obsidian Smasher", "Crafted from volcanic glass found in the lower floors. It is extremely sharp but brittle if it hits metal.", 12.0f, 2, 5, 90f, 90f, false, 0, 3);
        CreateWeapon("Vampiric Cleaver", "An ugly, wide blade that grows sharper and heavier as the player's Hunger decreases.", 16.5f, 3, 3, 220f, 220f, true, 4, 3);
        CreateWeapon("Ogre Axe", "A weapon designed for creatures twice the size of a man. Using this guarantees the \"Overburdened\" penalty for most.", 45.0f, 5, 5, 500f, 500f, false, 0, 3);
        CreateWeapon("Ancestral Spike-Shield", "A shield made from the skull of an ancient Barbarian hero. It is a living relic that whispers combat advice.", 25.0f, 4, 4, 600f, 600f, true, 6, 3);
        CreateWeapon("Thunder-Step Hammer", "Every heavy strike consumes 10 Stamina to create a small shockwave, knocking back smaller enemies.", 28.0f, 3, 5, 300f, 300f, false, 0, 3);

        // High-Mid Rank Weapons (Tier 4)
        CreateWeapon("Behemoth’s Spine-Cleaver", "Carved from the spinal column of a Floor 5 Behemoth. The vertebrae still flex when swung, increasing momentum.", 32.0f, 3, 6, 450f, 450f, false, 0, 4);
        CreateWeapon("Desolation", "A blackened blade that grows heavier the more \"Hunger\" the user has. It demands a high price for its power.", 28.0f, 2, 6, 380f, 380f, true, 7, 4);
        CreateWeapon("Abyssal Anchor", "An ancient seafloor anchor repurposed for land slaughter. It drags the user’s stamina down but crushes everything in its path.", 55.0f, 4, 5, 700f, 700f, false, 0, 4);
        CreateWeapon("Labyrinth Heart Hammer", "The head is made of compressed Soul Stones. It glows brighter as the player's \"Soul Circuit\" fills up.", 40.0f, 4, 4, 550f, 550f, true, 8, 4);
        CreateWeapon("Wyrm-Tooth Blade", "A massive serrated dagger the size of a human torso. It deals \"Corrosive\" damage to armor, ignoring 30% of defense.", 12.0f, 2, 3, 200f, 200f, false, 0, 4);
        CreateWeapon("Giant’s Rib", "A long, curved metal beam used by floor-boss guardians. It is incredibly cumbersome to carry in the grid inventory.", 50.0f, 2, 8, 900f, 900f, false, 0, 4);
        CreateWeapon("Soul-Reaper", "A forbidden tool that collects blood to fuel the weapon's growth. It actively drains the player’s \"Spirit\" to stay sharp.", 22.0f, 4, 6, 300f, 300f, true, 10, 4);
        CreateWeapon("Fossilized Club", "A tree trunk from the \"Forest Floor\" that has turned to solid stone. It is naturally resistant to durability loss.", 45.0f, 5, 5, 1200f, 1200f, false, 0, 4);
        CreateWeapon("Rafdonian Blood-Axe", "An axe once wielded by a high-ranking barbarian who went insane. It increases \"Strength\" but doubles \"Hunger\" drain.", 30.0f, 3, 4, 400f, 400f, true, 12, 4);
        CreateWeapon("Star-Fall", "Forged from a meteorite that crashed into the Labyrinth. Its \"Weight\" fluctuates, occasionally making it feel weightless.", 38.0f, 3, 3, 600f, 600f, false, 0, 4);

        // High Rank Weapons (Tier 5)
        CreateWeapon("World-Eater’s Jaw", "A massive greataxe forged from the mandible of a Great Earth Wyrm. It hums with the vibration of the Labyrinth’s deepest floors.", 65.0f, 4, 6, 1500f, 1500f, false, 0, 5);
        CreateWeapon("Blood-God’s Scourge", "A flail where every link in the chain is a soul-bound iron ring. It doesn't just drink blood; it consumes the concept of the enemy's life.", 24.0f, 3, 5, 500f, 500f, true, 15, 5);
        CreateWeapon("Star-Core Sledge", "The head is a fragment of a collapsed star. Its gravity is so intense that it pulls nearby projectiles toward the weapon instead of the player.", 85.0f, 5, 5, 2000f, 2000f, false, 0, 5);
        CreateWeapon("Void-Touched Cleaver", "A blade that appears to be a hole in reality. It ignores 100% of physical armor, as it cuts through space rather than matter.", 12.0f, 2, 5, 300f, 300f, true, 12, 5);
        CreateWeapon("Colossus Greatsword", "Carved from the femur of an ancient Labyrinth Colossus. It is so long it can hit enemies across an entire room.", 58.0f, 2, 9, 1800f, 1800f, false, 0, 5);
        CreateWeapon("The Eternal Hunger", "A serrated blade that looks like it is made of teeth. If the player goes too long without a kill, it begins consuming the player's Hunger at 5x speed.", 30.0f, 3, 4, 800f, 800f, true, 20, 5);
        CreateWeapon("Sun-Eater", "Forged in the core of a Floor 20 volcanic boss. Every hit triggers a fire explosion, but consumes 5 Stamina.", 48.0f, 4, 5, 1200f, 1200f, false, 0, 5);
        CreateWeapon("Titan Anchor", "A massive anchor made of Labyrinth-grade Titan Steel. It is effectively unbreakable but requires 40 Strength just to lift.", 95.0f, 5, 6, 9999f, 9999f, false, 0, 5);
        CreateWeapon("Behemoth Heart", "A beating, organ-like weapon that grants the user lifesteal. It is a biological horror that fuses with the user's arm.", 20.0f, 3, 3, 600f, 600f, true, 18, 5);
        CreateWeapon("Apocalypse Pike", "A weapon said to be capable of ending the world. It deals massive damage but has a 1% chance on every hit to immediately shatter and deal its damage to the user.", 40.0f, 1, 10, 100f, 100f, false, 0, 5);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Generated 50 Weapons in Assets/Resources/Weapons!");
    }

    private static void CreateWeapon(string name, string desc, float weight, int gW, int gH, float maxDurability, float currDurability, bool isLiving, int strBonus, int tierMultiplier = 1)
    {
        ItemData item = ScriptableObject.CreateInstance<ItemData>();
        item.itemName = name;
        item.description = desc;
        item.weight = weight;
        item.gridWidth = gW;
        item.gridHeight = gH;
        item.maxDurability = maxDurability;
        item.startingDurability = currDurability;
        item.isLivingWeapon = isLiving;
        item.strBonusPerLevel = strBonus;

        // Auto-Generate Combat Stats Based on Weight and Tier
        // Heavy weapons cost more stamina. High tier weapons deal more damage.
        item.staminaCost = Mathf.Max(10f, weight * 1.5f); 
        item.baseDamage = Mathf.Max(5f, weight * 0.8f * tierMultiplier);

        // Ensure the folder exists
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
        {
            AssetDatabase.CreateFolder("Assets", "Resources");
        }
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Weapons"))
        {
            AssetDatabase.CreateFolder("Assets/Resources", "Weapons");
        }

        string safeName = name.Replace(" ", "").Replace("\"", "").Replace("'", "");
        string path = $"Assets/Resources/Weapons/{safeName}.asset";

        AssetDatabase.CreateAsset(item, path);
    }
}
