# Oath of the Damned — Game Systems

> **Purpose of this document:** **how the game works**, in detail. It describes every gameplay system: combat, stats, affinities, champions, how champions are obtained, progression, gear and game modes. This is where rules and numbers live. When a system is designed or changed, it's updated here. The big picture is in [GAME_CONCEPT_DOCUMENT.md](GAME_CONCEPT_DOCUMENT.md). What gets built in each version is in [VERSION_PLAN.md](VERSION_PLAN.md).

> **Last updated:** 2026-12-12
> **Markers:** *(decided)* = approved by the Game Director · **[PROPOSAL]** = Claude's suggestion, **not approved** · **[TBD]** = not designed yet. See [OPEN_QUESTIONS.md](OPEN_QUESTIONS.md).

---

## 1. Combat

### 1.1 Basics
- **Format:** turn-based, with the player's team against waves of enemies. *(decided)*
- **No grid or positioning** *(decided)*. No front or back rows. Strategy comes from turn order, skills, affinities and team synergy.
- **Team size:** 4 champions in most modes, 5 in some modes (for example boss raids). The champion count is set per mode in the data. *(decided)*
- **Waves:** a stage can have several waves of enemies, ending in a boss. HP and cooldowns carry over between waves. *(decided for v0.0.1)*
- **Win / lose:** win by defeating every enemy in the last wave. Lose when every champion on the player's team falls. *(decided for v0.0.1)*
- **Auto-battle** *(decided)*: champions automatically use their skills and fight enemies without the player controlling every turn. Available for encounters where players prefer a faster experience. Arrives around **v0.0.3** *(decided)*.
- **Battle speed** *(decided)*: the player can increase the speed of animations and combat to finish battles faster. **[TBD]:** in which version.

