# Oath of the Damned — Technical Architecture

> **Purpose of this document:** **how the game's code will be organized, before any of it is written.** It defines the technical choices, the layers, the main systems, the data each one keeps, how they talk to each other, where files go, how things are tested and saved, and what gets built first. Every coding session follows it, so the game is built the same way every time (risk C). It describes **structure only**: the game's rules and numbers live in [GAME_SYSTEMS.md](GAME_SYSTEMS.md) and [COMBAT_MECHANICS.md](COMBAT_MECHANICS.md).

> **Last updated:** 2026-12-14
> **Status:** **approved as a whole by the Game Director** *(decided, #121, #124)*. Every section is decided. This ticks the second box of the Mode 4 checklist ([CLAUDE.md](../CLAUDE.md) §10). Changes to its structure need the Game Director's approval.
> **Owner:** Data & Save Systems Engineer, with the Combat Systems Programmer for §5 ([agents/](../agents/README.md)).
> **Markers:** *(decided)* = approved by the Game Director · **[PROPOSAL]** = Claude's suggestion, **not approved** · **[TBD]** = open (see [OPEN_QUESTIONS.md](OPEN_QUESTIONS.md))
> **Related:** [Risks](RISKS_AND_CHALLENGES.md) §C · [Combat Mechanics](COMBAT_MECHANICS.md) · [Game Systems](GAME_SYSTEMS.md) · [Version Plan](VERSION_PLAN.md)

> Stage B is open (#178). This document describes the planned architecture. Check PROJECT_STATUS.md for implementation progress.

---

## 0. How to read this: a small glossary

| Word | What it means here |
|---|---|
| **Unity** | The program the game is built in. It shows 3D scenes, plays animations and runs the code. |
| **C#** | The programming language Unity uses. |
| **Class** | A piece of code that describes one kind of thing, for example "a combatant" or "the damage calculator". |
| **ScriptableObject** | A **data file** inside Unity, filled in like a form in the Unity window. Example: one file per champion, with its name, role, affinity and stats. No code is needed to make a new one. |
| **Scene** | One "screen" or place of the game in Unity, for example the battle scene. |
| **Prefab** | A ready-made object (a 3D model with its animations and effects) that can be placed in a scene many times. |
| **Event** | A message one system announces, like "a champion took damage". Other systems can listen and react. The one announcing doesn't need to know who's listening. |
| **Runtime state** | What's true *right now* in the game: current HP, turn meter, active buffs. It changes all the time and disappears when the battle ends. |
| **Save data** | What the game remembers between play sessions, written to a file. |
| **Test** | A small piece of code that checks a rule automatically, for example "1,000 DEF lets 58.6% of the damage through". |
| **Package** | An add-on for Unity, installed from inside Unity. |

---

## 1. Technical choices *(decided, #121)*

| Area | Choice | Why |
|---|---|---|
| **Unity version** | **Unity 6, version 6000.7.0f1** *(#127; replaces 6 LTS from #121)*, free Personal licence | The newest installed Unity 6. Commit to Git before any later upgrade; Unity versions can go up but not back down. |
| **Rendering** | **URP** (Universal Render Pipeline) | Supported by most current asset packs; looks good and runs well. Asset packs must support URP (checked in phase 5). |
| **UI system** | **uGUI** (Canvas) | The most tutorials, examples and asset pack support. |
| **Input** | **Mouse first**, using Unity's **Input System** package | Keyboard shortcuts can be added later without changes. |
| **Audio** | **Unity's built-in audio** | Free and simple. |
| **Extra packages** | Only Unity's official ones: **TextMeshPro** (text), **Cinemachine** (camera moves), **Unity Test Framework** (tests), **Input System** | No paid or third-party tools to start with. Adding any other package needs the Game Director's approval. |
| **Save format** | **One JSON file** (readable text) with a version number | Easy to inspect and fix. The number of save slots is decided later. |
| **Version control** | **Git**, edited with **VS Code** *(decided earlier)* | Any step can be undone. |
| **Platform** | **Windows PC**, fully offline *(decided earlier)* | No servers, accounts or internet. |

---

## 2. The four layers *(decided, #124)*

```
 DATA              LOGIC                    PRESENTATION              SAVE
 (what exists)     (the rules)              (what you see and hear)   (what's remembered)

 Champion, skill,  Combat, turn meter,      3D models, animations,    Save file
 effect, item,  ─► damage, inventory,    ─► VFX, UI, sound,        ─► (JSON)
 enemy, stage,     roster                   camera
 balance settings  (plain C# classes)       (Unity scenes, prefabs)
                         │                           ▲
                         └──────── events ───────────┘
```

**The rules of the layers:**
1. **Data never changes during play.** A champion's data file says what the champion *is*. What happens to them in a battle (HP, buffs) lives in runtime state.
2. **Logic doesn't know the screen exists.** Combat calculates and then announces what happened as events. It never plays an animation or touches the UI. That's what lets the **battle simulator** run thousands of fights with no graphics, and lets tests check the rules automatically *(builds on decided risk B and C mitigations)*.
3. **Presentation only shows things.** It listens to events and plays animations, numbers, effects and sounds. It never calculates damage or decides who acts. When the player clicks a skill, it sends that choice to the logic and waits.
4. **Save only stores runtime state worth keeping** (roster, levels, stars, gear, progress), never data that's already in the data files *(decided, risk C2)*.
5. **Every number lives in data** *(decided, risk B1)*: in a data file or in the **Balance Settings** file. No tuning number is ever typed directly into code.

---

## 3. The systems *(decided, #124)*

Each system has one job. **No system edits another system's state directly** *(decided, risk C3)*: it asks through that system's public functions, or reacts to its events.

| System | Layer | Owns | Needs | Announces (events) | v0.0.1? |
|---|---|---|---|---|---|
| **Combat Core** | Logic | The battle: combatants' HP, turn meters, cooldowns, active effects; the turn loop; damage and debuff rules | Team and enemy setups, Balance Settings, a random number source | Battle started, turn started, skill used, damage dealt, heal, effect applied / resisted / expired, combatant defeated, wave cleared, battle won / lost | ✅ |
| **Battle Presentation** | Presentation | Models, animations, camera, VFX, damage numbers, HP bars, turn order bar, skill buttons | Combat Core events; prefabs | Player chose a skill and target | ✅ |
| **Enemy AI** | Logic | How enemies choose their skill and target | Combat Core state (read only) | — (returns a choice to Combat Core) | ✅ |
| **Roster** | Logic | The player's champions (level, stars, equipped gear) | Champion data | Roster changed | ✅ (fixed 4 heroes, level 60, 1★) |
| **Inventory & Gear** | Logic | The player's items; who wears what | Item data, Roster | Item equipped / unequipped | ✅ |
| **Stat Calculator** | Logic | Turns base stats + level + gear into displayed stats | Champion data, level curve, item data | — | ✅ |
| **Dungeon Flow** | Logic | Which waves a stage has, what carries over between waves, the result | Stage data, Combat Core | Wave started, stage won / lost | ✅ |
| **Scene Flow** | Presentation | Moving between screens (equipment screen → battle → result) | Dungeon Flow events | Scene loaded | ✅ |
| **Save System** | Save | Writing and reading the save file | Roster, Inventory, progress | Game saved / loaded | ❌ designed now, built later |
| **Battle Simulator** | Tool | Runs many battles with no graphics and reports win rates | Combat Core, data | — | Before Stage B (#138) |
| **Data Validation** | Tool | Warns about broken data (a champion with no affinity, a skill pointing to a missing effect) | All data files | — | ✅ (simple version) |
| *Later:* Progression, Summoning, Rewards, Nexus, Campaign, Auto-battle | | | | | ❌ |

**An example of systems talking:** the player wins the last wave. Combat Core announces *battle won*. Dungeon Flow listens and announces *stage won*. Scene Flow listens and shows the victory screen. Later, a Rewards system will also listen to *stage won* and add loot to the Inventory. Combat never touches the Inventory.

---

## 4. Data model *(decided, #124)*

### 4.1 Data files (ScriptableObjects)
Each type below is one kind of data file. Making a new champion, item or enemy means creating a new file and filling in the fields.

| Data file | Main fields |
|---|---|
| **Champion** | ID, name, faction, role, affinity, ungeared 1★ level-60 HP / ATK / DEF, fixed SPD, base C. RATE / C. DMG / RES / ACC / Ignore DEF (default from Balance Settings), 4 skill references (basic, 2 actives, passive), model prefab reference, portrait, lore text *(later)* |
| **Skill** | ID, name, description, type (basic / active / passive), cooldown, target rule, list of **steps** (see §5.4) |
| **Effect** | ID, name, kind (buff / debuff), strength value (for example 25 or 50, decided rule 2 in [COMBAT_MECHANICS.md](COMBAT_MECHANICS.md) §5.1), can it be resisted, can it stack (and the max), icon, VFX reference |
| **Item** | ID, name, slot (weapon / armor / accessory), list of flat stat bonuses, icon |
| **Enemy** | [Enemy designs](ENEMIES.md) require individual primary and secondary stats including explicit zeros, archetype, rank, ordered skill and target priorities and a once-per-encounter HP threshold trigger for Final Command. Boss settings live on EnemyDefinition. StageDefinition references the party, items and ordered waves. |
| **Stage** | ID, name, list of waves (each a list of enemies), carry-over rules (HP and cooldowns carry over in v0.0.1) |
| **Level Curve** | The multiplier table: level 1 = 6.48 … level 60 = 11.01, interpolate first, then multiply stored HP, ATK and DEF by M(level) / M(60) before gear (#130) ([GAME_SYSTEMS.md](GAME_SYSTEMS.md) §1.7) |
| **Balance Settings** | One file with every global tuning number (see 4.2) |

**IDs:** every data file has a short, permanent ID (for example `champion_crown_knight_01`). Save files store IDs, never names, so renaming a champion never breaks a save.

### 4.2 Balance Settings: the global numbers
Everything below is already decided in the design documents. This file only stores it in one place.

| Number | Value | Source |
|---|---|---|
| Turn meter gain per tick | SPD × **0.07** | Combat Mechanics §4.1 |
| Defense curve | **0.15** + **0.85** × e^(−DEF / **1500**) | §2.1 |
| Random roll range | **0.95 – 1.05** | §2.1 |
| Debuff resist cap | **85%** | §5.2 |
| Affinity: Strong Hit chance / bonus | 30% / ×1.30 | §1.3 |
| Affinity: Weak Hit chance / penalty | 35% / ×0.70 | §1.3 |
| Affinity: disadvantage damage penalty | ×0.80 | §1.3 |
| Affinity: crit rate change | +15% / −15% | §1.3 |
| **Affinities switched on?** | **Off in v0.0.1** (all ×1.00), on in v0.0.3 | §1.6 |
| Default C. RATE / C. DMG / RES / ACC / Ignore DEF | 15% / 50% / 30 / 0 / 0% | Game Systems §1.7 |
| Max buffs / debuffs per combatant | 10 / 10 | §5.1 |
| Poison max stacks | 10 | §5.1 |

### 4.3 Runtime state (during play only)
| Object | Holds |
|---|---|
| **Champion instance** | Which champion (ID), level, stars, equipped items. Lives in the Roster. |
| **Combatant** | One fighter in a battle (champion or enemy): current stats, current HP, turn meter, cooldowns, active effects with their durations and stacks, team, slot (1–4). Created at battle start, thrown away at the end. |
| **Battle** | Both teams, the current wave, the tick counter, the random number source. |

### 4.4 Save data (designed now, built later, see §10)
Champion instances (ID, level, stars, gear), the item list, progress (stages cleared), settings. **Nothing that's already in a data file.**

---

## 5. Combat architecture *(decided, #124)*

Combat follows [COMBAT_MECHANICS.md](COMBAT_MECHANICS.md) exactly. This section only says how the code is organized. **If a rule is missing while building, the work stops and goes back to Mode 2** (Mode 4 rule 1).

### 5.1 The turn loop
```
Run start → everyone at 0% turn meter, every skill ready → battle-start passives once (#148)
Repeat:
  1. Advance one tick: every combatant gains SPD × 0.07
  2. Anyone at 100%+?  → time stops
       Order them: turn meter → SPD → player's team → slot   (§4.3)
       For each, in order:
         a. Start of turn: Continuous Heal, Poison, surviving holder passives (even if stunned unless blocked);
            cooldowns −1 (not if stunned)                          (CM §6)
         b. If stunned: skip the action
            Otherwise: the player or Enemy AI picks a skill and target
                       → resolve the skill (5.3)
         c. End of turn: effect durations −1 (also when stunned)
         d. Turn meter −100 (the extra is kept)
         e. Check: wave cleared? all champions defeated?
  3. Wave cleared → next wave (carry HP, cooldowns and Il-Mec's DEF stacks, no battle-start retrigger) or victory
```

### 5.2 Waiting for the player
When it's a player champion's turn, Combat Core **pauses and asks**: "which skill and target?". The Battle Presentation shows the skill buttons and sends back the choice. In the battle simulator, a simple automatic chooser answers instead, with no screen. **Auto-battle (v0.0.3) will be the same idea:** another chooser, no change to Combat Core.

### 5.3 Resolving a skill
A skill is resolved **step by step**, in the order listed in its data. For a damage step, the code follows the 9 steps of the damage calculation in [COMBAT_MECHANICS.md](COMBAT_MECHANICS.md) §2.1 one by one, each as its own small, testable function. Debuff steps follow the landing order in §5.2 (Weak Hit → placement chance → immunity → resist roll → apply).

### 5.4 Skills built from building blocks *(decided rule, risk B3)*
Skills are not individually coded. Each skill is a **list of steps** chosen from a small menu, filled in as data:

| Step type | Settings |
|---|---|
| **Deal damage** | Stat it scales off (ATK by default), multiplier, number of hits |
| **Heal** | Amount (percentage of max HP or of a stat) |
| **Apply effect** | Which Effect, strength, duration, placement chance, guaranteed or not |
| **Change turn meter** | Increase or decrease, amount |
| **Remove Debuffs** | Instant cleanse, scope specified by skill (#133) |
| **Passive trigger** | Battle start, own turn start, enemy defeated by the holder, ally attacked and ally critically hit. See [Champions](CHAMPIONS.md) (#134, #144). |

Design requirements for simulation (#144). Support caster MAX HP for Nerissa and recipient MAX HP for Il-Mec. Allow one skill to target different groups per step, including an enemy attack followed by an allied heal. Track conditional placement, target HP thresholds and passive triggers. Implemented by Battle and EncounterRules. DungeonRun recreates temporary state on each wave and reuses a single seeded random source (#174).

New step types are added only when a champion needs one, and only after approval.

### 5.5 Effects
Each active effect on a combatant stores: which Effect data, its strength, remaining duration, stacks, and who placed it. The rules for refresh, stacking, opposite effects and the 10-effect limit come from §5.1. **Interactions** (§5.5 of Combat Mechanics) are handled in one place, so each one can be tested.

### 5.6 Enemy AI
Each enemy has an **ordered rule list** in its data: the first skill that's ready and whose condition is true is used, otherwise the basic attack *(decided, #122; rules in [COMBAT_MECHANICS.md](COMBAT_MECHANICS.md) §8)*. Conditions and target choices are small menus, extended only when an enemy needs it. Auto-battle priorities for the player's champions (v0.0.3) reuse the same system.

### 5.7 Controllable randomness
All chance rolls (critical hits, Strong and Weak Hits, debuff placement, resist, the random roll) come from **one random number source** owned by the Battle. It can be started from a fixed **seed**, so the same battle can be replayed exactly. Tests and the simulator use fixed seeds.

### 5.8 What Combat Core announces
Every visible thing is an event: *turn started, skill used, damage dealt (with hit type: normal / critical / Strong / Weak), healed, effect applied, effect resisted, effect expired, turn meter changed, combatant defeated, wave cleared, battle won, battle lost.* The Battle Presentation plays these **one after another** (a queue), so animations never overlap or get skipped, and battle speed can be raised later by playing the queue faster.

---

## 6. Communication rules *(decided, #124)*
1. A system **owns** its state. Others can **read** it, but only the owner changes it.
2. To change something in another system, call that system's public function (for example `Inventory: equip item`). Never reach inside.
3. To tell others something happened, **announce an event**. The announcer doesn't know or care who listens.
4. **Logic never refers to Presentation.** Presentation may read Logic and listen to its events.
5. Data files are **read only** during play.

---

## 7. Scenes and flow *(decided, #124)*

**v0.0.1:**
```
Boot  →  Equipment screen  →  Battle (3 waves, then the boss)  →  Victory or Defeat screen
             ▲                                                          │
             └─────────────────────── back to equipment ────────────────┘
```

| Scene | Contents |
|---|---|
| **Boot** | Loads the Balance Settings and data, then opens the Equipment screen. Later: loads the save file. |
| **Equipment** | The 4 heroes, their stats, the 12 items, equip / unequip, "Enter dungeon". |
| **Battle** | Battle arena, camera **behind the player's team** *(decided, #101)*, HUD (HP bars, turn order, skill buttons, effect icons), victory and defeat panels. |

**Later:** the Nexus scene (one clickable scene, areas that unlock through the campaign, decided) replaces the Equipment screen as the hub.

### 7.1 Stage B.1 preview implementation

The three editor scenes support development independently of the planned Boot → Equipment → Battle flow. Open them directly in Play mode after restoring [local dependencies](../Game/PREVIEW_ASSETS.md). The build settings still list only SampleScene.

- `characterPreview` and `DrownedLegionary` isolate the two actors for rig, material and animation checks.
- `BattlePreview` creates a seeded one-on-one battle. It requests the next actor through `Battle.NextActor`, sends player choices to `Battle.Use` and runs the opponent through `Battle.PlayEnemy`. It reads the resulting history for that action and updates HP, effect labels and floating numbers at the animation contact point. The preview uses an immediate-mode HUD.
- `IlMecMotion` adds movement, foot placement, bracing, skill poses and a defeat pose over the Humanoid Animator in `LateUpdate`. `CombatPreviewFX` controls trails and bursts. These presentation scripts do not decide hits, damage or turn order.
- Under #182, Git stores original assets and their Unity metadata. Imported models, external clips, source textures and derived maps stay local. Keep the existing paths because the editor builders use them directly.

---

### 7.2 Hydra layout and future tools

`HydraBattlePreview` is an environment study. Its stationary camera establishes a reference frame for the future Cinemachine controller (#185). Combat events will drive temporary views, camera shake and return to the default view. The eight empty transforms reserve presentation space only. The battle still has no tactical positioning grid.

Keep tuning values on the existing champion, enemy, item, skill, effect and balance definitions. The future Oath Game Editor (#186) should edit these same assets through validated, undoable changes. Four Legionaries share one enemy definition but need independent HP, turn meters, effects and cooldowns. Keep simulation and presentation separate. Do not duplicate values in scene scripts.

## 8. Folders and naming *(decided, #124)*

### 8.1 Unity project folders
All the game's own files live under one folder, so they never mix with asset packs:

```
Assets/
  _Game/
    Scripts/
      Core/          shared helpers: events, random numbers, IDs
      Data/          the data file types (Champion, Skill, Effect, Item, Enemy, Stage, Level Curve, Balance Settings)
      Combat/        Combat Core, damage, turn meter, effects, Enemy AI
      Roster/        Roster, Stat Calculator
      Inventory/     Inventory & Gear
      Flow/          Dungeon Flow, Scene Flow
      Presentation/  Battle Presentation, UI screens
      Save/          Save System (later)
      Tools/         Battle Simulator, Data Validation (editor-only)
    Data/
      Champions/  Skills/  Effects/  Items/  Enemies/  Stages/  Settings/
    Prefabs/  Scenes/  UI/  Materials/  Audio/  VFX/
  Tests/
    EditMode/        rule tests (no scenes needed)
  [asset packs stay in their own folders, as imported]
```

### 8.2 Naming conventions
| Thing | Convention | Example |
|---|---|---|
| Code classes | PascalCase, clear nouns | `DamageCalculator`, `TurnMeter` |
| Code namespaces | `Oath.<Area>` | `Oath.Combat` |
| Data file IDs | lowercase with underscores, permanent | `effect_poison`, `item_longsword` |
| Data file names | Type prefix + name | `CHAMP_CrownKnight`, `SKILL_ShieldBash`, `EFF_Poison` |
| Scenes | PascalCase | `Battle`, `Equipment` |
| Events | Past tense | `DamageDealt`, `BattleWon` |

---

## 9. Testing *(decided, #124)*
- **Rule tests** with the Unity Test Framework, run without opening any scene. Each core rule gets tests built from the worked examples in the design documents. For example:
  - The damage example in [COMBAT_MECHANICS.md](COMBAT_MECHANICS.md) §2.4 gives **13,232** with a ×1.02 roll.
  - Over a long fight, 200 SPD gets exactly **2×** the turns of 100 SPD (§4.2).
  - RES 30 against ACC 0 resists **30%** of the time; RES 150 is capped at **85%** (§5.2).
  - A critical hit never becomes a Strong or Weak Hit (§1.3).
  - The level 1 stat is the level 60 stat × 6.48 / 11.01 (Game Systems §1.7).
- **Every v0.0.1 "Done when" item** in [VERSION_PLAN.md](VERSION_PLAN.md) gets a clear check *(decided, Mode 4 rule 7)*.
- **Combat reports (#138)** record damage dealt and received, healing, shield absorption, turns, critical hits, applied and resisted effects, turns lost to control, skill uses and remaining HP per fighter. Aggregate win rate and mean turns over multiple seeds.
- **The Battle Simulator** (before Stage B, #138) runs a fight many times with different seeds and reports win rate and average number of turns, measured against the **balance targets** *(decided, risk B4)*.
- **Small steps:** each feature is tested in Unity before the next one starts *(decided, risk C6)*.

---

## 10. Saving: designed now, built later *(decided, #124)*
- **One JSON file** in the player's local app data folder *(choice decided, #121)*.
- It starts with a **save version number**. When the format changes in a later version, a small **upgrade step** converts old saves to the new format, so progress is never lost.
- It stores **IDs and runtime state only** (§4.4).
- **Safe writing:** the game writes to a temporary file first, then replaces the old save, so a crash while saving never corrupts it.
- **When it saves** (after a battle, when leaving a screen, or both) and **how many save slots** are decided when saving is built **[TBD]**.
- v0.0.1 has **no saving** *(decided)*, but Roster and Inventory are built so they can be saved later without changes *(decided, risk C4)*.

---

## 11. Rules for AI coding sessions *(decided, #124)*
- The Unity project gets its own **`CLAUDE.md`** *(decided, risk C7)* that points to this document and repeats the key rules: the four layers, no system edits another, numbers in data, folder and naming conventions, tests for core rules.
- Every session follows the Mode 4 rules in [CLAUDE.md](../CLAUDE.md) §10: build only what's decided, small steps, explain as we go, **commit after each working step**, report problems honestly, no design changes on the fly.
- A change to this document's structure (a new system, a new layer rule, a new package) needs the Game Director's approval (Level 3).

---

## 12. The v0.0.1 slice: what gets built, in order *(decided, #124)*
Each step ends with something you can see or test in Unity, and a Git commit.

| # | Step | You can check it when… |
|---|---|---|
| 1 | Create the Unity 6 URP project, install the packages, set up the folders, Git and the project's CLAUDE.md | The empty project opens and is saved in Git |
| 2 | Data file types + Balance Settings + Level Curve | You can create a champion file and fill in its fields in Unity |
| 3 | Stat Calculator + rule tests | Tests pass: level and gear give the right stats |
| 4 | Damage calculation + rule tests | Tests pass: the worked examples give the right numbers |
| 5 | Turn meter + turn order + rule tests | Tests pass: order and the 2× rule |
| 6 | Effects (the v0.0.1 set) + debuff landing + tests | Tests pass: durations, stacking, resist chances |
| 7 | Combat Core turn loop, text only | A full battle plays out in the Unity console as text |
| Stage A extension | Approved mechanics, equipped item inputs at battle start, test encounters and multi-seed reports (#133–140) | Compare builds and encounter pacing before visual development |
| 8 | Battle scene with placeholder shapes, camera behind the team, HUD | You can click skills and watch capsules fight |
| 9 | Integrate approved enemy AI and boss behavior into playable encounters | Enemies use their own skills |
| 10 | Dungeon Flow: 3 waves + boss, carry-over | A full dungeon run from start to victory or defeat |
| 11 | Equipment screen: Roster + Inventory | Equipping items changes the stats |
| 12 | Polish pass and the full "Done when" list | Every v0.0.1 check passes |

Real models replace the placeholders after the asset packs are chosen (phase 5); because the data only points to a prefab, that's a swap, not a rewrite.

---

## 13. Open technical questions
These are **design** gaps the architecture exposed. They must be answered in Mode 2 before the steps that need them:

| # | Question | Needed for |
|---|---|---|
| ~~65~~ | ~~Cooldowns~~: answered, [COMBAT_MECHANICS.md](COMBAT_MECHANICS.md) §6 (#122) | — |
| ~~66~~ | ~~Targeting~~: answered, §7 (#122) | — |
| ~~67~~ | ~~Enemy AI~~: rule system answered, §8 (#122); each enemy's rules come with the enemy designs | Step 9 |
| — | **When to save and how many save slots** | Later, when saving is built |
