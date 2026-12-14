# CLAUDE.md — Unity project (`Game/`)

> **Purpose:** the rules for any AI session working on the Unity code. It repeats the key rules of the architecture *(decided, risk C7, #124)*. **The full rules are in [../CLAUDE.md](../CLAUDE.md)** (project rules, the Mode 4 lock and its stages) and **[../doc/TECHNICAL_ARCHITECTURE.md](../doc/TECHNICAL_ARCHITECTURE.md)** (how the game is built). If this file and those disagree, those win.

## Before writing any code
1. Read `../doc/PROJECT_STATUS.md` and check the current **Mode 4 stage** in `../CLAUDE.md` §10. **Stage B is open (#178).** Start with visual identity for Il-Mec and the Drowned Legionary. See `../doc/ART_DIRECTION.md` for the working brief. Build on the existing Endura combat simulation.
2. Read the architecture sections for the system you're about to touch, and the rule documents it points to (`../doc/COMBAT_MECHANICS.md`, `../doc/GAME_SYSTEMS.md`).
3. **Build only what's decided.** If a rule is missing or unclear, stop and ask (Mode 2). Never invent the answer in code.

## Project facts
- Unity **6000.7.0f1**, URP, uGUI, Input System. C#.
- The Game Director is a **beginner programmer**: explain every step simply, and say how to check it in Unity.

## Key rules (architecture §2, §4, §6)
- **Four layers:** Data (ScriptableObjects) → Logic (plain C#, no Unity scene objects) → Presentation → Save. Logic **never** refers to Presentation.
- **No system edits another system's data.** Systems talk through **events** (past tense names: `DamageDealt`, `BattleWon`).
- **Every number lives in data**, mostly in the one **Balance Settings** file. No magic numbers in code.
- **Random numbers** come from the one seeded random source, so a fight can be replayed.
- Data files are never changed at runtime. Runtime state and save data are separate classes.

## Folders and naming (architecture §8)
- Our files go only in `Assets/_Game/` and `Assets/Tests/`. Asset packs stay in their own folders.
- Code: `Assets/_Game/Scripts/<Area>/`, namespace `Oath.<Area>` (for example `Oath.Combat`). Classes in PascalCase.
- Data IDs: lowercase with underscores, permanent (`effect_poison`). Data file names: type prefix (`CHAMP_`, `SKILL_`, `EFF_`, `ITEM_`).
- `.gitkeep` files only keep empty folders in Git. Delete one once its folder has real files.

## Tests (architecture §9)
- Every core rule gets **EditMode tests** in `Assets/Tests/EditMode/`, built from the worked examples in the design documents (for example the damage example: **13,232** with a ×1.02 roll).
- A step is done only when its tests pass in the Unity **Test Runner** (Window → General → Test Runner).

## Every step
1. One small feature at a time.
2. Test it in Unity.
3. **Commit to Git** with a clear message.
4. Report honestly: what works, what doesn't, and any error text.

Packages beyond the approved list (architecture §1) need the Game Director's approval.