### 1.2 Turn order *(decided)*
- Every champion has a **Speed** stat that fills a **turn meter**.
- Whoever fills their turn meter first acts next.
- Effects can raise or lower the turn meter: in v0.0.1, **Increase Turn Meter** and **Decrease Turn Meter**; Turn Meter steal, Extra Turn and Instant Turn later *(decided, #110)*.
- Full rules (ticks, the extra kept after acting, tie order, battle start): [COMBAT_MECHANICS.md](COMBAT_MECHANICS.md) §4.

### 1.3 Skills
- Each champion has **4 skills**: 1 basic attack (no cooldown), 2 active skills (with cooldowns), 1 passive. *(decided for v0.0.1)*
- **Cooldowns, targeting and enemy AI** *(decided, #122)*: cooldowns go down at the start of the champion's own turn and pause while stunned; 7 target types; enemies follow their own ordered rule list. Full rules: [COMBAT_MECHANICS.md](COMBAT_MECHANICS.md) §6–§8.
- **Leader skill** *(decided)*: one champion on the team gives a bonus to the whole team.
- **Synergies** *(decided)*: synergies between heroes come **through their skills** (one hero's skill strengthens or sets up what another does). No named hero-combo system for now.

### 1.4 Buffs and debuffs
*(decided, #111)* **v0.0.1:** Increase ATK, Increase DEF, Increase SPD, Continuous Heal; Decrease DEF, Decrease SPD, Poison, Stun, Heal Reduction; plus Increase and Decrease Turn Meter. Approved additions (#133) are Shield, Provoke, Decrease ATK and Remove Debuffs. Each champion has a unique passive using shared triggers (#134). [Il-Mec](CHAMPIONS.md) also requires Strengthen, Decrease ACC and Ally Protection (#144). Rules, the debuff landing check (resist chance = RES − ACC, 0–85%) and the long-term library: [COMBAT_MECHANICS.md](COMBAT_MECHANICS.md) §5.

### 1.5 Affinities *(decided)*
Four affinities, which come from the four forces of the cosmos (see [STORY_BIBLE.md](STORY_BIBLE.md) §3.1).

| Affinity | Nature | Strong against | Weak against |
|---|---|---|---|
| **Arcane** | Magic and mystical energy | Primal | Might |
| **Primal** | Nature, life and instinct | Might | Arcane |
| **Might** | Physical power and destructive force | Arcane | Primal |
| **Void** | Cosmic energy and the unknown | — | — |

- **Each champion has exactly one affinity.** *(decided)*
- **Elements are not affinities.** Fire, Ice, Light, Darkness and the like are each faction's visual theme only (colors, spell effects, VFX). *(decided)*
- **What the advantage does:** Strong = more damage and a higher critical chance. Weak = less damage and a chance of a Weak Hit. Void is always neutral. *(decided)* Exact rules and numbers are in [COMBAT_MECHANICS.md](COMBAT_MECHANICS.md) §1.
- **Version:** not in v0.0.1. Planned for v0.0.3. *(decided)*

### 1.6 Stats *(decided)*

*Defined by the Game Director, 2026-12-12 (decision #79).*

| Stat | Short | What it does |
|---|---|---|
| **Health Points** | HP | How much damage a champion can take before being defeated. |
| **Attack** | ATK | How much damage a champion's ATK-based skills deal. **Unless a skill says otherwise, every skill scales off ATK.** |
| **Defense** | DEF | Reduces incoming damage. The higher the DEF, the less HP is lost from an attack. |
| **Speed** | SPD | How quickly a champion fills their turn meter. Champions act in order of SPD, fastest first. **A champion with 200 SPD acts twice as often as one with 100 SPD.** |
| **Critical Rate** | C. RATE | How often a champion's skills land as critical hits. |
| **Critical Damage** | C. DMG | Extra damage a critical hit deals on top of the skill's base damage. **150% C. DMG means a critical hit deals 250% damage** (100% base + 150%). |
| **Debuff Resistance** | RES | The chance to resist an enemy's debuffs. Against high RES, the attacker needs a lot of ACC. |
| **Debuff Accuracy** | ACC | The chance to land debuffs on enemies. ACC should be much higher than the target's RES for the best chance. |
| **Ignore Defense** | Ignore DEF | How much of the target's DEF an attack ignores. **100% Ignore DEF bypasses the target's entire DEF**, however high it is. *(new stat)* |

- **Leveling raises stats** *(decided)*: champions level from **1 to 60**. Levels raise mainly **HP, ATK and DEF**. The other stats (SPD, C. RATE, C. DMG, RES, ACC, Ignore DEF) come mainly **from gear** *(decided, #83)*. How much each level adds: see §1.7.
- *Which skills can scale off something other than ATK (for example DEF or HP)?* **[TBD]**

**Damage formula:** decided, see [COMBAT_MECHANICS.md](COMBAT_MECHANICS.md) §2 (#108). Resist chance = clamp(RES − ACC, 0, 85)% (§5.2, #111).

### 1.7 Base stats and leveling *(decided, 2026-12-13, #109)*

**Every champion has individual base stats.** The **role** sets the general stat distribution (which stats are high or low), not the exact numbers. Two Attack champions can have different HP, ATK, DEF and SPD.

**Store individual, ungeared 1★ level-60 values directly** (#130). Level-adjusted base = stored value × M(level) / M(60). At level 60 use the stored value unchanged. Interpolate M before dividing and keep the full ratio in calculations. This applies only to HP, ATK and DEF. SPD, C. RATE, C. DMG, RES, ACC and Ignore DEF **don't grow with level**.

| Level | Multiplier |
|---|---|
| 1 | 6.48 |
| 10 | 6.85 |
| 20 | 7.30 |
| 30 | 7.87 |
| 40 | 8.57 |
| 50 | 9.56 |
| 60 | 11.01 |

So **level 1 stat = level 60 stat × 6.48 / 11.01 ≈ × 0.5886**: leveling from 1 to 60 adds about **+70%**. Most extra power comes from gear and stars.

*(decided, #115)* Levels between the rows (for example 25) use **linear interpolation** between the nearest two rows. The multipliers live in the settings asset.

**Role reference values** (a guide for a typical champion of each role at 1★; individual champions differ):

| Role | Stat | Level 1 | Level 60 |
|---|---|---|---|
| **Attack** | HP | 8,240 | 14,000 |
| | ATK | 765 | 1,300 |
| | DEF | 530 | 900 |
| | SPD | 100 | 100 |
| **Defense** | HP | 10,594 | 18,000 |
| | ATK | 530 | 900 |
| | DEF | 765 | 1,300 |
| | SPD | 95 | 95 |
| **HP** | HP | 11,771 | 20,000 |
| | ATK | 500 | 850 |
| | DEF | 647 | 1,100 |
| | SPD | 98 | 98 |
| **Support** | HP | 9,417 | 16,000 |
| | ATK | 559 | 950 |
| | DEF | 618 | 1,050 |
| | SPD | 105 | 105 |

**Other base stats, the same for every champion** (gear raises them):

| C. RATE | C. DMG | RES | ACC | Ignore DEF |
|---|---|---|---|---|
| 15% | 50% | 30 | 0 | 0% |

**Check with the damage formula** (level 60, no gear, a 3.5× skill): an Attack champion defeats another Attack champion in about **5 hits**, and a Defense or HP champion in about **8**. A Defense champion needs about **11 hits** against another tank.

**[TBD]:** what higher stars add (#41); enemy and boss stats (with the enemy designs).

---

## 2. Champions

See [Champions](CHAMPIONS.md) for individual values and abilities. Keep the four role reference profiles as test data.

- **Roles (= classes):** Attack, Defense, Support, HP/Healer *(decided)*. A hero's **class is the same as their combat role**. There's no separate class layer such as warrior or mage.
- **Factions:** 16 factions in 4 groups *(decided)*. See [FACTIONS.md](FACTIONS.md).
- **Affinity:** one per champion *(decided)*
- **Roster size target:** about 20 champions from 4 factions in the first complete game (v1.0), with the other factions added later *(decided)*. **Long-term goal: 50 heroes** *(decided)*.
- **No champion rarity** *(decided, #123)*: every champion has the same standing. Power comes from level, stars and gear, so every champion stays worth using.
- **Champions never leave the player** *(decided)* (see [STORY_BIBLE.md](STORY_BIBLE.md) §6). Heroes are permanently unlocked through gameplay *(decided)*.
- **What every hero has** *(decided: [Design Principles](DESIGN_PRINCIPLES.md) §7)*: a unique appearance and identity, individual base attributes, unique active abilities, passive abilities, a defined combat role, a progression system, equipment customization, and individual lore and background.
- **Heroes belong to** races, factions and classes (= roles) *(decided; rarity removed, #123)*.

### 2.1 Oath Quests and awakening
- Each champion has an **Oath Quest**, and finishing it **awakens** the champion. *(decided)*
- An Oath Quest is a short personal story told through special battles. Awakening gives a stronger form, a better skill or a new passive.
- **[TBD] (future):** how awakening works in detail.

---

## 3. Getting Champions

The earlier three sources are merged with the Game Director's acquisition methods *(decided)*. **Random recruitment (summoning) is optional**: the game can be completed without it.

> **Recruitment rules** *(decided: [Design Principles](DESIGN_PRINCIPLES.md) §7.2)*: heroes are permanently unlocked; no premium currency; random recruitment complements, never replaces, guaranteed methods; specific and powerful heroes always have an identifiable way to be obtained.

| Source | How it works | Why it's there |
|---|---|---|
| **Main campaign** (= story recruits) | Unlock heroes by completing specific chapters. | Guaranteed starting team and story characters |
| **Crafting** (= shard crafting) | Bosses and dungeons drop **shards** for specific heroes. Collect enough to assemble that hero. | Work toward a specific hero, with no luck involved |
| **Boss encounters** | Unlock heroes by defeating optional bosses. | Rewards for hard optional fights |
| **Exploration** | Heroes found on hidden or optional stages of the chapter map (see §6). | Rewards exploring |
| **Random recruitment** (= summoning), *optional* | Spend **summon tokens** earned in the game (no real money). **One token type**, with no tiers *(decided, #123)*. | The excitement of a random pull |
| **Side quests, faction quests, faction challenges, achievements** | Saved for **later development** *(decided)*. See [VERSION_PLAN.md](VERSION_PLAN.md), section Later. | — |

### Fairness rules
- **Pity counter** *(decided, #7; redefined, #123)*: after a fixed number of summons with no **new** champion, the next summon is guaranteed to be **one the player doesn't own yet**.
- **Duplicates are never wasted:** a duplicate turns into rank-up material or shards for that champion. *(decided)*
- **No energy:** summon tokens are earned only by playing, never by waiting. *(decided)*

**[TBD]: drop rates, shard counts, the pity threshold. These get set during balancing.**

---

## 4. Progression

| System | Description | Status |
|---|---|---|
| **Level** | Champions gain XP from battles. **Levels 1 to 60** *(decided)*. | *(decided)* |
| **Ranks = Stars** | Ranks are the stars, upgradable from **1 to 6** *(decided)*. A hero starts at **1 star** and levels up to **level 60**. Only then can the star be upgraded. After a star upgrade the hero **stays at level 60** *(decided)*. Stars do **not** gate the level cap. **Ascension is the star upgrade itself** *(decided, #66, confirmed by #98)*: ranks are the stars, and ascension is the act of raising them. **[TBD] (future):** what each star gives and the cost. | *(decided)* |
| **Awakening** | Unlocked by finishing a champion's Oath Quest. **[TBD] (future):** how it works | *(decided)* |
| **Skill upgrades** | Improve skills using **[TBD]** items | *(decided)* |
| **Gear** | See section 5 | *(decided)* |
| **Masteries** | Included: part of pillar 3, Character Development ([Design Principles](DESIGN_PRINCIPLES.md) §1.1). **[TBD] (future):** how they work | *(decided: included)* |

### 4.1 Unlocking features: Nexus areas *(decided)*
The old sanctuaries were removed. Features now live in **areas of the Nexus**, which **unlock through campaign progression**, so the Nexus grows alongside the player. Unlocking should feel natural and meaningful, not artificially restrictive. When each area unlocks: **[TBD]**.

### 4.2 The hub: The Nexus *(decided)*
One illustrated 3D scene with clickable areas, with no walking. Oruun, the Last Warden, stands in the central area. Full description and rules: [Story Bible](STORY_BIBLE.md) §8.

| Area | Purpose |
|---|---|
| Hero Hall | Leveling, ascension/stars, skills, equipment, Lore pages |
| Summoning Chamber | Summon or recruit champions |
| Forge | Upgrade existing equipment (no crafting) |
| Training Grounds | Test builds and teams, practice battles, the battle simulator |
| Market | Buy resources and items for earned gold, from Oruun |
| Campaign Gate | Story missions and exploration |
| Dungeon Portal | Dungeons and their challenges |
| Tower · Boss Raids · Arena · Oath Quests | Each has its own access point |

No passive resource production and no timers.

---

## 5. Gear

- **v0.0.1 version** *(decided)*: 3 slots (weapon, armor, accessory) with fixed stats. No substats or sets. All equipment is available from the start.
- **Final design** *(decided)*: gear slots, each piece with a main stat, random substats, set bonuses and upgrade levels. **[TBD]: number of slots, list of sets**

### 5.1 v0.0.1 items *(decided, 2026-12-13, #112)*

**What each slot does:**
| Slot | Main job |
|---|---|
| **Weapon** | ATK, sometimes plus a secondary stat |
| **Armor** | DEF and/or HP |
| **Accessory** | The secondary stats (SPD, C. RATE, C. DMG, ACC, RES), which levels don't give (#83) |

**The 12 items** (4 per slot, so all 4 heroes can be fully geared; each item can be worn by **one hero at a time**). The names are placeholders.

| Weapons | Armor | Accessories |
|---|---|---|
| Longsword: +250 ATK | Plate Armor: +250 DEF | Ring of Haste: +15 SPD |
| War Axe: +150 ATK, +10% C. RATE | Brigandine: +2,500 HP | Amulet of Ruin: +10% C. RATE, +20% C. DMG |
| Spear: +150 ATK, +40 ACC | Scale Mail: +125 DEF, +1,250 HP | Seer's Charm: +60 ACC |
| Staff: +100 ATK, +8 SPD | Warded Robe: +100 DEF, +40 RES | Ward Talisman: +60 RES |

**How gear stats are added:**
- **Displayed stat = level-adjusted base + gear** (level multiplier: §1.7).
- **Percentage buffs and debuffs apply to the level-adjusted base only, not to gear.** Example: Increase ATK +25% on a champion with 1,300 base ATK adds +325, whatever the weapon.

**Scale check** (level 60): an Attack champion goes from 1,300 to 1,550 ATK (+19%); a tank with Brigandine from 18,000 to 20,500 HP (+14%); Ring of Haste makes a 100 SPD champion act 15% more often. All values live in the item data, so they're easy to tune.

---

## 6. Game Modes

| Mode | Purpose | Status |
|---|---|---|
| **Campaign** | Story chapters with stages at increasing difficulty. Each chapter is one fragment of a reality. | *(decided)* |
| **Exploration** | Each campaign chapter has a **map with hidden and optional stages** that reward exploring. No walking. | *(decided)* |
| **Dungeons** | **A series of battles** (waves, then a boss), like RAID, chosen from a menu. **No walking or 3D exploration.** Repeatable. Each one drops a specific type of gear or material. | *(decided)* |
| **Boss encounters** | Hard boss fights | *(decided)* |
| **Boss raids** | Hard boss fights that test a team's build. Can use teams of 5. | *(decided)* |
| **Tower** | Floors that get harder as you climb, with milestone rewards | *(decided)* |
| **Arena (vs AI)** | Fight pre-built AI teams, offline | *(decided)* |
| **Oath Quests** | Personal story battles for each champion | *(decided)* |
| **Faction modes** | Factions influence certain game modes and unlock faction-specific rewards. See [FACTIONS.md](FACTIONS.md). **[TBD]:** which modes | *(decided: exists)* |
| **Side quests, faction quests, faction challenges, achievements** | Ideas saved for later development | *(later)* |

*What each version includes is in [VERSION_PLAN.md](VERSION_PLAN.md).*
