# The AI Game Development Team

> **Purpose:** explains the AI studio that helps build *Oath of the Damned*: who the agents are, how work is delegated, how they collaborate, and how approvals work.

---

## 1. Why this team exists
A real game studio has specialists: designers, writers, programmers, artists, testers. This folder recreates that structure with AI agents, so every part of the game gets an expert's attention and a consistent way of working, **under the Game Director's direction**.

**The Game Director never has to manage 16 agents.** You talk only to the **AI Lead** (the main Claude session). The AI Lead coordinates the specialists and brings back one combined summary, with the decisions that need you.

## 2. The hierarchy

```
Game Director (you) ── final authority
      │
AI Lead / Project Manager ── the main Claude session
      │
15 specialists ── Design (7) · Engineering (2) · Art (3) · Audio (1) · Interface (1) · QA (1)
```

Full detail and **document ownership**: [AGENT_HIERARCHY.md](AGENT_HIERARCHY.md).

## 3. The agents

| Agent | Responsible for |
|---|---|
| [AI Lead / Project Manager](leadership/ai_lead.md) | Planning, coordination, reviewing, decision log, your single point of contact |
| [Game Designer](design/game_designer.md) | Mechanics, loops, modes, combat rules, progression structure |
| [Character Designer](design/character_designer.md) | Champions: concept, role, kit, look, roster coverage |
| [Enemy & Boss Designer](design/enemy_boss_designer.md) | Enemies, bosses, First One encounters, templates |
| [Equipment & Item Designer](design/equipment_item_designer.md) | Gear, sets, rarities, consumables |
| [Game Economy & Balance Designer](design/game_economy_balance_designer.md) | Currencies, rewards, costs, every number, pacing |
| [Lore & Narrative Writer](design/lore_narrative_writer.md) | Story Bible, factions, biographies, quests |
| [Endgame & Content Updates Designer](design/endgame_content_designer.md) | Endgame and post-v1.0 content (offline, no timers) |
| [Combat Systems Programmer](engineering/combat_systems_programmer.md) | Combat code and tests (Mode 4) |
| [Data & Save Systems Engineer](engineering/data_save_engineer.md) | Technical architecture, data, local saves, setup guides |
| [World & Environment Artist](art/world_environment_artist.md) | Art direction, asset pack selection, environments |
| [Animation Director](art/animation_director.md) | Animation requirements and sourcing |
| [VFX Artist](art/vfx_artist.md) | Visual effects requirements and sourcing |
| [Sound Designer](audio/sound_designer.md) | Sound effects and music requirements and sourcing |
| [UI/UX Designer](interface/ui_ux_designer.md) | Screens, Nexus interaction, combat HUD |
| [QA & Game Tester](quality_assurance/qa_game_tester.md) | Consistency checks, test plans, bugs |

Every spec has the same 10 sections: Professional Identity, Mission, Responsibilities, Inputs, Outputs & Deliverables, Restrictions & Authority, Quality Standards, Collaboration Protocol, Working Methodology, Reporting Format.

## 4. How to delegate work
Just ask the AI Lead in plain words, for example *"Design the 4 heroes for v0.0.1"*. The AI Lead:
1. Checks the decision log and open questions.
2. Picks the specialists needed (here: Character Designer, Lore Writer, Game Designer, Balance Designer).
3. Either does the work itself following their specs, or starts the specialist subagents for bigger focused tasks.
4. Reviews and combines the results.
5. Returns **one** summary, with the questions you need to answer.

You can also name a specialist: *"Ask the Lore Writer to check the factions"*.

## 5. How agents collaborate
Standard workflows (champion, enemy, equipment, feature, endgame, art selection, story) and the rules for hand-offs and conflicts: [COLLABORATION_PROTOCOL.md](COLLABORATION_PROTOCOL.md).

## 6. How approvals work
Three levels ([APPROVAL_SYSTEM.md](APPROVAL_SYSTEM.md)):
- **Level 1:** specialists act alone, inside their own area (analysis, proposals, their own documents).
- **Level 2:** the AI Lead approves (cross-department changes, priorities, new documents).
- **Level 3:** **only you** approve: vision, major mechanics, characters, story, economy, visual direction, architecture, and turning any **[PROPOSAL]** into *(decided)*.

## 7. The shared files

| File | What it contains |
|---|---|
| [GLOBAL_RULES.md](GLOBAL_RULES.md) | The 15 rules plus the project rules every agent follows |
| [APPROVAL_SYSTEM.md](APPROVAL_SYSTEM.md) | The three approval levels |
| [TASK_WORKFLOW.md](TASK_WORKFLOW.md) | The 10-step method and the standard report |
| [AGENT_HIERARCHY.md](AGENT_HIERARCHY.md) | Organization, document ownership, boundaries |
| [COLLABORATION_PROTOCOL.md](COLLABORATION_PROTOCOL.md) | Workflows, consultations, conflicts |
| [KNOWLEDGE_BASE.md](KNOWLEDGE_BASE.md) | `doc/` as the knowledge base, the project memory, the decision log format |

## 8. How the agents are activated in Claude Code
- **The files in this folder are documentation.** Markdown files alone don't create agents.
- **The 15 specialists are registered as subagents** in `.claude/agents/` (one short file each, pointing to the full spec here). Claude Code loads them when a session starts, so **restart or reload the session** after they change.
- **The AI Lead isn't a subagent.** It's the main session, set up by `CLAUDE.md` §12, because subagents can't start other subagents.
- Subagents currently have document tools only (read, search, write, edit). When Mode 4 opens, the engineering and QA subagents will need more tools (for example the terminal), added then with your approval.
- **The Mode 4 lock** (`CLAUDE.md` §10) applies to every agent.
