# Oath of the Damned — Decision Log

> **Purpose of this document:** a permanent record of **every design decision**, with its date and the document where it's described. It prevents the same question from being debated twice, and shows how the game took shape. Rules:
> - Add a row whenever something is decided.
> - Never delete a row. If a decision changes, add a new row and mark the old one *(replaced by #N)*.
> - When a question in [OPEN_QUESTIONS.md](OPEN_QUESTIONS.md) is answered, it moves here.
> - **Only what the Game Director explicitly approved goes here.** Claude's suggestions stay **[PROPOSAL]** in the documents until approved.

---

| # | Date | Decision | Where |
|---|---|---|---|
| 1 | 2026-12-12 | Personal project: offline, single-player, PC, no monetization or energy | [GCD](GAME_CONCEPT_DOCUMENT.md) §1 |
| 2 | 2026-12-12 | Original world, factions and champions; mechanics from the hero-collector genre | [GCD](GAME_CONCEPT_DOCUMENT.md) §1 |
| 3 | 2026-12-12 | Champions come from a mix of summoning, story recruits and shard crafting | [Systems](GAME_SYSTEMS.md) §3 |
| 4 | 2026-12-12 | Engine: Unity (C#) | [GCD](GAME_CONCEPT_DOCUMENT.md) §7 |
| 5 | 2026-12-12 | 3D art from asset packs | [GCD](GAME_CONCEPT_DOCUMENT.md) §6 |
| 6 | 2026-12-12 | 4 champions per team by default, 5 in some modes | [Systems](GAME_SYSTEMS.md) §1.1 |
| 7 | 2026-12-12 | Summoning has a pity counter; duplicates are never wasted | [Systems](GAME_SYSTEMS.md) §3 |
| 8 | 2026-12-12 | First version (v0.0.1) is a combat prototype | [Version Plan](VERSION_PLAN.md) |
| 9 | 2026-12-12 | Version planning lives in its own document | [Version Plan](VERSION_PLAN.md) |
| 10 | 2026-12-12 | Lore lives in its own document | [Story Bible](STORY_BIBLE.md) |
| 11 | 2026-12-12 | *(replaced by #78)* Four alliances (Covenant of Light, Dominion of Chaos, Voidbound, Unbound), each with 4 original factions | [Story Bible](STORY_BIBLE.md) §10 |
| 12 | 2026-12-12 | The player is the Bearer: silent, a mystery, carrying a fragment of the First Covenant | [Story Bible](STORY_BIBLE.md) §4 |
| 13 | 2026-12-12 | Twist: the First Covenant was a cage as well as a balance | [Story Bible](STORY_BIBLE.md) §3.3 |
| 14 | 2026-12-12 | The enemy is the broken cosmos; Fallen Guardians and their peoples are the main enemies | [Story Bible](STORY_BIBLE.md) §6 |
| 15 | 2026-12-12 | Champions never leave. Oath Quests unlock awakening *(awakening replaced by #66)*. Twisted oaths can be restored. | [Story Bible](STORY_BIBLE.md) §5 |
| 16 | 2026-12-12 | Restoring sanctuaries unlocks features. There is a hub for managing champions. | [Systems](GAME_SYSTEMS.md) §4 |
| 17 | 2026-12-12 | Each campaign chapter is one fragment. One ending, then an endless loop. | [Story Bible](STORY_BIBLE.md) §9 |
| 18 | 2026-12-12 | Four affinities: Arcane, Primal, Might, Void | [Systems](GAME_SYSTEMS.md) §1.5 |
| 19 | 2026-12-12 | Cosmology: the First Ones made the Covenant from four forces; the Void is a mindless hunger; the cosmos broke the Covenant itself | [Story Bible](STORY_BIBLE.md) §3 |
| 20 | 2026-12-12 | The Last Warden is the story's guide | [Story Bible](STORY_BIBLE.md) §4.1 |
| 21 | 2026-12-12 | Affinity triangle: Arcane > Primal > Might > Arcane; Void neutral | [Systems](GAME_SYSTEMS.md) §1.5 |
| 22 | 2026-12-12 | Sanctuary names: Sanctum of Binding, Ember Forge, Hall of Trials, Deep Gate | [Story Bible](STORY_BIBLE.md) §7 |
| 23 | 2026-12-12 | *(replaced by #78)* 16 factions with original names, grouped into the four alliances | [Factions](FACTIONS.md) |
| 24 | 2026-12-12 | *(replaced by #78)* The Unmade are the 16th faction: the purest Void faction | [Factions](FACTIONS.md) §12 |
| 25 | 2026-12-12 | Each champion has one affinity; elements are each faction's visual theme only | [Systems](GAME_SYSTEMS.md) §1.5 |
| 26 | 2026-12-12 | v0.0.1 details: fixed stats, all equipment available from the start, no saving, no affinities | [Version Plan](VERSION_PLAN.md) |
| 27 | 2026-12-12 | Documentation lives in the `doc/` folder: one file per topic, plus separate files for open questions and decisions | [README](README.md) |
| 28 | 2026-12-12 | The hub is named **The Nexus** | [Story Bible](STORY_BIBLE.md) §8 |
| 29 | 2026-12-12 | The title's "Oath" is one specific Oath: the First Covenant. Every warrior's oath comes from it. | [Story Bible](STORY_BIBLE.md) §3.6 |
| 30 | 2026-12-12 | How the One Oath connects the story: every oath echoes it; its shards cling to warriors' oaths (the curse); the Bearer carries the largest piece; broken shards let the Void twist oaths | [Story Bible](STORY_BIBLE.md) §3.6 |
| 31 | 2026-12-12 | *(replaced by #78)* Renamed to avoid repeated words: Stonebreaker Tribes → **Stonebreaker Horde**, Jadescale Tribes → **Jadescale Brood**, Deepforge Clans → **Deepforge Holds** (updates #23) | [Factions](FACTIONS.md) |
| 32 | 2026-12-12 | *(replaced by #78)* Deliberate pairings written down: Crownsworn ↔ Forsworn (the oath mirror), Silverspire ↔ Umbral (kin), Crownsworn vs. Radiant Tribunal (law and kingdom vs. faith, with different looks), Ironfang (attackers) vs. Stonebreaker (defenders) | [Factions](FACTIONS.md) |
| 33 | 2026-12-12 | *(replaced by #78)* Each faction has a typical oath. Accepted: Crownsworn (loyalty to a crown), Pale Host (defy death), Frostborn (never kneel), Unmade (to unmake) | [Factions](FACTIONS.md) |
| 34 | 2026-12-12 | *(replaced by #78)* The other 12 faction oaths accepted; all 16 factions now have a decided oath | [Factions](FACTIONS.md) |
| 35 | 2026-12-12 | Affinity effects: Strong = more damage and higher critical chance; Weak = less damage and a Weak Hit chance; Void always neutral and fully outside the cycle | [Combat Mechanics](COMBAT_MECHANICS.md) §1 |
| 36 | 2026-12-12 | Exact combat rules and math live in their own document | [Combat Mechanics](COMBAT_MECHANICS.md) |
| 37 | 2026-12-12 | Affinity details: Strong +20% damage and +15% critical rate; Weak −15% damage and a 30% Weak Hit chance (extra −30%, no critical); Weak attackers −15% debuff accuracy; affinity ignores healing, buffs, shields, Speed and poison already applied; affinity is step 3 of the damage calculation; affinity UI (icons, ▲/▼, "Strong!"/"Weak Hit") | [Combat Mechanics](COMBAT_MECHANICS.md) §1.3–1.7 |
| 38 | 2026-12-12 | Full "never" list: no microtransactions, premium currencies, energy, timers, pay-to-win, paid random rewards or mandatory daily logins | [GCD](GAME_CONCEPT_DOCUMENT.md) §1.1 |
| 39 | 2026-12-12 | Roles: the user is Game Director and final decision-maker; Claude advises and challenges | [GCD](GAME_CONCEPT_DOCUMENT.md) §8 |
| 40 | 2026-12-12 | Fully offline, now and in the future | [GCD](GAME_CONCEPT_DOCUMENT.md) §1 |
| 41 | 2026-12-12 | No grid or positioning in combat; "tactical" means turn order, skills, affinities and synergy | [Systems](GAME_SYSTEMS.md) §1.1 |
| 42 | 2026-12-12 | Dungeons are a series of battles chosen from a menu, with no walking or exploration | [Systems](GAME_SYSTEMS.md) §6 |
| 43 | 2026-12-12 | Quality bar: polish at the level of RAID, focused on combat feel, VFX, UI and consistent art | [GCD](GAME_CONCEPT_DOCUMENT.md) §8.1 |
| 44 | 2026-12-12 | First complete game (v1.0): 4 factions, about 20 champions; the other 12 factions come later | [Version Plan](VERSION_PLAN.md) |
| 45 | 2026-12-12 | ~~Original source material is kept word for word in `doc/source/`~~ *(replaced by #46)* | — |
| 46 | 2026-12-12 | The `doc/source/` folder is removed. Rules from now on: never silently turn a suggestion into an approved decision; never delete or overwrite original source material without asking first | [README](README.md) |
| 47 | 2026-12-12 | All 38 proposals (P1–P38) approved as written, including Deepforge Holds, no positioning, the polish strategy, the roadmap, and the suggested opening narration (balance of existence) instead of the original | All documents |
| 48 | 2026-12-12 | Design Principles document created from the Game Director's text: vision, 6 gameplay pillars, and the principles for progression, acquisition, combat, factions and hero collection | [Design Principles](DESIGN_PRINCIPLES.md) |
| 49 | 2026-12-12 | An auto-battle option is available | [Design Principles](DESIGN_PRINCIPLES.md) §4 |
| 50 | 2026-12-12 | Character development includes levels, ranks, ascension, skills and masteries | [Design Principles](DESIGN_PRINCIPLES.md) §1.1 |
| 51 | 2026-12-12 | Recruitment rules: heroes permanently unlocked; no premium currency; random recruitment complements, never replaces, guaranteed methods; specific powerful heroes have identifiable ways to obtain them | [Design Principles](DESIGN_PRINCIPLES.md) §7.2 |
| 52 | 2026-12-12 | Every hero has: unique look and identity, base attributes, active and passive abilities, a combat role, progression, equipment customization, and lore. Heroes belong to races, factions, classes and rarities | [Design Principles](DESIGN_PRINCIPLES.md) §7 |
| 53 | 2026-12-12 | Faction requirements: visual identity, lore, characteristic combat mechanics, strengths and weaknesses, synergies, unique heroes; factions influence gameplay without restricting team composition unnecessarily | [Design Principles](DESIGN_PRINCIPLES.md) §6 |
| 54 | 2026-12-12 | The Game Director's 6 gameplay pillars replace the earlier 4 | [GCD](GAME_CONCEPT_DOCUMENT.md) §1 |
| 55 | 2026-12-12 | The 8-step gameplay cycle replaces the earlier 4-step core loop | [GCD](GAME_CONCEPT_DOCUMENT.md) §3 |
| 56 | 2026-12-12 | Hero acquisition merged: main campaign (= story recruits), crafting (= shard crafting), optional bosses, exploration, and random recruitment (= summoning), which is optional so the game can be finished without it | [Systems](GAME_SYSTEMS.md) §3 |
| 57 | 2026-12-12 | Exploration = a chapter map with hidden and optional stages; no walking | [Systems](GAME_SYSTEMS.md) §6 |
| 58 | 2026-12-12 | Side quests, faction quests, faction challenges and achievements are saved as ideas for later development | [Version Plan](VERSION_PLAN.md) |
| 59 | 2026-12-12 | Class = combat role (Attack, Defense, Support, HP/Healer); no separate class layer | [Systems](GAME_SYSTEMS.md) §2 |
| 60 | 2026-12-12 | Heroes level from 1 to 60; stars upgrade from 1 to 6 | [Systems](GAME_SYSTEMS.md) §4 |
| 61 | 2026-12-12 | Factions determine which champions belong together, influence certain game modes, and unlock faction-specific rewards | [Factions](FACTIONS.md) |
| 62 | 2026-12-12 | Hero synergies come through skills; no named combo system for now | [Systems](GAME_SYSTEMS.md) §1.3 |
| 63 | 2026-12-12 | Auto-battle (champions use skills automatically) arrives around v0.0.3; battle speed (faster animations and combat) is available | [Systems](GAME_SYSTEMS.md) §1.1 |
| 64 | 2026-12-12 | The full system list is the long-term vision; every system gets a version before it's built | [GCD](GAME_CONCEPT_DOCUMENT.md) §8 |
| 65 | 2026-12-12 | A hero reaches level 60 first, then upgrades stars; stars do not gate the level cap | [Systems](GAME_SYSTEMS.md) §4 |
| 66 | 2026-12-12 | Ascension is the star upgrade itself (1 to 6 stars). Awakening is removed from the game *(awakening part replaced by #69)* | [Systems](GAME_SYSTEMS.md) §2.1, §4 |
| 67 | 2026-12-12 | What "champions belong together" means, and faction modes and rewards, wait until the factions get their combat mechanics | [Factions](FACTIONS.md) |
| 68 | 2026-12-12 | The Game Director's four development challenges (3D assets, balance, integration, content) recorded in a risks document; mitigations are proposals | [Risks](RISKS_AND_CHALLENGES.md) |
| 69 | 2026-12-12 | Awakening is restored as it was: finishing a champion's Oath Quest awakens them. How it works is decided in the future | [Systems](GAME_SYSTEMS.md) §2.1 |
| 70 | 2026-12-12 | Ranks are the stars (1 to 6). Character development = level, ranks (stars), ascension, skills, masteries and awakening; how each works is explained and decided later | [Systems](GAME_SYSTEMS.md) §4 |
| 71 | 2026-12-12 | Star details (what each star gives, level after upgrading, cost) are decided in the future | [Systems](GAME_SYSTEMS.md) §4 |
| 72 | 2026-12-12 | Key risk mitigations approved: choose the art before designing more champions, variants instead of new models (A); a battle simulator (B); templates and a content budget per version (D). Other mitigations stay proposals | [Risks](RISKS_AND_CHALLENGES.md) |
| 73 | 2026-12-12 | Integration (C) and the technical architecture document are handled later, after the art references are shared | [Risks](RISKS_AND_CHALLENGES.md) §C |
| 74 | 2026-12-12 | Long-term goal: 50 heroes (v1.0 stays at about 20) | [GCD](GAME_CONCEPT_DOCUMENT.md) §8 |
| 75 | 2026-12-12 | Git and VS Code will be used. Connecting Claude Code to Unity and other technical setup come after the documentation and game concept | [GCD](GAME_CONCEPT_DOCUMENT.md) §7 |
| 76 | 2026-12-12 | A hero starts at 1 star and must reach level 60 before upgrading a star; after the upgrade the hero stays at level 60 | [Systems](GAME_SYSTEMS.md) §4 |
| 77 | 2026-12-12 | Clarifies #72 (D): the decided mitigations are a content limit for each version plus reusable templates for **enemies and bosses**. Templates for champions and stages stay proposals | [Risks](RISKS_AND_CHALLENGES.md) §D |
| 78 | 2026-12-12 | The Game Director's 4 groups (Vaelorian Empire, The Draventh, Eryndal Concord, Xytherian Alliance) and 16 new factions replace the earlier alliances and factions. Replaces #11, #23, #24, #31–#34. Group beliefs and faction descriptions are proposals | [Factions](FACTIONS.md) |
| 79 | 2026-12-12 | Stats defined: HP, ATK, DEF, SPD (200 SPD acts twice as often as 100), C. RATE, C. DMG (150% = 250% total damage), RES, ACC, and the new Ignore DEF. Skills scale off ATK unless stated. Levels 1–60 raise stats | [Systems](GAME_SYSTEMS.md) §1.6 |
| 80 | 2026-12-12 | Archetypes: Maldrak = demons, Thalassari = sea folk, The Unseen = spies and ghosts, Kharzun = dwarves, Veylorn = wood elves and fae, Azrathi = desert warriors and sun mages, Echoes = living memories (not a Void faction) | [Factions](FACTIONS.md) |
| 81 | 2026-12-12 | The Void is one of the four forces; its main role is in gameplay, not the story. No faction is the Void faction | [Story Bible](STORY_BIBLE.md) §3.1 |
| 82 | 2026-12-12 | The Khaeroth is the One Oath: the First Ones swore it; its shards cling to warriors' oaths (the curse); breaking it made the First Ones monstrous; the Bearer carries the largest piece | [Story Bible](STORY_BIBLE.md) §3 |
| 83 | 2026-12-12 | Levels raise mainly HP, ATK and DEF; the other stats come mainly from gear | [Systems](GAME_SYSTEMS.md) §1.6 |
| 84 | 2026-12-12 | Old faction and alliance names removed from all documents; art folders rebuilt for the new groups and factions | [Factions](FACTIONS.md) |
| 85 | 2026-12-12 | CLAUDE.md created: Claude's role, working principles, three working modes (Analysis, Design, Documentation) and the 7-step workflow. Claude says which mode it's using; when unsure it starts in Mode 1 and doesn't touch documents | [CLAUDE.md](../CLAUDE.md) |
| 86 | 2026-12-12 | The user's title is **Game Director** (replaces Creative Director in all documents) | All documents |
| 87 | 2026-12-12 | Mode 4 — Implementation added (code, Unity, assets, testing), with 9 rules. Locked until: art references and pack shortlist, TECHNICAL_ARCHITECTURE.md, technical setup, and the v0.0.1 design items | [CLAUDE.md](../CLAUDE.md) §10 |
| 88 | 2026-12-12 | Story direction: the broken Khaeroth preserves existence in an unstable state (the Rift should no longer exist); fragments affect champions by their oath; Khaeroth phenomena; guiding principle and five story priorities; moral ambiguity; champion depth and relationships; Oath Quests confront the original oath; Oruun's personality; memorable major First Ones; environmental storytelling; the Nexus in the story; the ending's direction | [Story Bible](STORY_BIBLE.md) |
| 89 | 2026-12-12 | No second Khaeroth fragment: the Nexus is connected to the Bearer's fragment, which keeps it stable | [Story Bible](STORY_BIBLE.md) §8.4 |
| 90 | 2026-12-12 | Two categories of First Ones: major (unique identity, look, boss mechanics, story events) and others (generic or varied, no biography or unique model) | [Story Bible](STORY_BIBLE.md) §7.1 |
| 91 | 2026-12-12 | Oruun and the Bearer: guidance, respect, uncertainty; he expects no verbal answers and doesn't secretly know the Bearer's identity or why the Khaeroth shattered | [Story Bible](STORY_BIBLE.md) §6.1 |
| 92 | 2026-12-12 | Champion lore in three levels (champion, connected, faction), delivered mostly through biographies, a few dialogue scenes and Oath Quests. Lore page per champion in the Hero Hall; some paragraphs unlock with related champions or Oath Quests | [Story Bible](STORY_BIBLE.md) §5.2.1 |
| 93 | 2026-12-12 | The Khaeroth's strange phenomena are story only, with no gameplay effect | [Story Bible](STORY_BIBLE.md) §3 |

### Extended format (from #94 on)

| # | Date | Decision | Proposed by | Approved by | Reasoning | Affected | Supersedes |
|---|---|---|---|---|---|---|---|
| 94 | 2026-12-12 | An AI Game Development Team is created: the AI Lead plus 15 specialists, documented in `agents/` with shared rules, a 3-level approval system and collaboration workflows. The Game Director talks only to the AI Lead | Game Director | Game Director | One point of contact and coordinated departments | `agents/`, `CLAUDE.md` §12 | — |
| 95 | 2026-12-12 | Titles: the user is the Game Director; the main agent is the "AI Lead / Project Manager". LiveOps Designer → Endgame & Content Updates Designer; Backend & Data Engineer → Data & Save Systems Engineer | AI Lead | Game Director | Avoid two "Game Directors"; the game is fully offline with no timers | `agents/` | — |
| 96 | 2026-12-12 | `doc/` is the shared knowledge base; no separate `project_knowledge/` folder. Missing documents are added to `doc/` when first needed | AI Lead | Game Director | Avoid duplicate documents drifting apart | `agents/KNOWLEDGE_BASE.md` | — |
| 97 | 2026-12-12 | Full specs in `agents/`; the 15 specialists registered as Claude Code subagents in `.claude/agents/`; the AI Lead is the main session (CLAUDE.md §12). The Mode 4 lock applies to all agents | AI Lead | Game Director | Subagents can't start other subagents, so only the main session can coordinate | `.claude/agents/`, `CLAUDE.md` | — |
| 98 | 2026-12-12 | Ascension is the same as upgrading a star (ranks = stars 1–6; ascension = raising them). Closes open question #48 | AI Lead (question) | Game Director | Removes the overlap between "ranks" and "ascension" | [Systems](GAME_SYSTEMS.md) §4, GCD §4 | Confirms #66 |
| 99 | 2026-12-12 | GCD, Game Systems and Open Questions aligned with existing decisions: Khaeroth / Oblivion Rift / First Ones replace the old lore terms; sanctuaries replaced by Nexus areas that unlock through the campaign; open questions #46 and #49 closed (now part of the Mode 4 checklist) | AI Lead | Game Director | Consistency only; nothing new decided | GCD §2, §4, §5; [Systems](GAME_SYSTEMS.md) §4.1–4.2; [Open Questions](OPEN_QUESTIONS.md) | Replaces the sanctuary decision |
| 100 | 2026-12-13 | The example dungeon whose enemy affinity changes "by day or floor" is removed | AI Lead (audit) | Game Director | Conflicted with the no-timers / no-daily rule | [Combat Mechanics](COMBAT_MECHANICS.md) §1.8 | — |
| 101 | 2026-12-13 | The battle camera is always behind the player's team, looking toward the enemies | Game Director | Game Director | Matches the art references | GCD §6 | Replaces the "side-on view" |
| 102 | 2026-12-13 | The no-copying rule is removed: a study project, never sold or shared, so borrowing content from other games is allowed. The world, factions and champions designed so far stay as they are. Claude's own limit is recorded: it adapts mechanics and styles but designs original versions instead of recreating specific existing characters, art, names or levels | Game Director | Game Director | Personal study project | `CLAUDE.md` §0, GCD §1, `agents/GLOBAL_RULES.md`, agent specs, `.claude/agents/` | Replaces the "mechanics only, original content" rule |
| 103 | 2026-12-13 | `References/` is not saved in Git (ignored and removed from tracking); the files stay on this computer | Game Director | Game Director | Keep the reference images out of the repository | `.gitignore`, `References/Art/README.md` | — |
| 104 | 2026-12-13 | Recruiting corrupted champions by defeating and restoring them is removed | AI Lead (audit) | Game Director | No longer matched the Story Bible (enemies are the First Ones and their followers) | [Systems](GAME_SYSTEMS.md) §2.1 | — |
| 105 | 2026-12-13 | A samurai / Asian mythology faction is saved as a future idea | Game Director | Game Director | Matches a reference image with no current faction | [Version Plan](VERSION_PLAN.md), Later | — |
| 106 | 2026-12-13 | Audit fixes: corrected section links, closed question reference, project status, GCD roles, documents tables; reference images moved to their folders and renamed by the README's convention | AI Lead (audit) | Game Director | Consistency only; nothing new decided | GCD, Systems, Combat Mechanics, Risks, doc README, CLAUDE.md §0, `References/Art/` | — |
