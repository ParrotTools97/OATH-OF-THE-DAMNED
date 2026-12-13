# Oath of the Damned — Version Plan

> **Purpose of this document:** **what gets built, and when.** It splits the game into small versions. Each version has a goal, a scope (what's in and what's out) and a "Done when" checklist to tick off while building. The current version is planned in detail, and future versions are a rough roadmap. It answers "what am I working on right now?". How the systems work is in [GAME_SYSTEMS.md](GAME_SYSTEMS.md).

> **Last updated:** 2026-12-12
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
| **Enemy types** | 3: a basic melee enemy, a ranged or magic enemy, and a tougher elite |
| **Boss** | 1, with its own abilities. It's the dungeon's final fight. |
| **Combat** | Turn-based: Speed and turn meter, targeting, damage, cooldowns, a few buffs and debuffs, win and lose conditions |
| **Equipment** | Basic: 3 slots (weapon, armor, accessory) with fixed stats. **12 items, 4 per slot** ([Systems](GAME_SYSTEMS.md) §5.1). All equipment is available from the start. No random substats or sets. |
| **Dungeon** | 1: 3 waves of enemies, then the boss. HP and cooldowns carry over between waves. |
| **Saving** | None: every run starts fresh |

### Not in v0.0.1
Leveling, equipment drops, saving, affinities, summoning, shards, story and campaign, factions, gear sets and substats, tower, raids, arena, auto-battle.

### Done when
- [ ] The game starts, and the player can open an equipment screen.
- [ ] The player can equip and unequip items on all 4 heroes, and their stats change to match.
- [ ] The player can enter the dungeon and fight 3 waves, then the boss.
- [ ] Turn order follows Speed and the turn meter.
- [ ] All 16 hero abilities work as described, including cooldowns and passives.
- [ ] All 3 enemy types and the boss use their own abilities.
- [ ] Buffs and debuffs apply, show on screen and expire.
- [ ] Winning shows a victory screen. Losing all heroes shows a defeat screen.

### Still to define (before building)
*These are also the 🔴 items in [OPEN_QUESTIONS.md](OPEN_QUESTIONS.md).*
- [ ] The 4 heroes: names, looks and the design of all 16 abilities
- [ ] The 3 enemy types and the boss: stats and abilities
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
- **A samurai / Asian mythology faction** *(Game Director's idea, for the future)*
