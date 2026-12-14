# Oath of the Damned — Documentation Index

> **Purpose of this document:** the **map of the documentation.** It lists every document, what it's for, and the order to read them in. Start here.

---

## Documents

| Document | Purpose | Answers |
|---|---|---|
| [GAME_CONCEPT_DOCUMENT.md](GAME_CONCEPT_DOCUMENT.md) | The big picture: genre, pillars, player fantasy, core loop, art direction, scope | *What is this game?* |
| [DESIGN_PRINCIPLES.md](DESIGN_PRINCIPLES.md) | The Game Director's design philosophy: vision, pillars, and principles for progression, acquisition, combat, factions and heroes | *What rules must every design follow?* |
| [RISKS_AND_CHALLENGES.md](RISKS_AND_CHALLENGES.md) | The biggest development challenges (3D assets, balance, integration, content) and how to handle each | *What could stop the game being finished?* |
| [GAME_SYSTEMS.md](GAME_SYSTEMS.md) | How every gameplay system works: combat, stats, affinities, champions, progression, gear, modes | *How does it work?* |
| [COMBAT_MECHANICS.md](COMBAT_MECHANICS.md) | The exact rules and math of combat: affinity effects, damage formula, critical hits, turn meter, debuff chances | *How exactly does it calculate?* |
| [STORY_BIBLE.md](STORY_BIBLE.md) | The world and its lore: cosmology, the Bearer, oaths, enemies, the Nexus, the four groups | *What's the story?* |
| [FACTIONS.md](FACTIONS.md) | The 16 factions: archetype, identity, look, affinities, element theme | *Who are the factions?* |
| [CHAMPIONS.md](CHAMPIONS.md) | Starting roster, Endura, oaths, stats and 16 preliminary abilities | *Who can I play and how do they work together?* |
| [ENEMIES.md](ENEMIES.md) | Drowned Legion stats, abilities, priorities and waves | *What does the team face?* |
| [ART_DIRECTION.md](ART_DIRECTION.md) | Stage B character concepts and first model checks | *How should Il-Mec and the Legionary read in combat?* |
| [Phase 5 study](qa/PHASE_5.md) | Unity test results and exploratory simulation | *How do gear and tactics affect encounter pacing?* |
| [TECHNICAL_ARCHITECTURE.md](TECHNICAL_ARCHITECTURE.md) | How the code will be organized: technical choices, layers, systems, data, testing, saving, build order | *How will it be built?* |
| [VERSION_PLAN.md](VERSION_PLAN.md) | What gets built in each version, with "Done when" checklists | *What am I building now?* |
| [PROJECT_STATUS.md](PROJECT_STATUS.md) | A short snapshot of where the project is right now | *Where are we, and what's next?* |
| [OPEN_QUESTIONS.md](OPEN_QUESTIONS.md) | Everything not decided yet, sorted by priority | *What's still undecided?* |
| [DECISION_LOG.md](DECISION_LOG.md) | Every decision made, with its date | *What did we decide, and when?* |

## Reading order
1. Game Concept Document → 2. Design Principles → 3. Story Bible → 4. Factions → 5. Game Systems → 6. Combat Mechanics → 7. Champions → 8. Technical Architecture → 9. Version Plan

## Workflow
1. Discuss a topic.
2. Write the result into the document it belongs to.
3. Record each decision in **DECISION_LOG.md**.
4. Remove answered questions from **OPEN_QUESTIONS.md**, and add new ones there.

## Rules
- **Only items marked *(decided)* or recorded in DECISION_LOG.md are approved.** Claude's suggestions are marked **[PROPOSAL]** until the Game Director approves them.
- **Original source material is never deleted or overwritten without asking the Game Director first.**

## Other folders and files
- `../CLAUDE.md`: how Claude works on this project: role, working modes (Analysis, Design, Documentation, Implementation) and workflow
- `../AGENTS.md`: entry point for other AI tools (for example Codex): points them to CLAUDE.md, and says only one AI tool edits at a time
- `../agents/`: the AI Game Development Team: the AI Lead and 15 specialists, their rules and workflows (see `../agents/README.md`)
