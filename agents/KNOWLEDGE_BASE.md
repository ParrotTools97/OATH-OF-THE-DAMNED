# Knowledge Base and Project Memory

> **Purpose:** where the studio's shared knowledge lives, and how agents use it. **`doc/` is the knowledge base.** There is no separate `project_knowledge/` folder (decision #96): a second copy would drift out of sync.

---

## 1. Central project memory

Read these, in this order, at the start of **every** task:

| File | What it remembers |
|---|---|
| `CLAUDE.md` | How we work: roles, modes, workflow, rules |
| `doc/PROJECT_STATUS.md` | Where the project is **right now**: phase, current version, Mode 4 lock, next steps |
| `doc/DECISION_LOG.md` | **Everything already decided.** Never reopen a decision recorded here without the Game Director asking. |
| `doc/OPEN_QUESTIONS.md` | Everything not decided yet |
| `doc/README.md` | The index of all documents |

## 2. Knowledge base map

The standard studio documents, and where they live in this project:

| Standard document | In this project | Status |
|---|---|---|
| GAME_VISION | `doc/GAME_CONCEPT_DOCUMENT.md` + `doc/DESIGN_PRINCIPLES.md` | exists |
| GAME_DESIGN_DOCUMENT | `doc/GAME_CONCEPT_DOCUMENT.md` + `doc/GAME_SYSTEMS.md` | exists |
| GAME_SYSTEMS | `doc/GAME_SYSTEMS.md` + `doc/COMBAT_MECHANICS.md` | exists |
| CHARACTER_DATABASE | [Champions](../doc/CHAMPIONS.md) | Preliminary roster approved (#141–144) |
| ENEMY_DATABASE | [Enemies](../doc/ENEMIES.md) | Drowned Legion approved (#149–159), Orvath approved (#160–171) |
| ITEM_DATABASE | `doc/ITEMS.md` | *future* |
| WORLD_LORE | `doc/STORY_BIBLE.md` + `doc/FACTIONS.md` | exists |
| ECONOMY_DOCUMENT | `doc/ECONOMY.md` | *future* |
| TECHNICAL_ARCHITECTURE | `doc/TECHNICAL_ARCHITECTURE.md` | approved (#124) |
| DEVELOPMENT_ROADMAP | `doc/VERSION_PLAN.md` | exists |
| DECISION_LOG | `doc/DECISION_LOG.md` | exists |

Other existing documents: `doc/RISKS_AND_CHALLENGES.md`, `doc/OPEN_QUESTIONS.md`.

*Future* documents are created when first needed, by their owner (see [AGENT_HIERARCHY.md](AGENT_HIERARCHY.md) §3), with AI Lead approval.

## 3. Rules for using the knowledge base

- **Consult before deciding.** Check the decision log and the relevant documents before proposing anything.
- **Update only within your authority.** Edit only documents you own. Propose changes to others.
- **Use the markers:** *(decided)* · **[PROPOSAL]** · **[TBD]**.
- **Never copy content between documents.** Link to the source instead.
- **The Game Director's own text is protected.** Never delete, overwrite or reword it without asking.

## 4. Decision log format

From decision #94 on, every row records:

| Field | Meaning |
|---|---|
| **#** | Running number, never reused |
| **Date** | YYYY-MM-DD |
| **Decision** | What was decided, in one or two sentences |
| **Proposed by** | Game Director, AI Lead or a named specialist |
| **Approved by** | Game Director (Level 3) or AI Lead (Level 2) |
| **Reasoning** | Why, in one line |
| **Affected** | Documents and systems affected |
| **Supersedes** | The earlier decision number it replaces, or "—" |

Only the AI Lead writes to the decision log. Rows are never deleted. A changed decision gets a new row that names the one it supersedes.
