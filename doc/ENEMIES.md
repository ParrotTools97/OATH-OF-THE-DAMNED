# Oath of the Damned — Enemies and encounters

> **Purpose** — Define enemy identities, stats, skills, decision rules and wave composition for repeatable combat tests.

Phase 3 recommendations #89–99 approved for preliminary simulation (decisions #149–159). Values are design inputs. The Unity Endura simulation uses these editable prototype values (#177). Phase 4 boss approved for testing (#160–171).

## The Drowned Legion

When Endura drowned, the Oblivion Rift swallowed its remnants. A corrupted First One tried to preserve the civilization with unstable Khaeroth energy. The kingdom's final hours keep repeating. Il-Mec may face soldiers who once obeyed his orders.

The family shares a Humanoid skeleton, models and animations. Vary equipment and materials with corroded medieval armor, waterlogged cloth, barnacles, broken imperial heraldry, damaged royal symbols and pale blue-green energy. Rank changes presentation and behavior. Elite can modify any of the three archetypes.

## Combat profiles

| Enemy | Archetype | Rank | Affinity | HP | ATK | DEF | SPD | C. RATE | C. DMG | RES | ACC | Ignore DEF |
|---|---|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Legionary | Melee / Attack | Normal | Might | 8,500 | 1,150 | 650 | 101 | 15% | 50% | 20 | 10 | 0% |
| Cantor | Ranged / Support | Normal | Arcane | 7,500 | 900 | 550 | 106 | 15% | 50% | 30 | 40 | 0% |
| Warden | Defensive / Tank | Normal | Primal | 12,000 | 650 | 1,100 | 88 | 10% | 50% | 40 | 30 | 0% |
| Centurion | Defensive / Tank | Elite | Primal | 17,000 | 850 | 1,250 | 96 | 15% | 50% | 60 | 50 | 0% |

Use [Combat Mechanics](COMBAT_MECHANICS.md) for availability, targeting and placement checks. Affinity modifiers are off in v0.0.1. Provoke forces A1 against the provoker before normal priorities. Otherwise take the first eligible ready action below. CD counts the user's turns.

### Drowned Legionary — enemy_drowned_legionary

A former imperial soldier in corroded plate who sees the living as enemies of the Empire.

- **A1 Rusted Strike** hits one enemy for 2.7× ATK.
- **A2 Merciless Advance** hits one enemy for 3.8× ATK with 30% more damage below 50% target HP. CD 3.
- **Priority** — Use A2 on the lowest HP percentage enemy below 50%. Otherwise use A1 on the lowest HP percentage enemy.
- **Counterplay** — Heal out of execution range, reduce ATK or draw the attack with Provoke.

### Drowned Cantor — enemy_drowned_cantor

An imperial priest still singing Endura's final prayers. Keeps the patrol alive while disrupting recovery.

- **A1 Drowning Whisper** hits one enemy for 2× ATK with a 40% chance of Decrease ATK 25% for 2 turns.
- **A2 Hymn of the Lost** heals all living allies for 15% of each recipient's MAX HP. CD 4.
- **A3 Saltwater Curse** hits all enemies for 1.6× ATK with a 60% chance of Heal Reduction 50% for 2 turns. CD 4.
- **Priority** — A2 if any living ally is below 50% HP, then A3 against at least two living opponents, then A1 against the highest ATK enemy.
- **Counterplay** — Focus the Cantor, cleanse Heal Reduction, delay its turn or Provoke it.

### Drowned Warden — enemy_drowned_warden

A heavily armored royal guardian still defending the soldiers of Endura.

- **A1 Sunken Bash** hits one enemy for 2.2× DEF.
- **A2 Wall of Endura** grants all allies Increase DEF 30% for 2 turns. CD 4.
- **A3 Guardian's Challenge** hits one enemy for 2.5× DEF with a 75% chance of Provoke for 1 turn. CD 3.
- **Priority** — A2 while at least two allies including self live and the team lacks Increase DEF, then A3 on the highest ATK enemy, then A1 on the lowest HP percentage enemy.
- **Counterplay** — Defeat its allies before protection, apply Decrease DEF or cleanse Provoke.

### Drowned Centurion — enemy_drowned_centurion

An elite Warden who might remember Il-Mec. Distinguish the officer with a larger silhouette, crested helm, damaged royal cape, ornate plate and stronger glow.

