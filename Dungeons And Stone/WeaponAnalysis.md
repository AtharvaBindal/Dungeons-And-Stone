# Weapon Stat Analysis

## Low Rank (1-10)
- Weight: 5.0 to 20.0 (Avg: ~11)
- Durability: 30 to 200 (Avg: 94)
- StrBonus (Living): 2-4
- Comments: Seems reasonable. The "Bastion Plank" at 20 weight and 200 durability is an outlier but fits its identity as a heavy shield.

## Low-Mid Rank (11-20)
- Weight: 4.5 to 22.0 (Avg: ~12)
- Durability: 75 to 300 (Avg: 140)
- StrBonus (Living): 2-4
- Comments: Good progression. Slight increase in average durability. Weight remains manageable early game.

## Mid Rank (21-30)
- Weight: 4.0 to 45.0 (Avg: ~24)
- Durability: 80 to 600 (Avg: 309)
- StrBonus (Living): 2-6
- Comments: A huge leap in weight and durability. The "Ogre Axe" at 45 weight is extremely heavy for mid-rank and guarantees overburdened, which fits its lore. "Ancestral Spike-Shield" at 600 durability is very high.

## High-Mid Rank (31-40)
- Weight: 12.0 to 55.0 (Avg: ~35)
- Durability: 200 to 1200 (Avg: 603)
- StrBonus (Living): 7-12
- Comments: Massive stat jumps. "Fossilized Club" has 1200 durability. StrBonus jumps into the double digits.

## High Rank (41-50)
- Weight: 12.0 to 95.0 (Avg: ~45)
- Durability: 100 to 9999 (Avg: 1910)
- StrBonus (Living): 12-20
- Comments: Legendary stats. "Titan Anchor" has 9999 durability and 95 weight (likely un-wieldable without insane strength, which fits). "Apocalypse Pike" has low durability (100) but that fits its gamble mechanic.

## Balancing Conclusion
The progression of weight, durability, and living weapon strength bonuses is actually **very well scaled** across the 5 ranks. The numbers fit the "gritty survivor turning into mythological barbarian" theme perfectly. The heavy outliers (Ogre Axe, Titan Anchor) are balanced by the carry capacity penalty system we already built.

### Next Steps for Damage
I will implement `baseDamage` and `staminaCost` based on weight and rank:
- **Stamina Cost** should directly correlate to the weapon's `weight` (e.g., Weight * 1.5).
- **Base Damage** should correlate to the **Rank tier** multiplied by a factor of the weapon's `weight` (so heavy, high-rank weapons hit like nukes).
