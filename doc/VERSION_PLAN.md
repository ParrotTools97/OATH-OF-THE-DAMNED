# Oath of the Damned — Version Plan

> **Purpose of this document:** **what gets built, and when.** It splits the game into small versions. Each version has a goal, a scope (what's in and what's out) and a "Done when" checklist to tick off while building. The current version is planned in detail, and future versions are a rough roadmap. It answers "what am I working on right now?". How the systems work is in [GAME_SYSTEMS.md](GAME_SYSTEMS.md).

> **Last updated:** 2026-12-14
> **Current version in progress:** v0.0.1
> **Related:** [Game Concept Document](GAME_CONCEPT_DOCUMENT.md) · [Game Systems](GAME_SYSTEMS.md) · [Open Questions](OPEN_QUESTIONS.md)

---

## How this document works

- Each version has a **goal**, a **scope** (what's in and what's out) and a **"Done when"** checklist.
- A version is finished only when everything in its "Done when" checklist is true.
- Only the **current version** is planned in detail. Future versions are a rough roadmap and will change.
- Ideas that come up while working on a version go into **Later** at the bottom, not into the current version.

---

## v0.0.1 — Combat Prototype *(in progress)*

### Goal
Prove the core works: a team of 4 heroes fights through a dungeon in turn-based combat and beats a boss. If this is fun, everything else gets built on top of it.

### Scope

| Feature | Scope in v0.0.1 |
|---|---|
| **Playable heroes** | 4, one per role: Attack, Defense, Support, HP/Healer |
| **Abilities** | 4 per hero: 1 basic attack, 2 active skills with cooldowns, 1 passive |
| **Hero stats** | Fixed at **level 60, 1★**, no leveling *(decided, #112)* |
| **Enemy types** | [Drowned Legion](ENEMIES.md) — three archetypes plus an elite Warden variant (#149–159). |
| **Boss** | 1, with its own abilities. It's the dungeon's final fight. |
| **Combat** | Turn-based: Speed and turn meter, targeting, damage, cooldowns, a few buffs and debuffs, win and lose conditions |
| **Equipment** | Basic: 3 slots (weapon, armor, accessory) with fixed stats. **12 items, 4 per slot** ([Systems](GAME_SYSTEMS.md) §5.1). All equipment is available from the start. No random substats or sets. |
| **Dungeon** | 1: 3 waves of enemies, then the boss. HP, cooldowns and Il-Mec's DEF stacks carry over between waves. |
| **Saving** | None: every run starts fresh |

### Not in v0.0.1
Leveling, equipment drops, saving, affinities, summoning, shards, story and campaign, factions, gear sets and substats, tower, raids, arena, auto-battle.

### Pre-visual development order *(decided, #133–140)*

1. Review the text battle (complete).
2. Design four champions and their 16 abilities (preliminary designs approved, #141–144).
3. Enemy roster and wave order approved for simulation (#149–159).
4. Orvath and his encounter rules approved for simulation (#160–171).
5. Unity simulation complete. Reset meters and temporary effects between waves (#174). Preserve defeats. Aim for a strategic introduction (#176).
6. Stage B opened (#178). Begin with [art direction](ART_DIRECTION.md) for Il-Mec and the Drowned Legionary.

Preliminary targets count individual combatant turns. Normal wave 12–20, difficult wave 18–30, elite wave 20–35, boss 30–55. Aim for 80–140 overall. These are tuning targets, not turn limits. Carry HP, cooldowns and Il-Mec's DEF stacks across waves.

### Stage B.1 — playable preview

Il-Mec and the Drowned Legionary fight a single duel in `BattlePreview`. It supports manual skill choice, enemy AI, animated hits, status feedback, both outcomes and replay. The separate character previews remain available. See [preview setup](../Game/PREVIEW_ASSETS.md).

### Stage B.2 — environment first (#183–185)

- [x] Isolate Hydra assets, inspect geometry and check the first round with eight temporary silhouettes.
- [x] Refine URP surfaces, water, fog and lighting. Keep the environment study character-free.
- [ ] Implement automatic camera transitions. Test Il-Mec and one Legionary before expanding to the four-champion party.

### Hydra prototype encounters (#187–189, planned)

1. Four identical Drowned Legionaries.
2. Two stronger Legionaries and two additional enemies supplied by the Game Director. Their values remain open.
3. One temporary enlarged Legionary with stronger stats, unique abilities and distinctive VFX. The Game Director will supply a boss sprite and model.

Surviving champions run between areas with the camera following automatically. This prototype leaves the original three-wave dungeon and boss simulation intact.

### Done when
The checklist below covers the full v0.0.1 dungeon. The two-character preview demonstrates only part of that experience.
- [ ] The game starts, and the player can open an equipment screen.
- [ ] The player can equip and unequip items on all 4 heroes, and their stats change to match.
- [ ] The player can enter the dungeon and fight 3 waves, then the boss.
- [x] Turn order follows Speed and the turn meter.
- [ ] All 16 hero abilities work as described, including cooldowns and passives.
- [x] All 3 enemy types and the boss use their own abilities.
- [ ] Buffs and debuffs apply, show on screen and expire.
- [ ] Winning shows a victory screen. Losing all heroes shows a defeat screen.

### Preliminary design inputs
*These are editable prototype values (#177). The Unity simulation is separate from the playable visual milestone.*
- [x] [Four champions and 16 preliminary abilities](CHAMPIONS.md) approved for simulation (#141–144). Questions #85–88 resolved (#145–148). Interaction rules approved (#172).
- [x] Three preliminary enemy archetypes, elite variant and waves (#149–159).
- [x] First boss stats, abilities and mechanics (#160–171).
- [x] The list of buffs and debuffs in v0.0.1 *(decided, #111)*
- [x] The damage formula *(decided, #108)*
- [x] Base stats *(decided, #109)*
- [x] The equipment items *(decided, #112)*
- [x] The turn meter rules *(decided, #110)*

---

## Roadmap (rough, will change)

*The roadmap was approved on 2026-12-12. Future versions may still be adjusted, each change with your approval.*

| Version | Main goal | Possible content |
|---|---|---|
| **v0.0.2** | Progression | Hero leveling, equipment drops from the dungeon, saving and loading |
| **v0.0.3** | Combat depth | Affinities, more buffs and debuffs, gear sets and substats, **auto-battle** *(decided)*, with player skill priorities *(decided, #122)* |
| **v0.0.4** | Collecting | Summoning with the pity counter, duplicates, shards, a larger roster, choosing a team |
| **v0.1.0** | Story begins | The first campaign chapter, story recruits, the first faction |
| … | *(more versions, planned later)* | |
| **v1.0** | **First complete game** *(decided)* | **4 factions, about 20 champions** *(decided)*: a full campaign with one ending, dungeons, and polish at the target quality |
| v1.x and later | Expansion | The other 12 factions, more champions, tower, raids, arena |

---

## Later (idea parking lot)
*Ideas that aren't planned for a version yet.*

- Battle speed-up *(auto-battle is now planned for v0.0.3)*
- Tower, boss raids, arena against AI teams
- Masteries
- Ascension (star upgrades)
- Awakening (details decided later)
- **Side quests** *(Game Director's idea, saved for later)*
- **Faction quests** *(Game Director's idea, saved for later)*
- **Faction challenges** *(Game Director's idea, saved for later)*
- **Achievements** *(Game Director's idea, saved for later)*
- **Oath Game Editor** (#186). Future Unity Editor window for editing, validating, applying and undoing balance changes, with a way to test a battle.
- **A samurai / Asian mythology faction** *(Game Director's idea, for the future)*
