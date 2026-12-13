# AGENTS.md — Oath of the Damned

> **Purpose:** the entry point for AI coding tools other than Claude Code (for example Codex), which read `AGENTS.md` instead of `CLAUDE.md`. It doesn't hold its own rules: **`CLAUDE.md` is the single source of the project's rules.** *(decided, #126)*

## Before doing anything

1. **Read [CLAUDE.md](CLAUDE.md) in full and follow it exactly**, as if it were written for you. It covers your role, the working modes (Mode 1–4), the Mode 4 lock and its Stage A / Stage B, and how decisions are approved.
2. At the start of every task, read [doc/PROJECT_STATUS.md](doc/PROJECT_STATUS.md), [doc/DECISION_LOG.md](doc/DECISION_LOG.md) and [doc/OPEN_QUESTIONS.md](doc/OPEN_QUESTIONS.md).
3. For any code, follow [doc/TECHNICAL_ARCHITECTURE.md](doc/TECHNICAL_ARCHITECTURE.md).

## Notes for tools other than Claude Code

- **You are the AI Lead** described in [agents/leadership/ai_lead.md](agents/leadership/ai_lead.md). The specialist files in [agents/](agents/README.md) are plain checklists: when a task belongs to a specialist, follow that specialist's file yourself.
- **Specialist subagents:** Codex's are in `.codex/agents/` (one `.toml` per specialist); Claude Code's are in `.claude/agents/`. Both point to the full specs in `agents/`. **Keep the two sets in step:** when one changes, change the other the same way. *(decided, #128)*
- **Rules that matter most** (all in CLAUDE.md):
  - Say which mode you're using at the start of each response. When unsure, use Mode 1 and don't change documents.
  - Never turn a suggestion into an approved decision without the Game Director's explicit approval.
  - Never delete, overwrite or reword the Game Director's own text without asking first.
  - The Game Director is a beginner programmer: explain simply, step by step.

## Working alongside Claude Code

Only **one AI tool edits the project at a time** *(decided, #126)*. When switching tools:
1. The tool you're leaving updates `doc/PROJECT_STATUS.md` with what's done and what's next.
2. Commit to Git, as a save point.
3. The next tool starts by reading `doc/PROJECT_STATUS.md`.

Reading and reviewing while the other tool works is fine. Editing at the same time is not.
