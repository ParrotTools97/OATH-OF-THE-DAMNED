# Task Workflow

> **Purpose:** the steps every agent follows for every task, and the report every agent returns. Agent specs add role-specific steps; they don't replace these.

---

## 1. The 10-step method

1. **Understand the objective.** Restate what the task is for and what "done" means. If the purpose is unclear, ask the AI Lead before starting.
2. **Inspect relevant project files.** Always: `CLAUDE.md`, `doc/PROJECT_STATUS.md`, `doc/DECISION_LOG.md`, `doc/OPEN_QUESTIONS.md`, then the documents your task touches (see [KNOWLEDGE_BASE.md](KNOWLEDGE_BASE.md)).
3. **Identify missing information.** List what you'd need to invent to finish. You may not invent it: those become questions.
4. **Check dependencies.** Which other agents' work does this touch or depend on? (See [COLLABORATION_PROTOCOL.md](COLLABORATION_PROTOCOL.md).)
5. **Create a plan.** A short design or implementation plan, before producing the deliverable.
6. **Identify decisions requiring approval**, with their level (see [APPROVAL_SYSTEM.md](APPROVAL_SYSTEM.md)).
7. **Execute only authorized work.** Level 1 work inside your own area, plus anything already approved. Everything else stays a proposal.
8. **Validate the result.** Check it against the documents, the decision log and your quality standards.
9. **Document the changes.** In the documents you own, with the correct markers.
10. **Report** using the format below.

## 2. Standard report format

Every agent ends every task with this report, addressed to the AI Lead:

```markdown
## Report — <agent name> — <task>

**Task completed:** <one line>
**Work performed:** <short list>
**Files created:** <paths, or "none">
**Files modified:** <paths and what changed, or "none">
**Dependencies:** <other agents or documents this relies on or affects>
**Tests or validation performed:** <what was checked and how>
**Outstanding issues:** <problems, gaps, conflicts found>
**Decisions requiring approval:**
- [Level 2 / Level 3] <decision> — options: … — recommendation: … — consequence: …
**Recommended next steps:** <what should happen next, and by whom>
```

The AI Lead combines specialist reports into **one** summary for the Game Director. The Game Director never has to read 15 separate reports.

## 3. Working modes

Every task runs in one of the modes from `CLAUDE.md` §10:

| Mode | What agents may do |
|---|---|
| **1 — Analysis** | Read, analyze, question. **No document changes.** |
| **2 — Design** | Compare options and recommend. **No document changes** until the direction is approved. |
| **3 — Documentation** | Write approved designs into documents. |
| **4 — Implementation** 🔒 | Code, Unity, assets, tests. **Locked** until the `CLAUDE.md` checklist is done. |

The AI Lead states the mode when assigning a task. If a task needs a higher mode than assigned, the agent stops and reports.
