using UnityEngine;
using UnityEditor;

public class ArmorGenerator
{
    [MenuItem("Dungeon and Stone/Generate Armor")]
    public static void GenerateArmor()
    {
        // Low-Rank Head Armor
        CreateArmor("Scavenged Leather Cap", "A simple cap made of stitched leather scraps. It offers minimal protection but is nearly weightless.", EquipmentSlot.Head, 0.8f, 2, 2, 30f, 30f, 1f, 0f);
        
        // Note: The "Tribal Bone Circlet" increases Max Spirit by 5. We don't have a Spirit stat yet, so it just grants 1 AC.
        CreateArmor("Tribal Bone Circlet", "A band of monster bone decorated with small teeth. It pulses with a faint spiritual energy.", EquipmentSlot.Head, 1.2f, 2, 2, 25f, 25f, 1f, 0f);
        
        // Note: Rusty Miner's Helmet reduces Agility by -1. We'll map that to a slight movement speed penalty for now.
        CreateArmor("Rusty Miner's Helmet", "An iron pot-style helmet used by Labyrinth workers. The rust makes it heavy and awkward.", EquipmentSlot.Head, 4.5f, 2, 2, 60f, 60f, 3f, -0.2f);
        
        CreateArmor("Boar-Hide Hood", "Thick fur provides warmth and moderate padding against blunt strikes.", EquipmentSlot.Head, 2.0f, 2, 2, 45f, 45f, 2f, 0f);
        
        CreateArmor("Beetle-Chitin Mask", "Crafted from the discarded shell of a Floor 1 Giant Beetle. It’s harder than leather but smells faintly of rot.", EquipmentSlot.Head, 3.0f, 2, 2, 55f, 55f, 4f, 0f);
        
        CreateArmor("Cracked Sallet", "A discarded piece of city guard gear. A large crack on the side makes it unreliable.", EquipmentSlot.Head, 5.0f, 2, 2, 40f, 15f, 5f, -0.1f);
        
        CreateArmor("Shaman's Skull", "A hollowed-out beast skull. Wearing it makes you feel more connected to the Labyrinth's essence.", EquipmentSlot.Head, 3.5f, 3, 3, 35f, 35f, 2f, 0f);
        
        CreateArmor("Reinforced Turban", "Layers of heavy cloth reinforced with iron wires. Popular among scouts.", EquipmentSlot.Head, 1.5f, 2, 2, 20f, 20f, 1f, 0f);
        
        CreateArmor("Ogre-Skin Cowl", "Thick, coarse skin that is extremely difficult to cut through.", EquipmentSlot.Head, 4.0f, 2, 3, 70f, 70f, 4f, -0.2f);
        CreateArmor("Iron Chain Coif", "A mesh of iron rings worn over the head. It provides excellent protection against slashing.", EquipmentSlot.Head, 6.0f, 2, 2, 100f, 100f, 6f, -0.5f);

        // Low-Tier Chest Armor
        CreateArmor("Scavenged Leather Tunic", "A patchwork of leather scraps held together by thick twine. It’s better than being naked, but barely.", EquipmentSlot.Chest, 5.0f, 3, 3, 50f, 50f, 4f, 0f);
        CreateArmor("Boar-Hide Vest", "Thick, coarse hide from a forest boar. The smell is terrible, but the padding is decent.", EquipmentSlot.Chest, 8.0f, 3, 3, 80f, 80f, 7f, 0f);
        CreateArmor("Rusty Chain Shirt", "A heavy shirt of interlocking iron rings. It’s noisy and the rust flakes off with every move.", EquipmentSlot.Chest, 18.0f, 3, 4, 120f, 120f, 12f, -0.3f);
        CreateArmor("Bone Cuirass", "Large monster ribs lashed to a leather base. It offers great protection against slashing but is brittle.", EquipmentSlot.Chest, 12.0f, 3, 4, 70f, 70f, 10f, 0f);
        CreateArmor("Padded Gambeson", "Layers upon layers of quilted cloth. It’s excellent at absorbing blunt force.", EquipmentSlot.Chest, 6.0f, 3, 3, 60f, 60f, 6f, 0f);
        CreateArmor("Beetle Breastplate", "Carved from the thorax of a Giant Beetle. It’s hard, glossy, and surprisingly light.", EquipmentSlot.Chest, 10.0f, 3, 3, 100f, 100f, 11f, 0f);
        CreateArmor("Heavy Fur Mantle", "A massive pelt worn over the shoulders and chest. It provides warmth and bulk.", EquipmentSlot.Chest, 9.0f, 4, 4, 90f, 90f, 8f, 0f);
        CreateArmor("Scrap Brigandine", "Small plates of scavenged iron riveted between layers of heavy canvas.", EquipmentSlot.Chest, 15.0f, 3, 4, 110f, 110f, 14f, -0.1f);
        
        // Note: Ritual tattoos are 0 weight and 0x0 size. Set to 1x1 since a 0x0 grid object might break inventory Tetris
        CreateArmor("Tribal Markings", "Not physical armor, but magical ink that hardens the skin. It takes up no space but offers little protection.", EquipmentSlot.Chest, 0.0f, 1, 1, 9999f, 9999f, 1f, 0f);
        CreateArmor("Wood-Slat Armor", "Strips of hardwood bound by rope. It’s a desperate person’s protection.", EquipmentSlot.Chest, 7.0f, 3, 4, 40f, 40f, 5f, 0f);

        // Low-Mid Tier Chest Armor
        CreateArmor("Slab-Side Cuirass", "Thick plates of cured monster hide reinforced with iron bands along the ribs. It is heavy but reliable for Floor 2 expeditions.", EquipmentSlot.Chest, 14.5f, 3, 4, 150f, 150f, 18f, -0.2f);
        CreateArmor("Beast-Stalker Jerkin", "Crafted from the supple hide of a Labyrinth feline. It offers excellent mobility for barbarians who prefer agility over bulk.", EquipmentSlot.Chest, 8.0f, 3, 3, 110f, 110f, 10f, 0f);
        CreateArmor("Infused Bone Plate", "The chest plate of a Behemoth larva, soaked in spirit-essence to prevent cracking.", EquipmentSlot.Chest, 16.0f, 3, 4, 180f, 180f, 22f, -0.2f);
        CreateArmor("Iron-Link Vest", "A denser version of the rusty chain shirt. The links are smaller and more tightly woven, providing better protection against thrusts.", EquipmentSlot.Chest, 22.0f, 3, 4, 200f, 200f, 25f, -0.4f);
        CreateArmor("Thorny Carapace", "Taken from the spined beetles of the lower floors. Sharp protrusions make it dangerous to even stand near the wearer.", EquipmentSlot.Chest, 18.0f, 4, 4, 160f, 160f, 20f, -0.3f);
        CreateArmor("Veteran’s Harness", "A series of heavy leather straps and iron plates that leave the arms free for massive swings.", EquipmentSlot.Chest, 12.0f, 3, 3, 140f, 140f, 15f, 0f);
        CreateArmor("Granite Mail", "Iron mail coated in a thin layer of pulverized Labyrinth stone. It is incredibly heavy but stops almost anything.", EquipmentSlot.Chest, 30.0f, 4, 4, 350f, 350f, 35f, -0.7f);
        CreateArmor("Moss Wrap", "Living moss from the forest floors woven into a vest. It provides little physical defense but heals the wearer.", EquipmentSlot.Chest, 4.0f, 3, 3, 60f, 60f, 5f, 0f);
        CreateArmor("Ogre-Skin Coat", "Extremely thick skin that acts like natural armor. It’s cumbersome and makes the wearer look twice their size.", EquipmentSlot.Chest, 25.0f, 4, 5, 280f, 280f, 28f, -0.5f);
        CreateArmor("Ancient Bronze Plate", "A relic from an era before the Labyrinth was sealed. The bronze is green with age but the craftsmanship is superior to modern scrap.", EquipmentSlot.Chest, 20.0f, 3, 4, 220f, 220f, 24f, -0.3f);

        // Mid Tier Chest Armor
        CreateArmor("Black-Iron Greatplate", "Forged from the dense, dark iron found near the Labyrinth's volcanic vents. It is nearly impenetrable but stifling to wear.", EquipmentSlot.Chest, 42.0f, 4, 5, 600f, 600f, 48f, -0.8f);
        CreateArmor("Chimera-Hide Tunic", "Stitched from the varying hides of a Floor 5 Chimera. It pulses with residual magical energy.", EquipmentSlot.Chest, 12.0f, 3, 4, 250f, 250f, 22f, 0f);
        CreateArmor("Behemoth Carapace", "A full torso wrap made from the interlocking ribs of an Adult Behemoth.", EquipmentSlot.Chest, 30.0f, 4, 4, 450f, 450f, 40f, -0.6f);
        CreateArmor("Soul-Stitched Leather", "Leather armor that has been infused with crushed Soul Stones. It glows with a faint purple light during combat.", EquipmentSlot.Chest, 10.0f, 3, 3, 20f, 20f, 18f, 0f); // Fixed durability typo if any
        CreateArmor("Spiked Sentinel Plate", "Once worn by the guardians of the Labyrinth’s inner gates. The spikes are designed to punish aggressive monsters.", EquipmentSlot.Chest, 38.0f, 4, 5, 500f, 500f, 45f, -0.7f);
        CreateArmor("Berserker’s Harness", "A minimal set of heavy iron plates and enchanted leather straps designed for maximum range of motion.", EquipmentSlot.Chest, 15.0f, 3, 3, 180f, 180f, 25f, 0f);
        CreateArmor("Obsidian Breastplate", "Crafted from razor-sharp volcanic scales. It is brittle against hammers but almost impossible to cut.", EquipmentSlot.Chest, 22.0f, 3, 4, 220f, 220f, 35f, -0.2f);
        CreateArmor("Troll-Hide Mantle", "Soaked in regenerative chemicals, this thick hide actually attempts to knit itself—and its wearer—back together.", EquipmentSlot.Chest, 28.0f, 4, 4, 400f, 400f, 32f, -0.3f);
        CreateArmor("Centurion Lorica", "Master-crafted bronze and steel from a lost legion. It is perfectly balanced to distribute weight across the shoulders.", EquipmentSlot.Chest, 25.0f, 3, 4, 550f, 550f, 42f, -0.1f);
        CreateArmor("Parasite Vest", "A biological entity that mimics armor. It feeds on the player's nutrients to harden its outer shell.", EquipmentSlot.Chest, 5.0f, 3, 3, 999f, 999f, 15f, 0f);

        // High-Mid Tier Chest Armor
        CreateArmor("Behemoth Bone-Plate", "Forged from the massive ribcage of a Floor 10 Behemoth, reinforced with mithril wires.", EquipmentSlot.Chest, 38.0f, 4, 5, 700f, 700f, 55f, -0.7f);
        CreateArmor("Cursed Legion Mail", "Ghostly iron links that feel lighter than air but hum with the screams of a fallen army.", EquipmentSlot.Chest, 12.0f, 3, 4, 400f, 400f, 35f, 0f);
        CreateArmor("Dragon-Scale Hauberk", "Overlapping scales from a lesser fire wyrm. It is nearly immune to heat-based degradation.", EquipmentSlot.Chest, 28.0f, 3, 4, 850f, 850f, 60f, -0.2f);
        CreateArmor("Titan-Spiked Plate", "A jagged, brutal piece of armor designed to punish anyone foolish enough to strike the wearer.", EquipmentSlot.Chest, 45.0f, 4, 4, 900f, 900f, 65f, -0.8f);
        CreateArmor("Living Husk", "A symbiotic organism found on the deep forest floors that wraps itself around the host’s torso.", EquipmentSlot.Chest, 8.0f, 3, 3, 300f, 300f, 25f, 0f);
        CreateArmor("Obsidian War-Plate", "Forged in the volcanic depths. It is exceptionally sharp and dangerous for both the wearer and the enemy.", EquipmentSlot.Chest, 30.0f, 4, 5, 500f, 500f, 50f, -0.3f);
        CreateArmor("Sentinel Chassis", "A mechanical chest piece from the Labyrinth's creators. It pulses with a stabilizing blue light.", EquipmentSlot.Chest, 50.0f, 4, 4, 1200f, 1200f, 80f, -1.0f);
        CreateArmor("Vampiric Carapace", "A biological armor that feels warm to the touch. It craves the essence of those it defeats.", EquipmentSlot.Chest, 15.0f, 3, 4, 450f, 450f, 40f, 0f);
        CreateArmor("Star-Iron Brigandine", "Celestial metal plates riveted into heavy leather. It seems to defy the local gravity of the Labyrinth.", EquipmentSlot.Chest, 20.0f, 3, 3, 650f, 650f, 45f, 0f);
        CreateArmor("Berserker’s Wrap", "Tattered rags and heavy chains soaked in the blood of a thousand battles.", EquipmentSlot.Chest, 5.0f, 3, 2, 200f, 200f, 15f, 0f);

        // High Tier Chest Armor
        CreateArmor("Bastion of the World-Eater", "Carved from the heart-scales of the Labyrinth’s deepest wyrm. It vibrates with a frequency that shatters incoming arrows before they touch the surface.", EquipmentSlot.Chest, 65.0f, 4, 6, 2500f, 2500f, 110f, -0.6f);
        CreateArmor("Void-Absorbing Plate", "This armor doesn't reflect light; it consumes it. Attacks that hit the plate feel like they are being pulled into an infinite vacuum.", EquipmentSlot.Chest, 30.0f, 4, 4, 1000f, 1000f, 85f, -0.3f);
        CreateArmor("Star-Core Breastplate", "Forged within a dying sun, this plate is so dense it creates its own gravitational field, making it feel lighter than it actually is.", EquipmentSlot.Chest, 45.0f, 4, 5, 1800f, 1800f, 95f, -0.5f);
        CreateArmor("Dragon-God’s Ribs", "The literal ribcage of a fallen deity, fused with celestial gold. It pulses with an undying life force.", EquipmentSlot.Chest, 55.0f, 5, 5, 3000f, 3000f, 120f, -0.4f);
        CreateArmor("Heart-Pulse Bio-Armor", "A massive parasitic organism that serves as a second skin. It pumps adrenaline directly into the player's veins.", EquipmentSlot.Chest, 20.0f, 3, 4, 1500f, 1500f, 70f, 0f);
        CreateArmor("Titan Fortress Plate", "A massive, flat slab of Titan Steel bolted to a leather frame. It is less like armor and more like a mobile wall.", EquipmentSlot.Chest, 95.0f, 5, 6, 5000f, 5000f, 150f, -1.0f);
        CreateArmor("Wraith-Mail", "Ethereal links that exist between the physical and spirit planes. It allows the wearer to partially ignore the laws of physics.", EquipmentSlot.Chest, 5.0f, 3, 3, 600f, 600f, 40f, 0f);
        CreateArmor("Apocalypse Harness", "Tattered remains of a god’s armor. It radiates a \"Death Aura\" that wilts nearby plants and minor monsters.", EquipmentSlot.Chest, 25.0f, 3, 4, 1200f, 1200f, 80f, 0f);
        CreateArmor("Eternal Sentinel Chassis", "The core housing of an ancient Labyrinth Architect guardian. It hums with infinite power.", EquipmentSlot.Chest, 75.0f, 4, 6, 4000f, 4000f, 130f, -0.8f);
        CreateArmor("The Final Apron", "Layers of hide from every floor-boss in the Labyrinth, stitched with silver wire. It smells of copper and victory.", EquipmentSlot.Chest, 40.0f, 4, 4, 2000f, 2000f, 90f, -0.6f);

        // Low-Tier Leg Armor
        CreateArmor("Scavenged Leather Wraps", "Simple strips of cured leather wound tightly around the shins. They offer basic protection against scratches and low-level bites.", EquipmentSlot.Legs, 2.0f, 2, 2, 30f, 30f, 1f, 0f);
        CreateArmor("Boar-Hide Greaves", "Thick, bristly hide taken from a forest boar. Provides decent padding for the shins.", EquipmentSlot.Legs, 3.5f, 2, 2, 45f, 45f, 2f, 0f);
        CreateArmor("Rusty Miner Greaves", "Heavy iron plates salvaged from a mining suit. They are dented and loud, but they stop a blade.", EquipmentSlot.Legs, 6.0f, 2, 3, 70f, 70f, 4f, -0.1f);
        CreateArmor("Bone Shinguards", "Splints of monster bone lashed to leather boots. Crude but effective defense against low strikes.", EquipmentSlot.Legs, 4.0f, 2, 2, 40f, 40f, 3f, 0f);
        CreateArmor("Padded Leggings", "Heavy quilted fabric designed to absorb the impact of blunt weapons.", EquipmentSlot.Legs, 2.5f, 2, 3, 35f, 35f, 2f, 0f);
        CreateArmor("Beetle-Chitin Greaves", "Crafted from the leg-segments of a Giant Beetle. They are incredibly stiff but very light for their toughness.", EquipmentSlot.Legs, 3.0f, 2, 2, 55f, 55f, 4f, 0f);
        CreateArmor("Fur-Lined Boots", "Thick fur boots designed for the colder, damp floors of the Labyrinth.", EquipmentSlot.Legs, 4.5f, 2, 2, 50f, 50f, 3f, 0f);
        CreateArmor("Scrap Poleyns", "Circular metal plates protecting the knees, riveted to thick canvas trousers.", EquipmentSlot.Legs, 5.0f, 2, 3, 60f, 60f, 5f, 0f);
        CreateArmor("Tribal Sandals", "Open-toed sandals made of reinforced vines. They provide zero protection but allow for maximum speed.", EquipmentSlot.Legs, 0.5f, 2, 2, 20f, 20f, 0f, 0f);
        CreateArmor("Wood-Slat Leggings", "Strips of hardwood bound with rope. Cheap, effective, and easily replaced.", EquipmentSlot.Legs, 3.8f, 2, 3, 25f, 25f, 2f, 0f);

        // Low-Mid Tier Leg Armor
        CreateArmor("Slab-Side Greaves", "Thick plates of cured hide reinforced with iron bands. They are heavy but protect the shins from even the nastiest Floor 2 traps.", EquipmentSlot.Legs, 6.5f, 2, 3, 90f, 90f, 7f, 0f);
        CreateArmor("Beast-Stalker Boots", "Soft, quiet leather taken from a Labyrinth feline. Designed for those who want to move fast and strike first.", EquipmentSlot.Legs, 3.0f, 2, 2, 65f, 65f, 4f, 0f);
        CreateArmor("Infused Bone Shinguards", "Crafted from the shin bones of a Behemoth larva. The bone has been soaked in spirit-essence to prevent splintering.", EquipmentSlot.Legs, 5.5f, 2, 3, 110f, 110f, 8f, 0f);
        CreateArmor("Iron-Link Leggings", "A full mesh of iron rings worn over thick trousers. They provide excellent protection but rattle with every step.", EquipmentSlot.Legs, 9.0f, 2, 3, 130f, 130f, 10f, -0.2f);
        CreateArmor("Thorny Chitin Boots", "Sharp protrusions from these beetle-shell boots make your kicks lethal and discourage enemies from grabbing your legs.", EquipmentSlot.Legs, 4.5f, 2, 2, 85f, 85f, 6f, 0f);
        CreateArmor("Veteran’s Trousers", "Heavy-duty leather reinforced at the knees and thighs with steel studs.", EquipmentSlot.Legs, 5.0f, 2, 3, 95f, 95f, 7f, 0f);
        CreateArmor("Granite Greaves", "Iron greaves dipped in molten Labyrinth stone. They are incredibly heavy but turn your legs into pillars of stone.", EquipmentSlot.Legs, 12.0f, 3, 3, 200f, 200f, 14f, -0.4f);
        CreateArmor("Moss Gaiters", "Living moss woven into a leg wrap. It drinks the sweat of the wearer to stay hydrated and provide a cooling effect.", EquipmentSlot.Legs, 2.5f, 2, 2, 40f, 40f, 3f, 0f);
        CreateArmor("Ogre-Hide Wraps", "Coarse, thick skin that provides natural insulation and physical protection.", EquipmentSlot.Legs, 8.0f, 2, 3, 140f, 140f, 9f, -0.1f);
        CreateArmor("Ancient Bronze Greaves", "Beautifully crafted bronze with etched depictions of forgotten battles.", EquipmentSlot.Legs, 7.5f, 2, 3, 120f, 120f, 9f, 0f);

        // Mid Tier Leg Armor
        CreateArmor("Black-Iron Sabatons", "Heavy, pointed steel boots forged in the volcanic vents. They are designed to stomp through rubble and bone alike.", EquipmentSlot.Legs, 14.0f, 2, 3, 350f, 350f, 18f, -0.3f);
        CreateArmor("Chimera-Slink Greaves", "Crafted from the hind legs of a Chimera, these greaves feel as though they are pushing the wearer forward with every step.", EquipmentSlot.Legs, 5.0f, 2, 2, 150f, 150f, 10f, 0f);
        CreateArmor("Behemoth Bone Trousers", "Massive sections of femur bone carved into protective plates and lashed to heavy leather breeches.", EquipmentSlot.Legs, 11.0f, 2, 4, 280f, 280f, 16f, -0.2f);
        CreateArmor("Soul-Etched Guards", "Iron guards etched with purple runes that stabilize the wearer’s spiritual flow through their lower meridians.", EquipmentSlot.Legs, 6.5f, 2, 3, 180f, 180f, 12f, 0f);
        CreateArmor("Spiked Sentinel Greaves", "Polished steel greaves covered in cruel, forward-facing spikes. Perfect for a barbarian who leads with their knees.", EquipmentSlot.Legs, 12.5f, 2, 3, 300f, 300f, 20f, -0.2f);
        CreateArmor("Berserker’s Caged Boots", "Heavy boots with iron straps that lock the ankles into a rigid position for maximum power output.", EquipmentSlot.Legs, 8.0f, 2, 2, 200f, 200f, 14f, -0.1f);
        CreateArmor("Obsidian Chausses", "Trousers covered in overlapping obsidian scales. They are sharp to the touch and provide high resistance to slashing.", EquipmentSlot.Legs, 9.5f, 2, 4, 170f, 170f, 15f, -0.1f);
        CreateArmor("Troll-Hide Breeches", "Thick, rubbery hide that pulses with a slow, regenerative rhythm.", EquipmentSlot.Legs, 10.0f, 3, 3, 250f, 250f, 13f, -0.2f);
        CreateArmor("Centurion Greaves", "Perfectly preserved bronze greaves from a lost age. The weight distribution is so perfect they feel lighter than leather.", EquipmentSlot.Legs, 4.0f, 2, 3, 320f, 320f, 17f, 0f);
        CreateArmor("Parasitic Wraps", "Living tendrils that wrap around the legs, digging into the muscles to provide unnatural speed.", EquipmentSlot.Legs, 2.0f, 2, 2, 999f, 999f, 5f, 0f);

        // High-Mid Tier Leg Armor
        CreateArmor("Behemoth Bone-Crushers", "Heavy boots carved from the kneecaps and shins of a Floor 12 Behemoth. They turn every step into a mini-tremor.", EquipmentSlot.Legs, 16.5f, 2, 3, 500f, 500f, 24f, -0.2f);
        CreateArmor("Cursed Legion Greaves", "Ethereal iron plates that seem to float slightly off the skin. They carry the weight of an army's march.", EquipmentSlot.Legs, 5.0f, 2, 3, 300f, 300f, 18f, 0f);
        CreateArmor("Dragon-Scale Poleyns", "Reinforced knee and shin protection made from fire-hardened dragon scales.", EquipmentSlot.Legs, 12.0f, 2, 3, 650f, 650f, 28f, -0.1f);
        CreateArmor("Titan-Spiked Guards", "Jagged Titan-Steel plates that make it impossible for enemies to trip or grapple the wearer without taking damage.", EquipmentSlot.Legs, 20.0f, 3, 4, 700f, 700f, 32f, -0.3f);
        CreateArmor("Living Root Trousers", "Thick, muscular vines that have grown into the shape of leggings. They pulse with green life.", EquipmentSlot.Legs, 4.0f, 2, 3, 250f, 250f, 12f, 0f);
        CreateArmor("Obsidian War-Greaves", "Razor-sharp obsidian shards bound to heavy metal plates. Every kick is a lethal strike.", EquipmentSlot.Legs, 14.0f, 2, 4, 400f, 400f, 25f, -0.2f);
        CreateArmor("Sentinel Stabilizers", "Mechanical leg braces from a lost era. They emit a low hum and lock into place during heavy swings.", EquipmentSlot.Legs, 25.0f, 3, 3, 900f, 900f, 35f, -0.5f);
        CreateArmor("Vampiric Greaves", "Blood-red metal that feels warm and hungry. It drinks the splattered blood of fallen foes.", EquipmentSlot.Legs, 9.0f, 2, 3, 350f, 350f, 20f, -0.1f);
        CreateArmor("Star-Iron Sabatons", "Boots made from celestial ore. They feel oddly light, as if they are trying to return to the sky.", EquipmentSlot.Legs, 7.0f, 2, 2, 550f, 550f, 22f, 0f);
        CreateArmor("Berserker’s Shackles", "Heavy iron bands that were once used to imprison a mad king. Now they serve as armor.", EquipmentSlot.Legs, 18.0f, 2, 2, 800f, 800f, 30f, -0.2f);

        // High Tier Leg Armor
        CreateArmor("Primordial King Greaves", "Forged from the \"roots\" of the Labyrinth itself. They anchor the wearer to the earth, making them an immovable object.", EquipmentSlot.Legs, 28.0f, 2, 4, 1500f, 1500f, 50f, -0.4f);
        CreateArmor("Void Treads", "Boots that don't seem to fully touch the ground. They leave trail of fading shadow in their wake.", EquipmentSlot.Legs, 8.0f, 2, 2, 600f, 600f, 35f, 0f);
        CreateArmor("Star-Forged Sabatons", "Forged from the core of a fallen star. Their internal gravity helps the wearer carry impossibly heavy loads.", EquipmentSlot.Legs, 18.0f, 2, 3, 2000f, 2000f, 45f, -0.2f);
        CreateArmor("Dragon-God Greaves", "Crafted from the shin-scales of an Ancient Fire Wyrm. They radiate a heat that incinerates projectiles.", EquipmentSlot.Legs, 22.0f, 3, 4, 1800f, 1800f, 55f, -0.3f);
        CreateArmor("Sentinel Braces", "Ancient mechanical braces that automate movement, allowing the wearer to walk for days without fatigue.", EquipmentSlot.Legs, 35.0f, 3, 3, 3000f, 3000f, 60f, -0.6f);
        CreateArmor("Titan Wall-Greaves", "Massive slabs of Titan Steel bolted together. Each step sounds like a hammer hitting an anvil.", EquipmentSlot.Legs, 45.0f, 3, 5, 5000f, 5000f, 75f, -0.8f);
        CreateArmor("Soul-Reaper Gaiters", "Tattered rags that pulse with a ghostly light. They feed on the life-force of those the wearer treads upon.", EquipmentSlot.Legs, 4.0f, 2, 2, 500f, 500f, 25f, 0f);
        CreateArmor("Heart-Pulse Leggings", "Biological armor that stimulates the leg muscles with electrical pulses, granting unnatural speed.", EquipmentSlot.Legs, 12.0f, 2, 3, 900f, 900f, 40f, 0f);
        CreateArmor("Apocalypse Greaves", "Rusted, jagged metal that reeks of death. The ground withers where the wearer stands.", EquipmentSlot.Legs, 20.0f, 2, 3, 1200f, 1200f, 48f, -0.3f);
        CreateArmor("Architect Pillars", "Shifting geometric plates that adapt to the terrain, ensuring the wearer never loses their footing.", EquipmentSlot.Legs, 15.0f, 2, 3, 1100f, 1100f, 42f, -0.2f);

        // Low-Mid Tier Head Armor
        CreateArmor("Boar-Tusk Greathelm", "A heavy iron pot helmet reinforced with the tusks of a giant forest boar. It offers solid protection at the cost of being cumbersome.", EquipmentSlot.Head, 8.5f, 3, 3, 120f, 120f, 9f, -0.1f);
        CreateArmor("Gladiator's Visor", "A heavy-duty steel visor salvaged from an arena fighter. It provides excellent frontal protection.", EquipmentSlot.Head, 6.5f, 2, 2, 100f, 100f, 7f, -0.1f);
        CreateArmor("Infused Stalker Hood", "Leather soaked in floor-essence, making it tougher than standard hide while remaining light enough for scouts.", EquipmentSlot.Head, 3.5f, 2, 2, 80f, 80f, 5f, 0f);
        CreateArmor("Stone-Skin Coif", "A hood crafted from the flexible, stony hide of a cavern-dweller. It is naturally resistant to slicing.", EquipmentSlot.Head, 9.0f, 2, 3, 150f, 150f, 9f, 0f);
        CreateArmor("Feral Totem Mask", "A mask carved from hardwood and bone. It makes the wearer feel the primal instincts of the Labyrinth.", EquipmentSlot.Head, 4.0f, 2, 2, 70f, 70f, 4f, 0f);
        CreateArmor("Reinforced Miner’s Cap", "A leather cap reinforced with steel plates. It’s a common mid-point for those who can't yet afford a full helm.", EquipmentSlot.Head, 5.0f, 2, 2, 90f, 90f, 6f, 0f);
        CreateArmor("Beetle-Guard Helmet", "Forged from the thickest plates of a Floor 2 Giant Beetle. It is extremely hard and heavy.", EquipmentSlot.Head, 10.0f, 3, 3, 160f, 160f, 11f, -0.2f);
        CreateArmor("Shaman’s Ritual Crown", "A crown made of woven briars and monster horns. It stabilizes the wearer's focus.", EquipmentSlot.Head, 3.0f, 2, 3, 50f, 50f, 3f, 0f);
        CreateArmor("Heavy Chain Hauberk", "Thick iron rings that drape over the head and shoulders. Provides reliable defense but is loud and heavy.", EquipmentSlot.Head, 7.5f, 2, 3, 130f, 130f, 8f, -0.3f);
        CreateArmor("Heavy Bone Mask", "A full-face mask carved from the skull of a Behemoth. It offers terrifying protection.", EquipmentSlot.Head, 8.0f, 3, 3, 110f, 110f, 10f, 0f);

        // Mid-Tier Head Armor
        CreateArmor("Black-Iron Barbuta", "Forged from deep-floor iron, this sleek helmet offers near-impenetrable defense against standard low-tier blades.", EquipmentSlot.Head, 12.0f, 3, 3, 300f, 300f, 15f, -0.1f);
        CreateArmor("Beastmaster’s Crown", "Crafted from the preserved horns of a Floor-Boss, this crown pulses with a commanding aura that bolsters the wearer's resolve.", EquipmentSlot.Head, 5.5f, 3, 2, 200f, 200f, 10f, 0f);
        CreateArmor("Obsidian War-Mask", "Sharp, volcanic glass fashioned into a terrifying visage. It is brittle but exceptionally lethal in appearance.", EquipmentSlot.Head, 8.0f, 2, 3, 180f, 180f, 12f, 0f);
        CreateArmor("Steel-Plated Bear Cowl", "A massive bear pelt reinforced with overlapping steel plates. It provides a mix of organic insulation and metal protection.", EquipmentSlot.Head, 14.5f, 3, 4, 350f, 350f, 18f, -0.3f);
        CreateArmor("Cursed Sentry Helm", "A living helmet that whispers tactical warnings to the wearer. The metal seems to shift slightly to deflect incoming blows.", EquipmentSlot.Head, 10.0f, 2, 2, 250f, 250f, 20f, 0f);
        CreateArmor("Vanguard Greathelm", "Heavy, masterfully balanced dwarven steel. It is designed to withstand the crushing weight of falling debris.", EquipmentSlot.Head, 16.0f, 3, 3, 400f, 400f, 22f, -0.4f);
        CreateArmor("Mantis-Chitin Faceplate", "Taken from a Floor 4 Giant Mantis. The material is surprisingly light but offers high resistance to slashing attacks.", EquipmentSlot.Head, 4.5f, 2, 3, 150f, 150f, 11f, 0f);
        CreateArmor("Rune-Etched Mask", "An iron mask covered in glowing runes that hum with protective energy.", EquipmentSlot.Head, 7.0f, 2, 2, 220f, 220f, 13f, 0f);
        CreateArmor("Behemoth Basin", "A skull cap carved from the thickest part of a Behemoth's cranium. It is nearly indestructible.", EquipmentSlot.Head, 13.0f, 3, 3, 500f, 500f, 16f, -0.1f);
        CreateArmor("Wyrm-Hood", "Lined with the scales of a lesser wyrm, this hood protects against both blades and elemental heat.", EquipmentSlot.Head, 6.0f, 2, 3, 190f, 190f, 14f, 0f);

        // High-Mid Tier Head Armor
        CreateArmor("Goliath’s Iron Brow", "A massive steel band forged for those with giant blood. It is brutally heavy and emphasizes raw power over comfort.", EquipmentSlot.Head, 18.0f, 3, 3, 450f, 450f, 25f, -0.2f);
        CreateArmor("Behemoth Scale Sallet", "Crafted from the impenetrable scales of a Floor 10 Behemoth. The scales are naturally resistant to physical trauma.", EquipmentSlot.Head, 15.0f, 2, 3, 600f, 600f, 22f, 0f);
        CreateArmor("Cursed Knight’s Visage", "A helm found in the \"Haunted Halls.\" It feels cold to the touch and hums with a dread that unsettles the living.", EquipmentSlot.Head, 10.0f, 2, 2, 350f, 350f, 20f, 0f);
        CreateArmor("Dwarven Masterwork Greathelm", "The pinnacle of traditional dwarven smithing. Perfectly balanced despite its extreme density.", EquipmentSlot.Head, 22.0f, 3, 4, 800f, 800f, 30f, -0.5f);
        CreateArmor("Living Vine Circlet", "A biological armor piece that weaves its roots into the player's scalp to provide nutrients—at a cost.", EquipmentSlot.Head, 5.0f, 2, 2, 150f, 150f, 12f, 0f);
        CreateArmor("Abyssal Guard Mask", "Forged in total darkness, this mask is intended for those who hunt in the Labyrinth's most lightless depths.", EquipmentSlot.Head, 12.0f, 2, 3, 400f, 400f, 24f, 0f);
        CreateArmor("Titan-Spiked Basin", "A jagged iron bowl covered in defensive spikes designed to punish those who strike the wearer.", EquipmentSlot.Head, 20.0f, 4, 4, 500f, 500f, 28f, -0.2f);
        CreateArmor("Wyrm-Skull Mask", "The literal skull of a lesser dragon, reinforced with mithril wires for structural integrity.", EquipmentSlot.Head, 14.0f, 3, 3, 550f, 550f, 26f, -0.1f);
        CreateArmor("Berserker’s Iron Crown", "A crown of rusted thorns that drives the wearer into a bloodthirsty, unyielding rage.", EquipmentSlot.Head, 8.0f, 2, 2, 300f, 300f, 18f, 0f);
        CreateArmor("Ancient Sentinel Helm", "A relic from the civilization that originally built the Labyrinth. It pulses with a rhythmic blue light.", EquipmentSlot.Head, 16.0f, 3, 3, 700f, 700f, 32f, -0.3f);

        // High Tier Head Armor
        CreateArmor("Crown of the Primordial King", "A jagged circlet forged from the very bedrock of the Labyrinth’s 20th floor. It exerts a gravitational pressure on the air around it.", EquipmentSlot.Head, 25.0f, 3, 3, 1200f, 1200f, 45f, -0.6f);
        CreateArmor("Void-Walker’s Greathelm", "A helmet that appears to be made of solidified smoke. Looking into the visor feels like staring into the end of time.", EquipmentSlot.Head, 12.0f, 2, 3, 500f, 500f, 38f, 0f);
        CreateArmor("Star-Forged Basin", "Forged from the metal of a fallen star, this helmet glows with a cold, celestial light that never fades.", EquipmentSlot.Head, 20.0f, 3, 3, 2000f, 2000f, 50f, -0.2f);
        CreateArmor("Dragon-God’s Plate", "The upper cranium of an Ancient Wyrm, reinforced with divine mithril. It still carries the heat of the dragon's final breath.", EquipmentSlot.Head, 18.0f, 4, 4, 1500f, 1500f, 55f, -0.1f);
        CreateArmor("The Eternal Gaze", "A mask with a thousand tiny crystalline eyes. It allows the wearer to perceive the flow of energy throughout the dungeon.", EquipmentSlot.Head, 10.0f, 2, 2, 400f, 400f, 30f, 0f);
        CreateArmor("Titan-Steel Bucket", "An absurdly thick cylinder of Titan Steel. It is effectively a portable bunker for your head.", EquipmentSlot.Head, 40.0f, 4, 4, 5000f, 5000f, 70f, -0.9f);
        CreateArmor("Soul-Consumer’s Hood", "A tattered hood that seems to eat the light around it. It feeds on the remnants of fallen enemies to repair itself.", EquipmentSlot.Head, 6.0f, 2, 2, 300f, 300f, 25f, 0f);
        CreateArmor("Heart-Pulse Sallet", "A living biological helm that beats in synchronization with the player's heart.", EquipmentSlot.Head, 14.0f, 2, 3, 800f, 800f, 42f, 0f);
        CreateArmor("Apocalypse Visor", "A relic of the end-times. Wearing it allows you to see the exact moment an enemy is about to strike.", EquipmentSlot.Head, 9.0f, 2, 2, 600f, 600f, 35f, 0f);
        CreateArmor("Architect’s Crown", "A crown made of shifting geometric shapes. It is said that the one who wears this can command the very walls of the Labyrinth.", EquipmentSlot.Head, 15.0f, 3, 3, 1000f, 1000f, 40f, 0f);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Generated 150 Armor pieces in Assets/Resources/Armor!");
    }

    private static void CreateArmor(string name, string desc, EquipmentSlot slot, float weight, int gW, int gH, float maxDurability, float currDurability, float armorClass, float speedPenalty)
    {
        ItemData item = ScriptableObject.CreateInstance<ItemData>();
        item.itemName = name;
        item.description = desc;
        item.equipSlot = slot;
        item.weight = weight;
        item.gridWidth = gW;
        item.gridHeight = gH;
        item.maxDurability = maxDurability;
        item.startingDurability = currDurability;
        item.armorClass = armorClass;
        item.movementSpeedPenalty = speedPenalty;
        item.isLivingWeapon = false; // Armor is currently not living by default

        // Ensure the folders exist
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
        {
            AssetDatabase.CreateFolder("Assets", "Resources");
        }
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Armor"))
        {
            AssetDatabase.CreateFolder("Assets/Resources", "Armor");
        }

        string safeName = name.Replace(" ", "").Replace("\"", "").Replace("'", "");
        string path = $"Assets/Resources/Armor/{safeName}.asset";

        AssetDatabase.CreateAsset(item, path);
    }
}
