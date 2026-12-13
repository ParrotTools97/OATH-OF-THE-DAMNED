# Oath of the Damned — Risks and Challenges

> **Purpose of this document:** **what could stop the game from being finished, and how we plan to handle it.** It lists the biggest development challenges and a mitigation plan for each. It's reviewed before each new version starts. The short risk list in the [Game Concept Document](GAME_CONCEPT_DOCUMENT.md) §8 points here.

> **Last updated:** 2026-12-12
> **Markers:** *(decided)* = approved by the Game Director · **[PROPOSAL]** = Claude's suggestion, **not approved** · **[TBD]** = open. See [OPEN_QUESTIONS.md](OPEN_QUESTIONS.md).
> **Status:** each challenge's description is the Game Director's text (received 2026-12-12). **All mitigations for A, B, C and D are decided** (#72, #115, #117). C (integration) is handled next, in `TECHNICAL_ARCHITECTURE.md` (phase 3, #107).

---

## A. 3D assets

**The challenge (Game Director):**
> A game like RAID has detailed character models, animations, environments, visual effects and cinematic presentation.
>
> Generating 50 characters that all look professional, have consistent art direction, and animate properly is a substantial task.

**Analysis:** this is the biggest risk. It's already partly covered by the art sourcing rules (GCD §6.1) and the polish strategy (GCD §8.1). Note that v1.0 is set at **about 20 champions**, not 50. 50 is the long-term goal (decision #75).

**Mitigation:**
1. *(decided, amended by #114)* **Champions first, final looks after the art.** In phase 4, champions are designed with their **abilities, role, identity and a short description of their look**. Their **final look is fixed once the asset packs are chosen** (phase 5), because the packs decide what's possible.
2. *(decided, #117)* **One rig, shared animations.** Every humanoid champion uses Unity's Humanoid rig, so one set of animations (idle, attack, cast, hit, death) works for all of them.
3. *(decided)* **Variants instead of new models.** One base model becomes several champions through color, weapon, armor pieces and VFX. Realistically, 20 champions can come from 6–10 base models.
4. *(decided, #117)* **Simple presentation.** No custom cinematics. "Cinematic" feel comes from camera moves and VFX on big skills, which are cheap to make.
5. *(decided, #117)* **Placeholder first.** Prototypes use simple capsule or free models. Final art is added only once a system works.

---

## B. Game balance

**The challenge (Game Director):**
> Imagine having 50 heroes, each with three abilities, passive abilities, different equipment combinations and different interactions.
>
> You need to test whether those combinations actually work.
>
> AI can help, but you still need extensive testing.

**Analysis:** correct. Balance can't be fully designed on paper. The affinity numbers are already "starting values in one settings asset", which is the right approach.

**Mitigation:**
1. *(decided, #115)* **All numbers in data, never in code.** Stats, skill values, affinity bonuses and drop rates live in ScriptableObjects or one balance file, so changing a number never needs code.
2. *(decided)* **A battle simulator.** A developer tool that runs the same fight automatically hundreds of times (using auto-battle logic) and reports win rates and average turns. This turns "extensive testing" into minutes instead of hours.
3. *(decided, #117)* **A small set of skill building blocks.** Skills are made from a limited list of effects (damage, heal, buff, debuff, turn-meter change). Fewer kinds of effects means fewer surprising interactions.
4. *(decided, #117)* **Balance targets.** Write down what "balanced" means before testing, for example "a stage on its intended level is won in 6–10 turns" and "no single champion is in every best team".
5. *(decided, #115)* **Grow slowly.** Each version adds a few champions and is balanced before the next.

---

## C. Integration

**The challenge (Game Director):**
> An AI might create a combat system that works independently but doesn't integrate correctly with the inventory, character progression or save system.
>
> Large AI-generated projects can become difficult to maintain if their architecture isn't planned properly.

**Analysis:** this is the most important risk for how we work together, and it isn't covered in any document yet. The fix is to **plan the architecture before writing code**, and to keep it documented so every coding session follows the same structure.

**Mitigation** *(decided, #115)*:
1. *(decided)* **A technical architecture document** (`TECHNICAL_ARCHITECTURE.md`), written before v0.0.1 coding starts. It defines the main systems (combat, champions, inventory, progression, save), what data each owns, and how they talk to each other.
2. *(decided)* **Data and logic kept separate.** Champion data (ScriptableObjects) is separate from runtime state (a champion's current level and gear), which is separate from the save file. The save system then only stores the runtime state.
3. *(decided)* **Systems talk through clear interfaces and events**, not by reaching into each other. For example, combat raises "battle won" and the reward system listens. Combat never edits the inventory directly.
4. *(decided)* **Design the save format early**, even though v0.0.1 has no saving, so progression and inventory are built in a way that can be saved later.
5. *(decided)* **Version control (Git) from day one**, so any change can be undone. The Game Director will use Git with VS Code.
6. *(decided)* **Small steps with a test at each step.** Each change is tested in Unity before the next one, and each system gets a few automated tests for its core rules (for example the damage formula).
7. *(decided)* **A project rules file for AI sessions** (`CLAUDE.md` in the Unity project), listing the architecture and coding conventions, so every session works the same way.

---

## D. Content

**The challenge (Game Director):**
> A complete RPG needs more than working code. It needs interesting enemies, boss mechanics, campaign stages, rewards, progression and reasons to continue playing.
>
> This is often more work than writing the basic combat system.

**Analysis:** correct, and easy to underestimate. Once the systems are built, content becomes most of the remaining work.

**Mitigation:**
1. *(already decided)* **Content as data.** Already decided: stages, enemies and skills are ScriptableObjects, so content is created by filling in forms, not coding.
2. *(decided)* **Reusable templates for enemies and bosses**, so each new one follows a known checklist. *(decided, #115)* The same kind of template for champions and stages.
3. *(decided, #115)* **Reuse enemies.** Enemies get stronger versions (higher stats, an extra skill) across chapters instead of always being new.
4. *(decided, #115)* **Bosses built from a few mechanic types** (for example: shields that must be broken, enrage after X turns, summoning adds), combined in different ways.
5. *(decided)* **A content budget per version.** Each version states how many champions, enemies, bosses and stages it contains, so content doesn't grow without limit.
6. *(decided, #117)* **Reasons to keep playing** come from systems already decided: stars 1–6, gear farming, the tower, harder dungeon levels and collecting champions.

---

## Summary

| Challenge | Risk level *(decided, #117)* | Already covered | Biggest gap |
|---|---|---|---|
| A. 3D assets | 🔴 High | Art sourcing rules, polish strategy | No asset packs chosen yet |
| B. Balance | 🟡 Medium | Numbers kept in one settings asset | Battle simulator decided; not built yet |
| C. Integration | 🔴 High | Content as ScriptableObjects | **No architecture document** |
| D. Content | 🟡 Medium | Content as data, versioned scope | Content budget decided; not set for each version yet |
