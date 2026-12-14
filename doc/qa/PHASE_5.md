# Phase 5 — Drowned Legion pacing study

> **Purpose** — Record reproducible Unity encounter results and keep the earlier numerical study available for comparison.

## Unity validation — 2026-12-13

The C# run below supersedes the exploratory model for prototype decisions. No experimental stat changes were applied. In Unity 6000.7.0f1, choose **Oath → Endura → Run dungeon** for seed 125. Each Console entry covers one wave. **Compare 100 seeds** runs seeds 1–100 with three scripted strategies and two equipment states. Open **Window → General → Test Runner → EditMode** to repeat the checks. The isolated test project passed 113 of 113 tests.

| Strategy | Equipment | Wins | Mean turns | Broken / full Tolls |
|---|---|---:|---:|---:|
| Burst | Off | 100/100 | 91.7 | 141 / 0 |
| Guard | Off | 100/100 | 92.1 | 142 / 20 |
| Basic only | Off | 14/100 | 104.0 | 48 / 268 |
| Burst | On | 100/100 | 64.7 | 100 / 0 |
| Guard | On | 100/100 | 64.4 | 82 / 18 |
| Basic only | On | 100/100 | 80.6 | 100 / 0 |

Unity means include defeats. The equipped party wins too reliably on basic attacks to demonstrate the intended strategic challenge. Keep the current editable stats and revisit after visual playtesting (#176–177). Turn Meter and temporary effects reset on transition. New self-buffs skip the casting turn. The original model below predates these decisions.

## Archived exploratory study

> **Purpose** — Compare the approved baseline with isolated tuning experiments before implementing the full dungeon in Unity. No tuning proposal here changes the game.

## Reproduce

Run `node doc/qa/phase5.mjs` from the repository root (tested with Node 24). Each row runs seeds 1–1,000. The script checks seed replay and rotation counts. It is an independent analysis model using Mulberry32. Its seed numbers do not reproduce the C# random stream. The inputs come from [Champions](../CHAMPIONS.md), [Enemies](../ENEMIES.md), [Game Systems](../GAME_SYSTEMS.md) and [Combat Mechanics](../COMBAT_MECHANICS.md). Recheck inputs after design changes.

## Results

All counts are out of 1,000 starts per row. Full means all four survived. Turn means use victories only, with waves listed in order then the boss. On pace counts wins in 80–140 turns. Boss actions count only Orvath’s turns in wins. The final columns count broken Shields at resolved Tolls across all attempts, then just those charged in phase two. A kill before resolution is excluded.

| Run | Scenario | Won | Full | Mean turns by fight | Total | On pace | Boss actions | Broken/Tolls | Late broken/Tolls |
|---|---|---:|---:|---|---:|---:|---:|---:|---:|
| 1 | Bare burst | 1000 | 998 | 7.97 / 15.51 / 27.5 / 40.42 | 91.4 | 996 | 7.31 | 1417/1422 | 421/426 |
| 2 | Bare guard | 1000 | 998 | 7.97 / 15.51 / 27.5 / 42.13 | 93.11 | 993 | 7.66 | 1499/1719 | 556/727 |
| 3 | Gear burst | 1000 | 1000 | 7.23 / 13.25 / 13.69 / 30 | 64.17 | 0 | 5.09 | 1000/1000 | 451/451 |
| 4 | Gear guard | 1000 | 1000 | 7.23 / 13.25 / 13.69 / 30.84 | 65.01 | 0 | 5.19 | 887/1000 | 412/516 |
| 5 | Gear DEF opener | 1000 | 1000 | 6.1 / 14.87 / 13.79 / 30.19 | 64.95 | 0 | 5.13 | 1000/1000 | 471/471 |
| 6 | Gear carry | 1000 | 1000 | 7.23 / 10.17 / 14.9 / 29.99 | 62.29 | 0 | 4.77 | 997/997 | 844/844 |
| 7 | Bare basic | 205 | 8 | 8.88 / 15.89 / 29.67 / 49.72 | 104.16 | 205 | 12.08 | 515/3170 | 58/1963 |
| 8 | Gear basic | 1000 | 930 | 7.37 / 14.01 / 24.11 / 33.87 | 79.36 | 493 | 5.9 | 1003/1011 | 224/232 |
| 9 | Gear wave HP only | 1000 | 1000 | 8.42 / 19.62 / 27.06 / 30 | 85.11 | 901 | 5.07 | 1000/1000 | 349/349 |
| 10 | Gear boss HP only | 1000 | 1000 | 7.23 / 13.25 / 13.69 / 34.81 | 68.98 | 25 | 5.93 | 1005/1005 | 76/76 |
| 11 | Gear Shields only | 1000 | 1000 | 7.23 / 13.25 / 13.69 / 31.25 | 65.42 | 3 | 5.28 | 993/1000 | 445/451 |
| 12 | Trial bare burst | 1000 | 968 | 9.88 / 21.31 / 34.45 / 50.44 | 116.07 | 982 | 9.26 | 1527/2050 | 645/1029 |
| 13 | Trial bare guard | 1000 | 970 | 9.88 / 21.31 / 34.45 / 49.3 | 114.93 | 995 | 9.01 | 406/2038 | 159/1023 |
| 14 | Trial gear burst | 1000 | 1000 | 8.42 / 19.62 / 27.06 / 36.19 | 91.3 | 982 | 6.16 | 1028/1033 | 71/74 |
| 15 | Trial gear guard | 1000 | 1000 | 8.42 / 19.62 / 27.06 / 35.95 | 91.06 | 974 | 6.13 | 742/1081 | 58/184 |
| 16 | Trial gear basic | 1000 | 889 | 8.96 / 18.63 / 32.68 / 44.47 | 104.74 | 1000 | 7.9 | 1422/1900 | 431/900 |
| 17 | Trial gear longer opening | 1000 | 1000 | 9.66 / 19.69 / 27.95 / 36.15 | 93.45 | 999 | 6.16 | 1027/1028 | 70/71 |
| 18 | Trial bare longer opening | 1000 | 981 | 11.79 / 20.12 / 34.2 / 49.98 | 116.1 | 989 | 9.14 | 1779/2029 | 850/1018 |

## Findings

- With gear the elite wave falls from 27.5 to 13.69 turns. Increasing ordinary enemy HP alone recovers most of the pacing gap. The Centurion’s Shield also grows with its MAX HP.
- Raising boss HP alone improves boss duration but leaves only 25 of 1,000 geared wins within the dungeon target. Raising Shields alone leaves 993 of 1,000 resolved Tolls weakened under burst play.
- The combined trial restores pacing for both builds. Without gear, guard survives 1,632 full-strength Tolls across 1,000 wins and burst breaks 1,527 of 2,050 Shields. With gear even basic-only wins every trial. This warrants reviewing the intended difficulty before increasing damage.
- Even a larger first-wave HP multiplier misses the 12-turn lower target on average with gear. Consider a shorter teaching wave. Changing the same Legionary’s stats by wave would also make its behavior harder to learn.
- The trials do not establish that every champion is optional. All runs start with the same four. Test substitutions separately when alternatives exist.

## Model assumptions and scope

Bare uses level 60, one star, zero gear. Gear uses one copy of each item. Vaelric takes War Axe, Scale Mail and Amulet of Ruin. Il-Mec takes Spear, Plate Armor and Ring of Haste. Nerissa takes Staff, Brigandine and Ward Talisman. Elyra takes Longsword, Warded Robe and Seer's Charm.

Both policies focus Cantor, Legionary, Warden, then Centurion. Elyra favors Borrowed Time unless testing the DEF opener. Nerissa uses single healing under 55% and group healing under 80%. Against Orvath, burst saves Final Debt for the charge and Il-Mec attacks. Guard uses Final Debt when ready and holds Shield of Endura for the charge. Basic uses only A1 plus automatic passives. These are test policies, not player AI decisions.

Carry HP, cooldowns and Il-Mec stacks. Reset meter and temporary effects between encounters except row 6, which retains both. Trigger Elyra's opening once. Assume current-turn self effects tick at turn end, slot ties, whole-point rounding after Strengthen and redirection, Warden buffs when nobody has Increase DEF, and immediate threshold triggers. The model covers this roster only, with no affinity modifiers, generic effect limits, UI or Unity asset loading. Verify timing, rounding, effect refresh and transition behavior against C# before tuning production data.

**[PROPOSAL]** Rows 9–11 isolate +35% non-boss HP, 82,000 Orvath HP and 9,000/11,500 Shields respectively. Rows 12–16 combine them. Rows 17–18 replace the opening wave multiplier with 1.75. All other combat inputs retain their baseline values. The trial boss uses half its trial MAX HP for the phase threshold.

## Original validation plan (historical)

Confirm transition and duration rules, then compare Unity traces for identical scripted actions. Check Shield depletion at exactly zero, 35,000 HP versus 34,999, a threshold crossing mid-charge, and no crit on either Toll. Compare actual gear and passives across many seeds before authorizing any balance changes or Stage B.
