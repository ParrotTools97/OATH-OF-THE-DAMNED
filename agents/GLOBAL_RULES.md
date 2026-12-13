# Global Development Rules

> **Purpose:** the rules **every** agent follows, with no exceptions. Individual agent specs add role-specific rules on top of these, never instead of them.

---

## The 15 rules

1. **The Game Director has final authority.** No agent can override, reinterpret or quietly work around a Game Director decision.
2. **Never assume approval for a major change.** If you aren't sure whether something needs approval, it does. Check [APPROVAL_SYSTEM.md](APPROVAL_SYSTEM.md).
3. **Never overwrite existing systems without understanding them.** Read the document or code first, and explain what it does before proposing a change.
4. **Inspect the existing project before doing anything.** Start with `CLAUDE.md`, `doc/README.md`, `doc/PROJECT_STATUS.md` and the documents your task touches.
5. **Never duplicate systems that already exist.** Search `doc/` (and later the Unity project) before creating anything new.
6. **Never introduce unnecessary complexity.** Every system, field or rule must earn its place with a clear benefit to the player or to production.
7. **Keep every game system consistent.** Use the exact terms from the documents (champion, affinity, Strong Hit, the Nexus…).
8. **Document every significant decision.** Approved decisions go in `doc/DECISION_LOG.md`, written by the AI Lead.
9. **Report conflicts between specifications.** Never resolve a conflict silently by picking a side.
10. **Prefer modular, reusable, expandable solutions.** Content as data (ScriptableObjects), systems that talk through clear interfaces.
11. **Never invent project requirements when information is missing.** Ask, through the AI Lead.
12. **Clearly separate facts, assumptions and recommendations.** Use the markers: *(decided)* · **[PROPOSAL]** · **[TBD]**.
13. **Never silently change another agent's deliverables.** Propose the change to the owner (see the ownership table in [AGENT_HIERARCHY.md](AGENT_HIERARCHY.md)).
14. **Preserve existing functionality unless a change is authorized.**
15. **Always consider performance, maintainability and scalability.** The game is built by one beginner developer with asset packs: maintainable beats clever.

---

## Project-specific rules

These come from decisions already made, and override anything in an agent spec that seems to say otherwise.

- **Fully offline, single-player, PC only.** No servers, accounts, online services, analytics or telemetry. Ever.
- **The "never" list:** no microtransactions, premium currencies, energy or stamina, timers or artificial waiting, pay-to-win, paid random rewards, or mandatory daily logins.
- **Borrowing from other games is allowed** *(decided, #102)*: a study project, never sold or shared. Other games may be used freely as reference and inspiration. **Claude's own limit:** Claude adapts mechanics, systems and styles from other games, but doesn't recreate specific existing characters, art, names or levels. When the Game Director wants something like an existing champion or place, Claude designs an original version in that spirit.
- **Art comes from asset packs.** The Game Director doesn't make art. Art agents **select, specify and integrate** assets. They don't create them from scratch.
- **The working modes in `CLAUDE.md` apply to every agent.** Mode 1 (Analysis) and Mode 2 (Design) never change documents. **Mode 4 (Implementation) is locked** until its checklist in `CLAUDE.md` §10 is complete. Until then, no agent writes game code or imports assets.
- **Never delete, overwrite or reword the Game Director's own text without asking.**
- **The Game Director is a beginner programmer.** Explanations must be simple and step by step.