- **A1 Commander's Bash** hits one enemy for 2.5× DEF with a 30% chance of Decrease SPD 15% for 2 turns.
- **A2 Imperial Formation** grants each ally Increase DEF 30% and a Shield worth 10% of the Centurion's MAX HP (1,700 each), both for 2 turns. CD 4.
- **A3 Commanding Presence** hits all enemies for 1.8× DEF with a 50% chance of Provoke for 1 turn. CD 4.
- **Passive Final Command** grants all living allies Strengthen 15% for 2 turns the first time the Centurion falls below 40% HP. Once per encounter.
- **Priority** — A2 if another ally lives and any living team member including self lacks Increase DEF or Shield (#173), then A3 against multiple living enemies, then A1 on the highest SPD enemy.
- **Counterplay** — Focus other soldiers first or time the threshold crossing to avoid wasting burst damage during Strengthen.

## Dungeon order

| Wave | Slots in order | Total combatant turns targeted |
|---|---|---:|
| 1 · The Fallen Patrol | Legionary, Legionary | 12–20 |
| 2 · The Sunken Chapel | Legionary, Cantor, Warden | 18–30 |
| 3 · The Imperial Guard | Centurion, Legionary, Cantor, Legionary | 20–35 |
| Boss | Orvath alone | 30–55 |

Target 80–140 turns for the run, counting both sides. Carry HP, cooldowns and Il-Mec's DEF stacks forward. Trigger battle-start passives once per run. See [Champions](CHAMPIONS.md) and [Version Plan](VERSION_PLAN.md).

## Orvath, Keeper of the Last Bell (#160–171)

A solo Void Major First One in Endura’s submerged throne hall. See [Story Bible](STORY_BIBLE.md) §7. His fractured crown, marine-encrusted ceremonial plate, floating robes and suspended cracked bronze bell frame pale turquoise energy, tarnished gold and spectral white eyes. Water escapes through the armor. Deepen the cracks and glow on the same model in phase two.

| HP | ATK | DEF | SPD | C. RATE | C. DMG | RES | ACC | Ignore DEF |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 70,000 | 1,800 | 1,100 | 95 | 15% | 50% | 50 | 40 | 0% |

Repeat these four boss turns in order without summons.

1. **Undertow (A1)** hits the lowest HP percentage enemy for 3.2× ATK. 40% chance of Decrease SPD 15% for 2 turns. No cooldown.
2. **Lament of the Drowned (A2)** hits all enemies for 2.2× ATK. Each faces a 60% chance of Heal Reduction 50% for 2 turns. CD 4.
3. **The Last Bell (A3)** grants a 6,500 HP Shield and deals no damage. CD 4. Warn the player immediately. “The Last Bell is charging. Destroy the Shield or prepare your defenses.”
4. **The Final Toll** automatically hits everyone on the next boss turn. Use 1.5× ATK if the Shield broke or 4.5× if any remains. Cannot crit. Clear any remaining Shield after resolution.

**A Kingdom Must Endure** triggers once strictly below 35,000 HP. Gain 10% ATK (1,980) and increase future Shields to 8,500. Preserve the current Shield, cooldowns and rotation. No bonus turn.

Immune to Stun and Provoke. Halve Poison damage and incoming Turn Meter reductions. Resolve Decrease ATK, DEF, SPD, ACC and Heal Reduction normally, including resistance where applicable. Orvath has no heal.

**Counterplay** — Elyra can lower DEF and accelerate allies. Vaelric can reserve Final Debt for the Shield. Il-Mec can reduce ATK or time Shield of Endura for the Toll. Nerissa can cleanse healing disruption and sustain the party. Test both breaking and enduring the Shield without requiring a specific champion.

**Measurement** — Target approximately 6–11 boss turns and 1–3 Tolls within 30–55 combatant turns. Report results for both strategies. Reuse threshold triggers, ordered rotation, charge and warning, conditional resolution and configurable resistances.

## Reusable encounter records

For each enemy record ID, origin, silhouette, archetype, rank, affinity, all nine stats, skills with targets and timing, ordered conditions, fallback and counters. For a boss also record the test of player skill, warning, response window, phase triggers, resolution, reset, immunities, reductions and alternative counters. Verify thresholds, targeting and encounter length across seeds before treating numbers as balanced.
