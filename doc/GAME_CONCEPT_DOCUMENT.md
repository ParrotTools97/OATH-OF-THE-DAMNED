# Oath of the Damned — Game Concept Document

> **Purpose of this document:** the big picture. It explains **what the game is**: genre, platform, high concept, design pillars, player fantasy, core loop, tone, art direction and scope. Read it first. It stays short and doesn't go into detail: systems are in [GAME_SYSTEMS.md](GAME_SYSTEMS.md), lore in [STORY_BIBLE.md](STORY_BIBLE.md), factions in [FACTIONS.md](FACTIONS.md), and what's being built now in [VERSION_PLAN.md](VERSION_PLAN.md).

> **Version:** 0.8 (draft)
> **Last updated:** 2026-12-12
> **Open questions:** [OPEN_QUESTIONS.md](OPEN_QUESTIONS.md) · **Decisions:** [DECISION_LOG.md](DECISION_LOG.md)
> **Markers:** **[PROPOSAL]** = Claude's suggestion, **not approved**. Everything else in this document is approved by the Game Director (see the Decision Log).

---

## 1. Overview

| Item | Details |
|---|---|
| **Title** | Oath of the Damned |
| **Tagline** | *"Bound by Oaths. United by War. Cursed by Eternity."* |
| **Genre** | Single-player, turn-based tactical RPG / hero collector. **No grid or positioning.** "Tactical" means turn order, skills, affinities and team synergy. |
| **Platform** | PC (Windows) |
| **Engine** | Unity (C#) |
| **Connectivity** | **Fully offline**, now and in the future: no account, server or internet, and no online features planned |
| **Quality bar** | Good quality and polish **like RAID: Shadow Legends** (see 8.1) |
| **Players** | 1 |
| **Distribution** | None: a personal project, not for publishing or sale |
| **Monetization** | None (see 1.1) |
| **Inspiration** | RAID: Shadow Legends and other hero-collector RPGs. A study project, never sold or shared, so **borrowing content from other games is allowed** *(decided, #102)*. The world, factions and champions designed so far are original. |

### High concept
A dark-fantasy, turn-based RPG where the player recruits a roster of cursed champions, builds a team, equips and levels them, and leads them through a campaign, dungeons and boss fights. It has the depth of mobile hero-collector games without their monetization: you can play as long as you like, and progress comes from playing, not from waiting or paying.

### 1.1 What the game will never have
- Microtransactions or real-money purchases
- Premium currencies
- Energy or stamina limits
- Artificial waiting periods or timers
- Pay-to-win mechanics
- Paid random rewards
- Mandatory daily logins

**All gameplay content and rewards are earned by playing.**

### Game vision: the focus areas
Hero collection · strategic turn-based combat · character progression · equipment optimization · team building and synergies · dungeons · boss encounters · campaign progression · a rich original fantasy universe.

### Core gameplay pillars
*The Game Director's pillars, which replace the earlier 4 (decision #54). Source: [DESIGN_PRINCIPLES.md](DESIGN_PRINCIPLES.md) §1.1.*

1. **Hero Collection:** Recruit and unlock a diverse roster of unique heroes.
2. **Strategic Combat:** Build teams and use abilities, synergies and tactical decisions to defeat enemies.
3. **Character Development:** Improve heroes through levels, ranks, ascension, skills and masteries.
4. **Equipment Optimization:** Collect, upgrade and customize equipment to create specialized builds.
5. **PvE Progression:** Complete campaigns, dungeons, bosses and increasingly difficult challenges.
6. **Player Freedom:** Play whenever and for as long as desired, without artificial restrictions. All gameplay content and rewards must be obtainable through playing the game.

---

## 2. Player Fantasy

You are **the Bearer**, a silent vessel carrying the largest surviving piece of the Khaeroth, the One Oath. You gather the Damned, warriors from countless shattered realities, into teams. The champions are the stars: each has their own story and oath, and your army grows stronger as you master their abilities, finish their Oath Quests and work out powerful team combinations.

---

## 3. Core Gameplay Loop

*The Game Director's gameplay cycle, which replaces the earlier 4-step loop (decision #55). Source: [DESIGN_PRINCIPLES.md](DESIGN_PRINCIPLES.md) §5.*

The main gameplay loop revolves around acquiring heroes, improving their capabilities and using them to overcome progressively harder encounters.

1. Complete campaign missions and challenges.
2. Earn experience, equipment and resources.
3. Recruit or unlock new heroes.
4. Level up and develop existing heroes.
5. Optimize equipment and team compositions.
6. Challenge more difficult dungeons and bosses.
7. Unlock new content and rewards.
8. Repeat with increasingly challenging encounters.

- **Moment to moment:** choose skills and targets each turn, or use auto-battle on content you've already mastered.
- **Session:** clear campaign stages, farm a dungeon for a gear set, upgrade a champion.
- **Long term:** build several specialized teams, complete the story, beat the hardest bosses.

---

## 4. Key Systems at a Glance

Full details are in [GAME_SYSTEMS.md](GAME_SYSTEMS.md).

- **Combat:** turn-based, with turn order set by Speed and a turn meter. Teams have 4 champions (5 in some modes).
- **Affinities:** Arcane, Primal and Might form a triangle, and Void is neutral. Each champion has one affinity.
- **Champions:** 16 factions in 4 groups (Vaelorian Empire, The Draventh, Eryndal Concord, Xytherian Alliance), 4 roles (Attack, Defense, Support, HP/Healer). Each champion has an Oath Quest that unlocks their awakening.
- **Getting champions:** summoning with earned tokens (with a pity counter), story recruits and shard crafting. Duplicates are never wasted.
- **Progression:** levels 1–60, then ranks (stars 1–6, raised through ascension), skill upgrades, masteries, awakening and gear. How each works is decided later. New Nexus areas unlock as the campaign progresses.
- **Modes:** campaign, dungeons (a series of battles), boss raids, tower, arena against AI, Oath Quests.

---

## 5. Setting and Story

Full lore is in [STORY_BIBLE.md](STORY_BIBLE.md). The factions are in [FACTIONS.md](FACTIONS.md).

- **World:** the Oblivion Rift, a universe that should no longer exist, made of fragments of dead realities and held together by the remnants of the shattered Khaeroth. Why it shattered stays a mystery.
- **The Oath (the title):** the Khaeroth was the **One Oath**, sworn by the First Ones, that kept existence in balance. When it shattered, its pieces clung to every warrior's personal oath, and that's why they can't truly die. Its fragments now only preserve existence in an unstable state.
- **The enemy:** the First Ones and the broken cosmos. The First Ones were corrupted by the shattered Khaeroth's energy; they and their followers are most of the enemies. Their near-infinite energy is why they can be fought again and again.
- **Structure:** each campaign chapter is one fragment of a reality. There is one ending, followed by an endless loop of replayable content.
- **Tone:** dark, epic fantasy
- **How the story is told:** through the champions (Oath Quests and their Lore pages), the world and **Oruun, the Last Warden**, who lives in the Nexus

---

## 6. Art and Audio Direction

- **Visual style:** 3D dark fantasy, with detailed armored characters and monsters
- **Camera:** An automatic, slightly elevated view from behind the player's team follows the action. Selected attacks change framing, powerful hits can shake the camera, and critical or special moments may zoom in. Return to the team view afterward. No free movement or rotation *(decided, #101, #185)*.
- **Art source:** asset packs, mostly from the Unity Asset Store. No custom modeling.
- **Audio:** asset packs for music and sound effects
- **Faction themes:** each faction has an element theme (Fire, Ice, Light, Darkness…) that sets its colors and VFX. See [FACTIONS.md](FACTIONS.md).

### 6.1 Art sourcing rules
1. **One visual style family.** Mixing packs from different artists is the biggest risk to how the game looks. Prefer packs from the same publisher or the same style (all realistic, or all stylized).
2. **Humanoid rigs where possible.** Characters on Unity's *Humanoid* rig can share animations, so one set of animations (idle, attack, cast, hit, death) works for many champions. Free animations from Mixamo can fill gaps.
3. **Monsters with their own animations.** Non-humanoid creatures (beasts, demons) can't share humanoid animations, so buy packs that include them.
4. **Reuse with variation.** One model can become several champions by changing materials, colors, weapons and VFX.
5. **Check the license.** Personal use is fine with standard Asset Store licenses. Keep a list of what was used.

---

## 7. Technical

- **Engine:** Unity, programmed in C#
- **Saving:** local save files (one JSON file, #121)
- **Technical plan:** Unity 6 (6000.7.0f1), URP, uGUI; layers, systems and build order in [TECHNICAL_ARCHITECTURE.md](TECHNICAL_ARCHITECTURE.md)
- **Tools:** Git for version control and VS Code as the code editor *(decided)*. How to connect Claude Code to Unity and the rest of the technical setup are handled later, after the documentation and game concept are done.
- **Content data:** champions, skills, gear and stages defined as Unity **ScriptableObjects** (data assets). New content is added by creating data, not by writing code.
- **Why this fits a beginner:** turn-based combat needs no physics or real-time precision. Most of the work is clear logic (turn order, damage formulas, effects) and UI, which can be built and tested step by step.

---

## 8. Scope

**First-version priorities (#177).** Establish a consistent, original fantasy aesthetic with RAID as a reference for presentation quality. Demonstrate the core experience in a playable prototype. Champions, skills, stats, enemies, bosses and story provide a flexible foundation. Aim for reasonable difficulty and defer fine tuning and additional lore.

- **Team:** solo developer, with Claude helping on design, code and documentation
- **Roles:**
  - **You: Game Director and final decision-maker.** Nothing is decided until you approve it.
  - **Claude: the AI Lead** of a 15-specialist AI team (see `CLAUDE.md` §12 and `agents/README.md`). Analyzes, finds missing requirements and risks, challenges weak or unclear decisions, and proposes alternatives. Doesn't just agree, and doesn't start building before the design is understood.
- **Skills:** a beginner programmer who doesn't make art, so art comes from asset packs
- **Main risks:** *(the full list of challenges, with mitigation plans, is in [RISKS_AND_CHALLENGES.md](RISKS_AND_CHALLENGES.md): 3D assets, balance, integration, content)*
  - *Too much scope.* Hero collectors have many systems. **Mitigation:** build in small milestones, one system at a time.
  - *Inconsistent art.* **Mitigation:** the art sourcing rules in 6.1.
  - *Learning curve.* **Mitigation:** small, testable steps, with every system documented before it's built.
- **Versions and milestones:** planned in [VERSION_PLAN.md](VERSION_PLAN.md). The first milestone is v0.0.1, the combat prototype.
- **Long-term vision vs. v1.0** *(decided)*: the full list of systems (ascension, masteries, side quests, faction quests, faction challenges, achievements, exploration and more) is the **long-term vision**. Each system gets a version before it's built, so v1.0 stays finishable.
- **First complete game (v1.0):** a smaller target than the full vision: **4 factions and about 20 champions**. The other 12 factions are added in later versions. This keeps the project finishable. **Long-term goal: 50 heroes** *(decided)*.

### 8.1 Polish strategy
The goal is RAID-level quality, but RAID is made by a large studio with custom art. As a solo project using asset packs, put the polish where the player feels it most:
1. **Combat feel:** hit reactions, impact effects, camera moves on big skills, damage numbers, sound on every hit.
2. **Skill VFX:** each faction's element theme shown clearly in its effects.
3. **UI clarity and style:** readable, consistent menus with one visual style.
4. **Consistent art:** the art sourcing rules (6.1) matter more than any single high-quality asset.

Polish is added gradually. Each version is functional first, then polished before the next version starts.
