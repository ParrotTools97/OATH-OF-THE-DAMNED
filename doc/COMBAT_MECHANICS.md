# Oath of the Damned — Combat Mechanics

> **Purpose of this document:** **the exact rules and math of combat.** [GAME_SYSTEMS.md](GAME_SYSTEMS.md) says *what* each system is. This document says *precisely how it calculates*: affinity effects, and later the damage formula, critical hits, the turn meter, and buff and debuff chances. Code is written from this document, so every rule here must be clear enough to program.

> **Last updated:** 2026-12-12
> **Markers:** *(decided)* = accepted · **[PROPOSAL]** = suggested, not accepted yet · **[TBD]** = open (see [OPEN_QUESTIONS.md](OPEN_QUESTIONS.md))
> **Related:** [Game Systems](GAME_SYSTEMS.md) · [Story Bible](STORY_BIBLE.md) §3.1 and §3.3 (the lore behind affinities) · [Version Plan](VERSION_PLAN.md)

---

## 1. Affinities

**Version:** not in v0.0.1. Planned for v0.0.3. *(decided)* The rules are written now so the combat code can leave room for them.

### 1.1 The affinity cycle (decided)

| Attacking affinity | Strong against | Weak against |
|---|---|---|
| **Arcane** | Primal | Might |
| **Primal** | Might | Arcane |
| **Might** | Arcane | Primal |
| **Void** | None | None |

```
          ARCANE
         ↗      ↘
     MIGHT  ←  PRIMAL        VOID: outside the cycle
```
*Arrows point from the strong affinity to the one it beats: Arcane → Primal → Might → Arcane.*

### 1.2 The full matchup table
Every possible attacker and defender pairing. This table **is** the rule, and the code reads it directly.

| Attacker ↓ / Defender → | Arcane | Primal | Might | Void |
|---|---|---|---|---|
| **Arcane** | Neutral | **Strong** | *Weak* | Neutral |
| **Primal** | *Weak* | Neutral | **Strong** | Neutral |
| **Might** | **Strong** | *Weak* | Neutral | Neutral |
| **Void** | Neutral | Neutral | Neutral | Neutral |

Reading it: *Arcane attacking Primal = Strong.* Same affinity against same affinity is always Neutral.

### 1.3 Combat effects *(decided, replaced 2026-12-12)*

**Affinity advantage:** attacking an affinity you're strong against.

| Bonus | Percentage |
|---|---|
| Extra Critical Rate | **+15%** |
| Chance of a **Strong Hit** | **30%** |
| Extra damage on a Strong Hit | **+30%** |

**Affinity disadvantage:** attacking an affinity that is stronger than yours.

| Penalty | Percentage |
|---|---|
| Damage reduction (always) | **−20%** |
| Chance of a **Weak Hit** | **35%** |
| Extra damage reduction on a Weak Hit | **−30%** |
| Critical Rate | **−15%** |

**A Weak Hit also prevents any debuffs attached to that attack from being applied.**

**Neutral:** **0% bonus or penalty**. This applies to Void (purple), attacking or defending, and to the same affinity attacking the same affinity.

**Quick example:** a champion who normally deals 10,000 damage.

| Situation | Damage |
|---|---|
| Normal hit | 10,000 |
| Strong Hit | 13,000 (×1.30) |
| Weak affinity penalty only | 8,000 (×0.80) |
| Weak Hit + affinity penalty | 5,600 (×0.80 × 0.70) |

*There is no longer a flat damage bonus with an advantage: the extra damage comes only from Strong Hits.*

#### Critical hits vs. Strong and Weak Hits *(decided)*
**They are mutually exclusive.** An attack is only one of these: a Critical Hit, a Strong Hit, a Weak Hit, or a Normal Hit.

- **The critical roll comes first.** If the attack is critical, it uses the champion's **Critical Damage (C. DMG)**, and no Strong or Weak Hit is rolled.
- **Strong and Weak Hits are rolled only when the attack is not critical.**
- **The +15% affinity Critical Rate** raises the **chance** of a critical hit, not its damage.
- **A champion with 100% Critical Rate never lands Strong Hits.** Critical hits take priority, so the advantage gives no extra damage through Strong Hits.

