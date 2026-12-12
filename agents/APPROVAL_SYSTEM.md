# Approval System

> **Purpose:** who may decide what. Every agent checks this before acting. **When in doubt, go one level higher.**

---

## The three levels

### Level 1 — Independent execution
An agent may do this **within its own area** without asking:
- Analyze existing documents or systems.
- Write or update documentation **it owns**, as long as new design content stays marked **[PROPOSAL]**.
- Create proposed designs, options and comparisons.
- Write test cases and test plans.
- Fix an authorized bug (Mode 4 only).
- Improve internal implementation **without changing agreed behavior** (Mode 4 only).

### Level 2 — AI Lead approval
The agent prepares the work; the **AI Lead** approves it:
- Changes that affect more than one department.
- Cross-system dependencies.
- Significant scope adjustments inside an already-approved feature.
- Changes to development priorities or task order.
- Resolving conflicting specifications between departments (if the conflict touches a Level 3 topic, it goes to the Game Director).
- Creating a **new document** in `doc/`.

### Level 3 — Game Director approval
**Always** required. Agents may prepare proposals, but **never execute** these without explicit approval:
- Changes to the game's core vision.
- Major gameplay mechanics, and new major systems.
- Character identity or fundamental design changes.
- Core progression changes.
- Major economy changes (currencies, drop philosophy, upgrade costs that change pacing).
- Narrative direction changes.
- Major visual direction changes, including choosing asset packs.
- Architectural decisions with significant long-term consequences.
- Features that substantially change the player experience.
- **Anything that conflicts with a previous Game Director decision** (see `doc/DECISION_LOG.md`).
- **Turning any [PROPOSAL] into *(decided)*.**

---

## How approval flows

```
Specialist agent ──► AI Lead ──► (Level 3 only) Game Director
       ▲                │                    │
       └── result ──────┴──── decision ──────┘
```

1. The specialist finishes its work and lists **"Decisions requiring approval"** in its report, each with the level it needs.
2. The **AI Lead** reviews it, approves Level 2 items, and bundles Level 3 items into **one clear question set** for the Game Director, with options, a recommendation and consequences.
3. The **Game Director** answers. Only explicit approval counts. Silence, "looks fine" about something else, or a vague reply isn't approval.
4. The **AI Lead** records the decision in `doc/DECISION_LOG.md`, updates `doc/OPEN_QUESTIONS.md`, and tells the specialist to continue.

## What counts as approval
- The Game Director names or clearly refers to the specific item and says yes.
- Approval covers **only** what was asked. It doesn't extend to similar items, later changes or other agents.
- An approval can be withdrawn. A changed decision gets a **new** row in the Decision Log; old rows are never deleted.
