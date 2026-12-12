# Oath of the Damned — Combat Mechanics

> **Purpose of this document:** **the exact rules and math of combat.** [GAME_SYSTEMS.md](GAME_SYSTEMS.md) says *what* each system is. This document says *precisely how it calculates*: affinity effects, and later the damage formula, critical hits, the turn meter, and buff and debuff chances. Code is written from this document, so every rule here must be clear enough to program.

> **Last updated:** 2026-12-12
> **Markers:** *(decided)* = accepted · **[PROPOSAL]** = suggested, not accepted yet · **[TBD]** = open (see [OPEN_QUESTIONS.md](OPEN_QUESTIONS.md))
> **Related:** [Game Systems](GAME_SYSTEMS.md) · [Story Bible](STORY_BIBLE.md) §3.2 (the lore behind affinities) · [Version Plan](VERSION_PLAN.md)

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
2. Otherwise, the attacker's **Accuracy** is checked against the target's **Resistance** to decide whether each debuff lands. **[TBD]:** the exact ACC vs. RES formula (§5).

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
The full damage formula isn't decided yet (it's a 🔴 open question for v0.0.1). Affinity fits in as **one step**:

```
1. Base damage      = from the skill and the attacker's stats   [TBD: formula]
2. Defense          = reduced by the defender's Defense          [TBD: formula]
3. Affinity         = × 1.00 (Strong, Neutral, Void) / × 0.80 (Weak)
4. Critical roll    = critical rate (+15% if Strong, −15% if Weak)
                      → if critical: × (1 + C. DMG), skip step 5
5. Strong/Weak roll = only if NOT critical:
                      if Strong: 30% chance → × 1.30 (Strong Hit)
                      if Weak: 35% chance → × 0.70 (Weak Hit), and its debuffs are cancelled
6. Final damage     = rounded, minimum 1
7. Debuffs          = if not a Weak Hit: ACC vs. RES check for each debuff   [TBD: formula]
```

In v0.0.1 step 3 simply uses × 1.00 for everyone, so affinities can be switched on in v0.0.3 without rewriting combat.

### 1.7 How the player sees it (UI) (decided)
- **Affinity icon** on every champion and enemy portrait (one icon and color per affinity).
- **Arrow when targeting:** a **green ▲** over enemies you're strong against, a **red ▼** over enemies you're weak against.
- **Damage text:** "**Strong Hit**" for a Strong Hit, "**Weak Hit**" for a Weak Hit.
- **Before a battle:** the stage screen shows the enemy affinities, so the player can pick counters.

### 1.8 Effect on game design (decided)
- **It supports pillar 1 (team building).** Dungeons and bosses with **one main affinity** push the player to build a diverse roster and keep more than one team.
- **Content can be designed around it:** for example a Primal boss that rewards Arcane teams, or a dungeon whose enemy affinity changes by day or floor **[TBD]**.
- **Enemies follow the same rules** as the player's champions.

### 1.9 How it will be built (for later) (decided)
- The matchup table (1.2) becomes **one data asset** in Unity: a 4×4 grid of Strong/Neutral/Weak.
- The numbers (+15%, 30%, +30%, −20%, 35%, −30%…) live in **one settings asset**, so tuning never needs code changes.
- Each champion's data has one **Affinity** field.

---

## 2. Damage Formula
**[TBD]**: 🔴 needed for v0.0.1.

## 3. Critical Hits
**[TBD]**: base critical rate and critical damage values.

## 4. Turn Meter
**[TBD]**: how Speed fills the meter, and which effects change it.

## 5. Buffs and Debuffs
**[TBD]**: the list, durations, and how Accuracy and Resistance decide whether a debuff lands.
