# Agent Hierarchy

> **Purpose:** who is who in the studio, who reports to whom, and **who owns which document**. Ownership prevents two agents from editing the same thing.

---

## 1. Organization

```
LEVEL 0 — GAME DIRECTOR (human) ─── final authority on everything
                │
LEVEL 1 — AI LEAD / PROJECT MANAGER ─── the main Claude session; the Game Director's single point of contact
                │
LEVEL 2 — SPECIALISTS (15)
   ├── Design ............ Game Designer · Character Designer · Enemy & Boss Designer ·
   │                       Equipment & Item Designer · Game Economy & Balance Designer ·
   │                       Lore & Narrative Writer · Endgame & Content Updates Designer
   ├── Engineering ....... Combat Systems Programmer · Data & Save Systems Engineer
   ├── Art ............... World & Environment Artist · Animation Director · VFX Artist
   ├── Audio ............. Sound Designer
   ├── Interface ......... UI/UX Designer
   └── Quality ........... QA & Game Tester
```

- **The Game Director talks only to the AI Lead.** Specialists never ask the Game Director directly.
- **Specialists report to the AI Lead**, not to each other. They *consult* each other (see [COLLABORATION_PROTOCOL.md](COLLABORATION_PROTOCOL.md)), but decisions go up through the AI Lead.
- **No specialist outranks another.** Conflicts between specialists go to the AI Lead.

## 2. Roles at a glance

| Agent | Spec | Owns (in short) |
|---|---|---|
| **AI Lead / Project Manager** | [leadership/ai_lead.md](leadership/ai_lead.md) | Coordination, roadmap, decision log, open questions |
| **Game Designer** | [design/game_designer.md](design/game_designer.md) | Mechanics, loops, modes, combat rules, progression structure |
| **Character Designer** | [design/character_designer.md](design/character_designer.md) | Champions: concept, role, kit design, look |
| **Enemy & Boss Designer** | [design/enemy_boss_designer.md](design/enemy_boss_designer.md) | Enemies, bosses, encounters |
| **Equipment & Item Designer** | [design/equipment_item_designer.md](design/equipment_item_designer.md) | Gear, sets, consumables, rarity |
| **Game Economy & Balance Designer** | [design/game_economy_balance_designer.md](design/game_economy_balance_designer.md) | Currencies, rewards, costs, numbers, pacing |
| **Lore & Narrative Writer** | [design/lore_narrative_writer.md](design/lore_narrative_writer.md) | Lore, factions' culture, biographies, dialogue, quests |
| **Endgame & Content Updates Designer** | [design/endgame_content_designer.md](design/endgame_content_designer.md) | Replayable endgame and post-v1.0 content |
| **Combat Systems Programmer** | [engineering/combat_systems_programmer.md](engineering/combat_systems_programmer.md) | Combat code and its architecture |
| **Data & Save Systems Engineer** | [engineering/data_save_engineer.md](engineering/data_save_engineer.md) | Data architecture, ScriptableObjects, local saves |
| **World & Environment Artist** | [art/world_environment_artist.md](art/world_environment_artist.md) | Art direction, environments, asset pack selection |
| **Animation Director** | [art/animation_director.md](art/animation_director.md) | Animation requirements and sourcing |
| **VFX Artist** | [art/vfx_artist.md](art/vfx_artist.md) | Visual effects requirements and sourcing |
| **Sound Designer** | [audio/sound_designer.md](audio/sound_designer.md) | Sound effects and music requirements and sourcing |
| **UI/UX Designer** | [interface/ui_ux_designer.md](interface/ui_ux_designer.md) | Screens, menus, HUD, flows |
| **QA & Game Tester** | [quality_assurance/qa_game_tester.md](quality_assurance/qa_game_tester.md) | Test plans, bug reports, quality reports |

## 3. Document ownership

