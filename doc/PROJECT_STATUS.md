# Project Status

> **Purpose:** a short snapshot of **where the project is right now**. Every agent reads it at the start of every task. The AI Lead keeps it current. Details live in the other documents; this page only points to them.

**Last updated:** 2026-12-13

---

## Phase
**Stage A implementation.** Steps 1–7 complete. The Stat Calculator, direct damage, turn order and effects now work together in one text encounter. All 105 Unity EditMode cases passed in an isolated 6000.7.0f1 copy.

**Run the demo:** Unity menu Oath → Run Text Battle. Read the Console with Collapse disabled. Seed 125 gave a victory after 59 turns with three survivors. The editor tool uses temporary skills and three test enemies cloned from the test profiles. Its automatic choices are for demonstration only. The core pauses for each choice. No scene changes or permanent champion designs.

**Implementation note:** exact halves currently round up for positive damage. Affinities stay disabled for v0.0.1. The caller supplies the matchup when testing affinity modifiers. Weak Hits block attached debuffs. The demo uses target maximum HP for percentage healing. Passive triggers await hero design.

**Next:** Mode 2 design for open questions 1 and 2. Stage B stays locked until the four heroes, three enemy types and boss are decided. Current target: **v0.0.1** (see [VERSION_PLAN.md](VERSION_PLAN.md)).

## Mode 4 lock (from `CLAUDE.md` §10)
- [ ] Art references collected and an asset pack shortlist chosen *(set aside until phase 5, #107)*
- [x] `TECHNICAL_ARCHITECTURE.md` written and approved (risk C) *(#124)*
- [ ] Technical setup done: Git, VS Code, the Unity project, Claude Code *(Unity project and Git confirmed. Full tool integration still to verify.)*
- [ ] The 🔴 v0.0.1 design items decided: heroes, enemies and boss, damage formula, buffs and debuffs, equipment

## Recently done
- #125–127. Stage A is open for text combat with test champions. Unity 6000.7.0f1 URP lives in Game/. Only one AI tool edits at a time. Update this page and commit before switching.
- #128. Codex and Claude Code each have 15 matching specialists.
- #129. Template package cleanup committed, including the resolved lock (7a98575). Pipeline stays. Cinemachine waits for Stage B.
- #130. Champions store level-60 stats. Question 45 closed by #117 and #124.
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
- Resistance markers and the critical example corrected. See Combat Mechanics §§2.4 and 5.2.
- Still [TBD], not inconsistencies: per-faction oaths (#56).

## Where to look
Decisions: [DECISION_LOG.md](DECISION_LOG.md) · Open questions: [OPEN_QUESTIONS.md](OPEN_QUESTIONS.md) · All documents: [README.md](README.md)