**Possible outcomes:**

| Matchup | Possible outcomes |
|---|---|
| Advantage | Critical Hit · Strong Hit · Normal Hit |
| Disadvantage | Critical Hit · Weak Hit · Normal Hit |
| Neutral | Critical Hit · Normal Hit |

**Example with an advantage:** 10,000 base damage, 200% C. DMG.

| Hit type | Damage |
|---|---|
| Normal | 10,000 |
| Strong | 13,000 |
| Critical | 30,000 (100% base + 200% C. DMG) |
| Critical + Strong | **Impossible** |

#### Weak Hits and debuffs *(decided)*
- A Weak Hit **reduces damage by another 30%**, on top of the **20% affinity penalty** applied first.
- A Weak Hit **cannot be critical**.
- A Weak Hit **cannot apply the debuffs** attached to that attack, and **more Accuracy can't change this**. Even 300 or 400 ACC doesn't help.
- **There is no separate debuff Accuracy penalty.** A disadvantage hurts debuff reliability **through Weak Hits**, not by lowering the Accuracy stat.

**How debuffs are applied:**
1. If the attack is a Weak Hit, its debuffs are cancelled.
2. Otherwise, the attacker's **Accuracy** is checked against the target's **Resistance** to decide whether each debuff lands. Resist chance = clamp(RES − ACC, 0, 85)% (§5.2, #111).

**The numbers live in one settings asset** and can be tuned after playtesting.

### 1.4 Void: completely independent (decided)
Void stays **outside the cycle**. A Void champion:
- deals **normal damage to everyone**: no bonus, no penalty
- takes **normal damage from everyone**: no bonus, no penalty

**Why this works:**
- **Strategically unique, not stronger.** Void champions are never the best counter and never a bad pick. They're **reliable**, not overpowered.
- **It matches the lore.** The Void has always been a mystery, one of the four forces that stands apart (Story Bible, 3.2).
- **It's a real team-building choice.** Against an enemy team with mixed affinities, a Void champion is safe. Against a single-affinity boss, a counter-affinity champion is better. The player has to choose.

**Balance risk to watch:** because Void is never weak, players might fill teams with Void champions to avoid all risk. *How to manage it:* Void champions are limited to a few factions (see the usual affinities in [FACTIONS.md](FACTIONS.md)), and their individual stats or skills can be tuned slightly lower if playtesting shows they're too safe. **[TBD] after playtesting.**

### 1.5 What affinity affects, and what it doesn't (decided)

| Affected by affinity | Not affected by affinity |
|---|---|
| Damage from attacks | Healing |
| Critical rate on attacks (+15% Strong, −15% Weak) | Buffs on allies |
| Strong Hit chance (Strong only) and Weak Hit chance (Weak only) | Shields |
| **Debuffs:** a Weak Hit cancels the attack's debuffs, whatever the Accuracy. No separate Accuracy penalty. | Turn order and Speed |
| | Damage over time already applied (poison, burn) |

*Rule of thumb:* affinity only matters when one champion **acts against an enemy**. Anything done to an ally, or happening on its own, ignores affinity.

### 1.6 Where affinity fits in the damage calculation (decided)
Affinity is **one step** of the full damage calculation, which is in **§2.1** *(decided, #108)*. In short:

```
1. Base damage      = Stat × skill multiplier × bonuses          (§2.1)
2. Defense          = × defense curve, then random roll at the end (§2.1)
3. Affinity         = × 1.00 (Strong, Neutral, Void) / × 0.80 (Weak)
4. Critical roll    = critical rate (+15% if Strong, −15% if Weak)
                      → if critical: × (1 + C. DMG), skip step 5
5. Strong/Weak roll = only if NOT critical:
                      if Strong: 30% chance → × 1.30 (Strong Hit)
                      if Weak: 35% chance → × 0.70 (Weak Hit), and its debuffs are cancelled
6. Final damage     = rounded, minimum 1
7. Debuffs          = if not a Weak Hit: ACC vs. RES check for each debuff   (§5.2)
```

In v0.0.1 step 3 simply uses × 1.00 for everyone, so affinities can be switched on in v0.0.3 without rewriting combat.

### 1.7 How the player sees it (UI) (decided)
- **Affinity icon** on every champion and enemy portrait (one icon and color per affinity).
- **Arrow when targeting:** a **green ▲** over enemies you're strong against, a **red ▼** over enemies you're weak against.
- **Damage text:** "**Strong Hit**" for a Strong Hit, "**Weak Hit**" for a Weak Hit.
- **Before a battle:** the stage screen shows the enemy affinities, so the player can pick counters.

### 1.8 Effect on game design (decided)
- **It supports pillar 1 (team building).** Dungeons and bosses with **one main affinity** push the player to build a diverse roster and keep more than one team.
- **Content can be designed around it:** for example a Primal boss that rewards Arcane teams.
- **Enemies follow the same rules** as the player's champions.

### 1.9 How it will be built (for later) (decided)
- The matchup table (1.2) becomes **one data asset** in Unity: a 4×4 grid of Strong/Neutral/Weak.
- The numbers (+15%, 30%, +30%, −20%, 35%, −30%…) live in **one settings asset**, so tuning never needs code changes.
- Each champion's data has one **Affinity** field.

---

## 2. Damage Formula *(decided, 2026-12-13, #108)*

**Version:** v0.0.1. All tuning numbers below live in **one settings asset**, so they can change after playtesting without touching code.

### 2.1 The calculation, step by step

```
1. Effective DEF  = DEF × (1 − Decrease DEF) × (1 − Ignore DEF)
2. Base damage    = Stat × skill multiplier × (1 + skill upgrade bonus) × (1 + damage bonuses)
3. Defense        = × (0.15 + 0.85 × e^(−Effective DEF / 1500))
4. Affinity       = × 0.80 if attacking at a disadvantage (otherwise × 1.00)      → §1.3
5. Critical roll  = if critical: × (1 + C. DMG), and skip step 6                 → §1.3
6. Strong / Weak  = only if NOT critical: Strong Hit × 1.30 / Weak Hit × 0.70    → §1.3
7. Random roll    = × a random value between 0.95 and 1.05
8. Final damage   = rounded, minimum 1
9. Debuffs        = if not a Weak Hit: ACC vs. RES check for each debuff          → §5.2
```

### 2.2 The parts explained

| Part | Meaning |
|---|---|
| **Stat** | The stat the skill scales off. **ATK unless the skill says otherwise** *(decided, #79)*. Il-Mec uses DEF on A1 and A3. Nerissa uses her own MAX HP on A1. See [Champions](CHAMPIONS.md) (#144). |
| **Skill multiplier** | Set per skill, for example 4.0× ATK. Values come with the skill designs. |
| **Skill upgrade bonus** | Extra damage from upgrading the skill (the "book" multiplier). **[TBD]** with the skill upgrade system; **0 in v0.0.1** (no upgrades). |
| **Damage bonuses** | Effects that raise damage directly, for example a passive giving +20% damage. Values **[TBD]** with the skills. |
| **Decrease DEF** | A **debuff** that lowers the target's DEF before the calculation. Its value goes on the buff and debuff list (§5). |
| **Ignore DEF** | The attacker's stat: ignores a percentage of the DEF that's left after Decrease DEF. 100% ignores all of it *(decided, #79)*. |
| **Defense curve** | Defense can **never block more than 85%** of the damage. Low DEF protects less; beyond about 4,000 DEF, extra DEF adds very little. |
| **Random roll** | Small variation so the same hit doesn't always show the same number. Automated tests use a fixed value. |

Tuning numbers in the settings asset: **0.15** (minimum damage left), **0.85**, **1500** (how fast DEF takes effect), **0.95–1.05** (random range).

### 2.3 Defense: how much damage gets through

| Effective DEF | Damage left |
|---|---|
| 0 | 100% |
| 500 | 75.9% |
| 1,000 | 58.6% |
| 2,000 | 37.4% |
| 3,000 | 26.5% |
| 4,000 | 20.9% |
| 5,000 | 18.0% |
| very high | never below 15% |

*(decided, #115)* The champion screen shows DEF as a damage reduction percentage too (for example "DEF 1,000 → −41% damage"), because the curve isn't easy to read from the DEF number alone.

### 2.4 Worked example
A champion with **5,000 ATK** uses a **4.0× ATK** skill on an enemy with **4,000 DEF**, under **60% Decrease DEF**, with **50% Ignore DEF**:
1. Effective DEF = 4,000 × 0.40 × 0.50 = **800**
2. Base damage = 5,000 × 4.0 = **20,000**
3. Defense = 0.15 + 0.85 × e^(−800/1500) = **0.649** → 12,973
4. Neutral affinity → 12,973
5. Not critical. (A critical hit with 200% C. DMG would give × 3 → 38,918.9572 before the random roll, rounded to 38,919 for a ×1.00 roll.)
6. Neutral, so no Strong or Weak roll
7. Random roll, for example × 1.02 → **13,232**
8. Final damage: **13,232**

### 2.5 Names used in this game
Other games use different names for similar results. This document always uses: **disadvantage penalty** (× 0.80, every attack against a stronger affinity), **Strong Hit** (× 1.30) and **Weak Hit** (× 0.70).

## 3. Critical Hits
Base values *(decided, #109)*: **C. RATE 15%** and **C. DMG 50%** for every champion; gear raises them. A critical hit deals × (1 + C. DMG), so base damage × 1.5. Full base stats: [GAME_SYSTEMS.md](GAME_SYSTEMS.md) §1.7.

## 4. Turn Meter *(decided, 2026-12-13, #110)*

### 4.1 How it fills
- Every champion (and enemy) has a **turn meter** from **0% to 100%**. It fills according to their **effective Speed**.
- **Effective SPD** = base SPD + gear + Increase / Decrease Speed buffs and debuffs (§5).
- The battle runs in **ticks**. Each tick, every combatant gains **SPD × 0.07** turn meter points. The **0.07** lives in the settings asset.
- A combatant is **ready** at **100% or more**.

| SPD | Gained per tick | Ticks to reach 100 (first turn) |
|---|---|---|
| 100 | 7 | 15 |
| 150 | 10.5 | 10 |
| 200 | 14 | 8 |
| 250 | 17.5 | 6 |
| 300 | 21 | 5 |

In simple terms, **time to a turn = 100 / SPD**: 200 SPD → 0.50, 100 SPD → 1.00, 250 SPD → 0.40, 150 SPD → 0.67 (simulation units, not seconds).

### 4.2 After acting: the extra is kept
After acting, a champion's turn meter goes **down by 100, not to 0**. A champion at 112% acts and keeps 12%. Because of this, over a battle **200 SPD gets exactly twice as many turns as 100 SPD** (#79), even though ticks are counted in whole steps.

### 4.3 Who acts first
When one or more combatants are ready, **time stops** and they act **one at a time** in this order:
1. **Highest current turn meter** first
2. If equal: **highest SPD**
3. If still equal: **the player's team before enemies**
4. If still equal: **slot order** (1 → 4)

Then the ticks continue. These rules make every battle repeatable, which the battle simulator needs.

*Example:* A (250 SPD, 112%), B (300 SPD, 105%) and C (200 SPD, 100%) are all ready. **A acts first**, because it has the most turn meter, even though B is faster. Then B, then C.

### 4.4 Battle start
Initialize meters to **0%**, then apply battle-start passives once per dungeon run (#148). Elyra gives allies 10 points. Resolve readiness by §4.3.

### 4.5 Effects that change the turn meter
| Effect | What it does | Version |
|---|---|---|
| **Increase Turn Meter** | Fills a target's turn meter by a set amount (for example +15%) | **v0.0.1** |
| **Decrease Turn Meter** | Lowers an enemy's turn meter by a set amount (for example −15%); never below 0% | **v0.0.1** |
| **Turn Meter steal** | Removes turn meter from an enemy and gives it to the user | Future |
| **Extra Turn** | Another action right away, without filling the meter again | Future |
| **Instant Turn** | Acts immediately, as the skill describes | Future |

The exact amounts are set per skill, with the champion designs. Whether Decrease Turn Meter is resisted with RES is decided with the buff and debuff list (§5).

## 5. Buffs and Debuffs *(decided, 2026-12-13, #111)*

### 5.1 General rules
1. **Duration is counted in turns.** An effect lasts 1, 2, 3 or more turns, set by the skill. It goes down by 1 at the **end of the holder's own turn**, and disappears at 0. Some effects are permanent or have special duration rules. A new self-buff skips the casting turn (#175).
2. **Strength is a setting, not a separate mechanic.** Many effects come in two strengths (for example Increase ATK 25% or 50%). The data stores the effect once, with its strength as a parameter.
3. **Non-stacking effects** *(decided, #131)*. Equal strength keeps the longer duration. A weaker application is rejected and cannot extend the current effect. A stronger application replaces the current effect in its slot, using the new source and duration, even when shorter.
   - **Poison** *(decided, #132)* stacks up to 10 times. Each stack uses one debuff slot and keeps its own source, strength and duration. Reject a new stack if either limit is full. Seven Poison stacks plus three other debuffs fill all ten slots.
4. **Opposite effects both apply:** Increase SPD +15% and Decrease SPD −15% cancel out.
   - **Percentage effects apply to the level-adjusted base only, not to gear** *(decided, #112)*: Increase ATK +25% on 1,300 base ATK adds +325, whatever the weapon.
5. **Limit:** at most **10 buffs and 10 debuffs** on one combatant.
6. **Stun** skips the holder's turn: the turn meter still drops by 100 and durations still go down.
7. **Decrease Turn Meter** counts as a debuff effect, so it can be resisted.
8. **Effects interact** (§5.5). Each interaction is written down and tested.

At turn start resolve Continuous Heal, then Poison, then Nerissa's passive if she survives. Stun prevents actions but does not suppress her passive. Block Passive Skills does. Lowest HP percentage ties for Nerissa and Shield of Endura use ascending slot order (#146, #148).

### 5.2 Does a debuff land?
Checked in this order:
1. **Weak Hit?** A Weak Hit cancels all of that attack's debuffs (§1.3).
2. **The skill's placement chance**, for example "75% chance to place Decrease DEF".
3. **Immunity or blocking effects**, for example Block Debuffs.
4. **Resist roll: resist chance = target's RES − attacker's ACC, in percent, from 0% to 85%.**
5. **Apply** the debuff.

**Guaranteed effects** skip step 4: some skills say their effect can't be resisted.

| Attacker ACC | Target RES | Chance the target resists |
|---|---|---|
| 0 | 30 (base) | 30% |
| 50 | 30 | 0% |
| 0 | 150 | 85% (never more) |

The **85%** cap lives in the settings asset.

### 5.3 The v0.0.1 set

| Buffs | Debuffs |
|---|---|
| Increase ATK (25% / 50%) | Decrease DEF (30% / 60%) |
| Increase DEF (30% / 60%) | Decrease SPD (15% / 30%) |
| Increase SPD (15% / 30%) | Poison (2.5% / 5% of max HP at the start of the holder's turn; ignores DEF; up to 10 stacks) |
| Continuous Heal (7.5% / 15% of max HP at the start of the holder's turn) | Stun |
| | Heal Reduction (50% / 100%; 100% means no healing at all) |

**Approved additions, implemented in Stage A (#133).** Shield absorbs damage before HP, including Poison. Provoke forces a basic attack against the provoking enemy. Decrease ATK reduces base ATK by 25% or 50%. Remove Debuffs is an instant skill step that clears negative effects.

**Interaction order (#172).** Compare a new Shield with remaining absorption. Keep the stronger one. Equal strength keeps the longer duration. The newest successful Provoke replaces the previous one and ends on caster defeat. A full cleanse removes every removable debuff. Apply Strengthen before splitting 25% of protected direct damage to Il-Mec. Each recipient's Shield absorbs their own share. Never mitigate the transferred share again. Round after Strengthen and again for the redirected share, with halves up. Subtract that whole share from the reduced total (#175).

Plus the turn meter effects **Increase Turn Meter** and **Decrease Turn Meter** (§4.5).

⚠️ **Poison against bosses:** Poison deals a percentage of max HP, so it's very strong against bosses with huge HP. The boss design must handle this (for example a lower percentage against bosses). **[TBD]** with the enemy designs.

**Il-Mec additions (#144).** Shield of Endura applies Strengthen 25%. Imperial Judgement reduces ACC. Allegiance Unbroken grants Ally Protection and gains personal DEF stacks. Block Passive Skills suppresses activation if present. Its inclusion as a castable debuff and Counterattack are outside the approved starting abilities. See [Champions](CHAMPIONS.md) (#145–148) and decision #172. Strengthen reduces damage before Shield absorption. Ally Protection redirects 25% of subsequent direct damage after the triggering hit. Count one DEF stack per enemy attack skill hitting another ally, regardless of hit or target count. Retain stacks across waves.

### 5.4 Long-term library
The full list of effects the game can draw from. Only the **v0.0.1** rows are built first. "Needs a system first" means the effect depends on a system that doesn't exist yet (Evade and targeting rules, revival, masteries).

**Buffs: stat increases**

| Buff | Effect | Version |
|---|---|---|
| Increase ATK | +25% or +50% ATK | **v0.0.1** |
| Increase DEF | +30% or +60% DEF | **v0.0.1** |
| Increase SPD | +15% or +30% SPD | **v0.0.1** |
| Increase C. RATE | +15% or +30% Critical Rate | Later |
| Increase C. DMG | +15% or +30% Critical Damage | Later |
| Increase ACC | +25% or +50% Accuracy | Later |
| Increase RES | +25% or +50% Resistance | Later |

**Buffs: defensive**

| Buff | Effect | Version |
|---|---|---|
| Strengthen | Reduces incoming damage by 15% or 25% | **v0.0.1** (#144) |
| Shield | Absorbs incoming damage before HP | **v0.0.1** |
| Block Damage | Prevents damage | Later |
| Unkillable | Prevents HP dropping below 1 | Later |
| Ally Protection | Transfers some direct damage to the protector | **v0.0.1** (#144) |
| Reflect Damage | Reflects 15% or 30% of incoming damage | Later |
| Stone Skin | Provides protection, additional HP and debuff immunity | Later |
| Bone Armor | Blocks damage from individual hits | Later |
| Life Barrier | Provides additional HP beyond maximum HP | Later |
| Magma Shield | Absorbs damage and reflects equivalent damage to attackers | Later |

**Buffs: healing and survival**

| Buff | Effect | Version |
|---|---|---|
| Continuous Heal | Restores 7.5% or 15% MAX HP at the start of the turn | **v0.0.1** |
| Revive On Death | Automatically revives the champion upon death | Later, needs a system first (revival) |
| Veil | Makes the champion harder to target and reduces AoE damage | Later, needs a system first (targeting) |
| Perfect Veil | Stronger Veil with 15% AoE damage reduction | Later, needs a system first (targeting) |

**Buffs: other**

| Buff | Effect | Version |
|---|---|---|
| Counterattack | Attacks back when attacked | Later |
| Increase Turn Meter | Immediately fills Turn Meter | **v0.0.1** |
| Block Debuffs | Prevents most incoming debuffs | Later |
| Taunt | Forces enemies to target the champion | Later |
| Fervor | +10% damage dealt and 10% less damage received | Later |
| Keen Sight | Ignores enemy Evade and redirection effects | Later, needs a system first (Evade) |
| Shatter | Increases Ignore DEF by 7.5% or 15% | Later |
| Lightning Orb | Protects other buffs and can trigger bonus damage | Later |
| Immutable | Blocks attempts to increase skill cooldowns | Later |

**Debuffs: stat reductions**

| Debuff | Effect | Version |
|---|---|---|
| Decrease ATK | −25% or −50% ATK | **v0.0.1** |
| Decrease DEF | −30% or −60% DEF | **v0.0.1** |
| Decrease SPD | −15% or −30% SPD | **v0.0.1** |
| Decrease ACC | −25% or −50% Accuracy | **v0.0.1** (#144) |
| Decrease C. RATE | −15% or −30% Critical Rate | Later |
| Decrease C. DMG | −15% or −25% Critical Damage | Later |
| Decrease RES | −25% or −50% Resistance | Later |
| Weaken | Increases damage received by 15% or 25% | Later |
| Enfeeble | Causes attacks to land only weak hits, unless overridden by a skill. **[TBD]:** clashes with our Weak Hit, which cancels debuffs (open question #64) | Later |

**Debuffs: damage over time**

| Debuff | Effect | Version |
|---|---|---|
| Poison | Deals 2.5% or 5% of target MAX HP at start of turn | **v0.0.1** |
| HP Burn | Deals 3% of each affected champion's MAX HP at start of turn | Later |
| Bomb | Explodes when its countdown expires, dealing damage that ignores DEF | Later |
| Poison Sensitivity | Increases Poison damage by 25% or 50% | Later |
| Necrosis | Deals 5% MAX HP damage per stack at start of turn | Later |
| Smite | Triggers a meteorite when the affected champion uses an active skill | Later |
| Hex | Causes additional damage when allies receive direct attacks | Later |
| Berserk | Increases damage dealt and received by 50% | Later |

**Debuffs: control**

| Debuff | Effect | Version |
|---|---|---|
| Stun | Prevents the champion from acting | **v0.0.1** |
| Freeze | Prevents action and reduces incoming damage by 25% | Later |
| Sleep | Prevents action; active damage can wake the champion | Later |
| Provoke | Forces the champion to attack the provoking enemy using their default skill | **v0.0.1** |
| Fear | 50% chance of losing the attempted turn | Later |
| True Fear | 50% chance of losing the attempted turn and placing the attempted skill on cooldown | Later |
| Petrification | Removes buffs and prevents the next turn | Later |
| Sheep | Replaces normal skills with the Sheep skill | Later |
| Duel | Restricts the target's attacks against the producer to its default skill | Later |
| Fatigue | Causes Sleep after using an active skill | Later |

**Debuffs: skill restrictions**

| Debuff | Effect | Version |
|---|---|---|
| Block Active Skills | Prevents use of active skills other than the default skill | Later |
| Block Passive Skills | Prevents passive skills from activating, except unblockable ones | Later |
| Block Buffs | Prevents buffs from being applied | Later |
| Block Revive | Prevents revival | Later, needs a system first (revival) |
| Seal | Blocks effects from gear sets and masteries, with specified exceptions | Later, needs a system first (masteries) |
| Nullify | Prevents a range of skill activations, instant effects and other combat mechanics | Later |
| Obscure | Prevents active skills from successfully damaging or applying effects to enemies | Later |

**Debuffs: healing and turn meter**

| Debuff | Effect | Version |
|---|---|---|
| Heal Reduction | Reduces healing received by 50% or 100% | **v0.0.1** |
| Decrease Turn Meter | Immediately removes Turn Meter | **v0.0.1** |
| Ensnare | Reduces incoming Turn Meter increases by 50% or 100% | Later |
| Entangle | Removes buffs, prevents allied positive effects and stops passive Turn Meter gain | Later |
| Siphon | Steals 5% increments of the target's stats, up to 50% | Later |

**Debuffs: special damage**

| Debuff | Effect | Version |
|---|---|---|
| Leech | Allies attacking the target recover 18% of damage inflicted | Later |
| Pain Link | Shares damage received by the producer with the affected champion | Later |
| Deathbrand | Applies Block Revive when the target dies | Later, needs a system first (revival) |

**Left out on purpose:** RAID's boss-specific effects (Ironbrand, Dazed, Decapitated, Digesting, Mark of the Hydra, Hunter's Gaze) and Master Seal (needs a Blessings system this game doesn't have). Our bosses get their own mechanics in the enemy designs.

**Overlaps to settle when these are reached:** Shield / Life Barrier, Block Damage / Bone Armor, Reflect Damage / Magma Shield. Keep one of each pair unless the second adds something different.

### 5.5 Interactions

| Interaction | Result |
|---|---|
| Block Debuffs + Stun | Stun is prevented |
| Block Buffs + Increase ATK | Increase ATK is prevented |
| Shield + Poison | Poison damage hits Shield first |
| Unkillable + Bomb | Bomb damage cannot kill the champion while Unkillable applies |
| Poison Sensitivity + Poison | Poison damage increases |
| Leech + Attack | Attacking champion recovers HP |
| Stone Skin + Decrease DEF | Decrease DEF is prevented |
| Sleep + Direct attack | Sleep is removed by active damage, subject to placement-turn exception |

New interactions are added here as effects are built.

---

## 6. Cooldowns *(decided, 2026-12-13, #122)*

A cooldown is how many of a champion's **own turns** must pass before a skill can be used again.

1. **Using a skill sets its cooldown** (for example 3).
2. **Cooldowns go down by 1 at the start of the champion's own turn.** Other combatants' turns don't count.
3. **At 0 the skill is ready**, and can be used on that same turn.
4. So a **3-turn cooldown means the skill can be used every 3rd turn**: used on turn 1, ready again on turn 4.

| Event | Cooldown |
|---|---|
| Skill used | 3 |
| Champion's next turn | 2 |
| Following turn | 1 |
| Third turn after | 0: ready, can be used now |

- **All skills are ready at the start of a battle.** Between waves, cooldowns carry over *(decided for v0.0.1)*.
- **Paused under Stun, Freeze and Sleep:** cooldowns don't go down during a lost turn. Buff and debuff durations still go down normally (§5.1).
- **Later effects:** Block Active Skills (cooldowns still go down normally), Counterattack (not a turn, so cooldowns don't go down), Extra Turn (a full turn, so cooldowns go down).

## 7. Targeting *(decided, 2026-12-13, #122)*

| Target type | What it means |
|---|---|
| **Single enemy** | One living enemy, chosen by the player (or the AI) |
| **All enemies** | Every living enemy |
| **Single ally** | One living teammate, chosen by the player; **can be the user**, unless the skill says otherwise |
| **All allies** | Every living teammate |
| **Self** | Only the user |
| **Random enemy** | One living enemy, picked by the game |
| **Random ally** | One living teammate, picked by the game |

- **Defeated combatants can't be targeted** by attacks, heals or buffs. **Revive skills** are the exception, and they come later (revival needs a system first, §5.4). **v0.0.1 has no revive skills.**
- **Crowd control isn't defeat:** a stunned, frozen or sleeping combatant is alive and can be hit by single-target and area attacks.
- **Random picks** use the battle's repeatable random source.
- Provoke overrides normal targeting in v0.0.1. Taunt comes later.

## 8. Enemy AI *(decided, 2026-12-13, #122)*

Each enemy (and the boss) has its **own ordered list of rules**, set in its data. On its turn, the AI goes down the list and uses **the first skill that is ready and whose condition is true**. If none fits, it uses its **basic attack**. A skill on cooldown is never chosen.

| Condition | Target choice |
|---|---|
| Always | Lowest HP enemy |
| An ally's HP is below X% | Highest HP enemy |
| 2 or more enemies alive (for area attacks) | Random enemy |
| A buff isn't active on itself / its allies | Lowest HP ally |
| *(later)* An ally is defeated (for revives) | Self |

*Example, a healer enemy:* 1) heal if an ally is below 50% HP → lowest HP ally; 2) buff if Increase DEF isn't active → all allies; 3) basic attack → lowest HP enemy.

- New conditions or target choices are added only when an enemy design needs them.
- [The Drowned Legion](ENEMIES.md) defines individual priorities. Elite is a rank applicable to any of the three non-boss archetypes (#149).
- **Later (v0.0.3):** the player can set **skill priorities for their own champions in auto-battle** (prefer one skill, never use another), using the same rule system. Priorities never override availability: a skill must still be ready.

### 8.1 Enemy behavior profiles *(decided, #135)*

| Enemy type | Preferred behaviour |
|---|---|
| Melee / Attack | Deals high damage and targets vulnerable or low-HP champions. |
| Ranged / Support | Uses buffs, debuffs, healing or crowd control to disrupt your team. |
| Defensive / Tank | Protects allies, absorbs damage and makes the enemy team harder to kill. |
| Elite | Uses stronger abilities, controls dangerous champions and supports other enemies. |
| Boss | Uses recognizable attack patterns, special abilities and unique mechanics. |

### 8.2 Boss configuration *(decided, #137)*

Configure each boss independently. Default direction is immunity to Stun and Provoke, normal Decrease SPD and Decrease DEF, reduced Poison damage and Turn Meter reduction, and encounter-specific Heal Reduction. Set the actual reductions and exceptions during boss design. Orvath’s first configuration and rotation are in [Enemies](ENEMIES.md).
