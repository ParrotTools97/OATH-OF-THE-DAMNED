# Project Status

> **Purpose:** a short snapshot of **where the project is right now**. Every agent reads it at the start of every task. The AI Lead keeps it current. Details live in the other documents; this page only points to them.

**Last updated:** 2026-12-14

---

## Phase
**Stage B.2.5 — Hydra environment.** Three spectral flames, low mist, pulsing shoreline light and moving caustics surround the empty platform. The two waves, running transitions and boss are planned (#187–189). Open `Assets/_Game/Scenes/HydraBattlePreview.unity` and press Play. The stationary camera uses the scene's HydraGrade profile for bloom, contrast, saturation, neutral tonemapping and vignette. The stone responds to the directional light, soft shadows and PC renderer ambient occlusion. Water reflects visible opaque geometry and falls back to animated sheen outside the screen. The eight formation markers remain empty. Character lighting and performance at target resolution still need evaluation. The imported resources stay local. See [restoration instructions](../Game/PREVIEW_ASSETS.md). The automatic Cinemachine system and future balance editor are approved but unbuilt (#183–186).

**Stage B.1 — playable duel.** The [Endura visual direction](ART_DIRECTION.md) is approved (#179). The free Modular Fantasy knight (#181) is integrated with materials, a Humanoid rig and animations. Il-Mec and the Drowned Legionary each have a separate preview. Their models and the encounter remain provisional.

**Play the duel.** In Unity open `Assets/LegionaryLocal/BattlePreview.unity` and press Play. The Legionary moves first. On Il-Mec’s turn use 1, 2 or 3. Press R after victory or defeat to replay. Play mode checks covered both outcomes and replay. The full four-hero dungeon currently runs in simulation.

**Restoring the previews.** Git tracks the scenes, original animation, scripts and VFX setup (#182). Restore the excluded models, clips and textures with their metadata using the [local asset guide](../Game/PREVIEW_ASSETS.md).

**Stage A implementation.** Steps 1–7 and the Endura text simulation are working. All 113 Unity EditMode tests passed in an isolated 6000.7.0f1 project, including 600 dungeon runs.

**Run Endura** — Open Game/ in Unity and choose Oath → Endura → Run dungeon. Disable Console Collapse. Compare 100 seeds runs six scenarios. The Inspector asset at Assets/_Game/Data/Stages/STAGE_Endura.asset references the four champions, equipment and four encounters. Oath → Run Text Battle remains the original test-only encounter.

**Implementation note** — Turn choices remain separate from the rules engine. The simulation uses scripted policies. Real player controls, rendering and animations belong to Stage B. Affinities stay disabled for v0.0.1.

**Phase 2 complete.** [Four champions and 16 preliminary abilities](CHAMPIONS.md) approved for simulation (#141–148). Interaction rules approved (#172).

**Phase 3 complete.** [The Drowned Legion](ENEMIES.md) and three waves approved for simulation (#149–159). Centurion protection condition approved (#173).

**Phase 4 complete.** [Orvath](ENEMIES.md) approved for simulation (#160–171).

**Phase 5 simulation complete.** [Unity results](qa/PHASE_5.md) confirm the equipped party can win on basics alone. Preserve current values for visual prototyping and revisit difficulty after playtesting (#176–177).

## Stage B checklist
- [x] Review model sources and test the first pair in Unity.
- [x] Connect the playable duel to the combat engine, animations and visual effects.
- [ ] Complete the equipment screen and playable four-hero dungeon.
- [x] `TECHNICAL_ARCHITECTURE.md` written and approved (risk C) *(#124)*
- [ ] Technical setup done: Git, VS Code, the Unity project, Claude Code *(Unity project and Git confirmed. Full tool integration still to verify.)*
- [x] Preliminary roster, boss, combat mechanics and equipment approved and simulated.

## Recently done
- #125–127. Stage A established text combat with test champions. Unity 6000.7.0f1 URP lives in Game/. Only one AI tool edits at a time. Update this page and commit before switching.
- #128. Codex and Claude Code each have 15 matching specialists.
- #129. Template package cleanup committed, including the resolved lock (7a98575). Pipeline stays. Cinemachine waits for Stage B.
- #130. Champions store level-60 stats. Question 45 closed by #117 and #124.
- Repository audit; fixes and decisions #100–#106 (camera behind the team, borrowing from other games allowed, `References/` out of Git).
- The AI Game Development Team created (`agents/`, `.claude/agents/`). Decisions #94–#97.

## Next steps (phase order, decision #107)
1. ~~**Combat math**~~ *(done, #108–#112)*: damage formula, base stats, turn meter, v0.0.1 buffs and debuffs, v0.0.1 equipment.
2. ~~**Review open proposals**~~ *(done, #113–#120)*: FACTIONS and RISKS.
3. ~~**`TECHNICAL_ARCHITECTURE.md`**~~ *(done, #121–#124)* (Data & Save Systems Engineer), for the Mode 4 checklist.
4. **Roster and boss** — Approved as editable prototype content.
4b. **Stage A extension** — Unity simulation completed.
5. **Visual identity and playable prototype** — The first animated encounter works. The [version checklist](VERSION_PLAN.md) tracks the remaining playable dungeon work. Unity CLI 1.3.0 and Blender 5.3 are installed.

## Known inconsistencies
- Resistance markers and the critical example corrected. See Combat Mechanics §§2.4 and 5.2.
- Still [TBD], not inconsistencies: per-faction oaths (#56).

## Where to look
Decisions: [DECISION_LOG.md](DECISION_LOG.md) · Open questions: [OPEN_QUESTIONS.md](OPEN_QUESTIONS.md) · All documents: [README.md](README.md)
