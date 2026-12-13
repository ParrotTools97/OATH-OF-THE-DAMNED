# Project Status

> **Purpose:** a short snapshot of **where the project is right now**. Every agent reads it at the start of every task. The AI Lead keeps it current. Details live in the other documents; this page only points to them.

**Last updated:** 2026-12-13

---

## Phase
**Game design and documentation.** No code yet. Current target: **v0.0.1** (see [VERSION_PLAN.md](VERSION_PLAN.md)).

## Mode 4 lock (from `CLAUDE.md` §10)
- [ ] Art references collected and an asset pack shortlist chosen *(set aside until phase 5, #107)*
- [x] `TECHNICAL_ARCHITECTURE.md` written and approved (risk C) *(#124)*
- [ ] Technical setup done: Git, VS Code, the Unity project, Claude Code *(Git repository exists)*
- [ ] The 🔴 v0.0.1 design items decided: heroes, enemies and boss, damage formula, buffs and debuffs, equipment

## Recently done
- Repository audit; fixes and decisions #100–#106 (camera behind the team, borrowing from other games allowed, `References/` out of Git).
- The AI Game Development Team created (`agents/`, `.claude/agents/`). Decisions #94–#97.

## Next steps (phase order, decision #107)
1. ~~**Combat math**~~ *(done, #108–#112)*: damage formula, base stats, turn meter, v0.0.1 buffs and debuffs, v0.0.1 equipment.
2. ~~**Review open proposals**~~ *(done, #113–#120)*: FACTIONS and RISKS.
3. ~~**`TECHNICAL_ARCHITECTURE.md`**~~ *(done, #121–#124)* (Data & Save Systems Engineer), for the Mode 4 checklist.
4. **Heroes, enemies and the boss:** abilities and identity first; final looks come from the asset packs.
4b. **Mode 4 Stage A** *(open, #125)*: the rules engine (architecture steps 1–7) with test champions, in `Game/`.
5. **Art direction and asset pack shortlist**, then **learning Unity and Blender** step by step.

## Known inconsistencies
- None open (last audit: 2026-12-13).
- Still [TBD], not inconsistencies: per-faction oaths (#56).

## Where to look
Decisions: [DECISION_LOG.md](DECISION_LOG.md) · Open questions: [OPEN_QUESTIONS.md](OPEN_QUESTIONS.md) · All documents: [README.md](README.md)