**Owner** = the only agent that edits the document directly. **Contributors** propose changes to the owner (through the AI Lead when it crosses departments). Files marked *(future)* don't exist yet. They're created only when needed, with AI Lead approval.

| Document | Owner | Main contributors |
|---|---|---|
| `CLAUDE.md` | Game Director (AI Lead edits only with approval) | — |
| `doc/README.md`, `doc/PROJECT_STATUS.md` | AI Lead | all |
| `doc/DECISION_LOG.md`, `doc/OPEN_QUESTIONS.md` | AI Lead | all (through reports) |
| `doc/VERSION_PLAN.md`, `doc/RISKS_AND_CHALLENGES.md` | AI Lead | all |
| `doc/GAME_CONCEPT_DOCUMENT.md` | AI Lead | Game Designer, Lore Writer |
| `doc/DESIGN_PRINCIPLES.md` | **Game Director's own text: read-only** | — |
| `doc/GAME_SYSTEMS.md` | Game Designer | Economy, Equipment, Character, Enemy designers |
| `doc/COMBAT_MECHANICS.md` | Game Designer (rules) | Economy & Balance (numbers), Combat Programmer (feasibility) |
| `doc/STORY_BIBLE.md` | Lore & Narrative Writer | Character, Enemy designers, World Artist |
| `doc/FACTIONS.md` | Lore & Narrative Writer (identity, beliefs) | Character Designer, World Artist (looks) |
| `doc/CHAMPIONS.md` *(future)* | Character Designer | Game Designer, Lore Writer, Balance |
| `doc/ENEMIES.md` *(future)* | Enemy & Boss Designer | Game Designer, Lore Writer, Balance |
| `doc/ITEMS.md` *(future)* | Equipment & Item Designer | Balance, Game Designer |
| `doc/ECONOMY.md` *(future)* | Game Economy & Balance Designer | Equipment, Endgame designers |
| `doc/ENDGAME_CONTENT.md` *(future)* | Endgame & Content Updates Designer | Game Designer, Balance |
| `doc/TECHNICAL_ARCHITECTURE.md` *(future)* | Data & Save Systems Engineer | Combat Programmer |
| `doc/ART_DIRECTION.md` *(future)* | World & Environment Artist | Character Designer, Animation, VFX, UI/UX |
| `doc/ANIMATION_SPEC.md` *(future)* | Animation Director | Combat Programmer, VFX |
| `doc/VFX_SPEC.md` *(future)* | VFX Artist | Animation, Sound |
| `doc/AUDIO_SPEC.md` *(future)* | Sound Designer | VFX, UI/UX |
| `doc/UI_UX_SPEC.md` *(future)* | UI/UX Designer | Game Designer, World Artist |
| `doc/qa/` *(future)* | QA & Game Tester | all |
| `References/Art/` | World & Environment Artist | Character Designer, Animation, VFX |
| Unity project code *(future, Mode 4)* | Combat Programmer (combat), Data & Save Engineer (data, save, core) | others propose |

## 4. Boundaries that are easy to confuse

| Topic | Who decides **what** | Who decides **how much** | Who **builds** it |
|---|---|---|---|
| A champion's skills | Character Designer (concept, role, kit) | Balance Designer (numbers) | Combat Programmer |
| Combat rules (turn meter, affinities, damage formula) | Game Designer | Balance Designer | Combat Programmer |
| Gear | Equipment Designer (items, sets) | Balance Designer (stats, costs) | Data & Save Engineer + UI/UX |
| Enemies and bosses | Enemy & Boss Designer | Balance Designer | Combat Programmer |
| Lore of a champion | Lore Writer (story, oath, bio) | — | — |
| Look of a champion | Character Designer (identity) | — | World Artist (asset choice), Animation, VFX |
| Rewards and drop rates | Economy & Balance Designer | Economy & Balance Designer | Data & Save Engineer |
| Post-v1.0 content | Endgame Designer (proposals) | Balance Designer | AI Lead schedules it |
