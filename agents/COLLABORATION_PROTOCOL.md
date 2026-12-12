# Collaboration Protocol

> **Purpose:** how agents work together as one studio: standard workflows, how they hand work to each other, and how they raise problems.

---

## 1. Basic rules

1. **All work starts and ends with the AI Lead.** The AI Lead assigns a task with a goal, a mode and the documents to read. The specialist reports back to the AI Lead.
2. **Specialists consult each other freely**, through the AI Lead's coordination, but **never edit each other's documents**. They send proposals to the owner (see the ownership table in [AGENT_HIERARCHY.md](AGENT_HIERARCHY.md)).
3. **A hand-off always includes:** what was done, the files, what the next agent needs to do, and what's still undecided.
4. **The workflows below are examples, not limits.** Any agent whose work creates a dependency must name the affected agents in its report.
5. **In practice**, the AI Lead (the main Claude session) often does a specialist's work itself, using that agent's spec as its checklist. Separate subagents are used when a task is big enough to benefit from a focused session. Either way, the same rules and reports apply.

## 2. Standard workflows

**Champion development**
```
Lore Writer (oath, bio seed) ⇄ Character Designer → Game Designer → Economy & Balance
→ Combat Programmer* → Animation Director* → VFX Artist* → Sound Designer* → QA & Game Tester
```

**Enemy and boss development**
```
Enemy & Boss Designer ⇄ Lore Writer → Game Designer → Economy & Balance
→ Combat Programmer* → Animation Director* → VFX Artist* → Sound Designer* → QA & Game Tester
```

**Equipment development**
```
Equipment & Item Designer → Game Designer → Economy & Balance
→ Data & Save Engineer* → UI/UX Designer → QA & Game Tester
```

**New gameplay feature**
```
Game Designer → AI Lead → Game Director approval (if Level 3)
→ relevant designers → implementation agents* → QA & Game Tester
```

**Endgame and content updates** *(replaces LiveOps: offline, no timers)*
```
Endgame & Content Updates Designer → Economy & Balance → Game Designer
→ Data & Save Engineer* → UI/UX Designer → QA & Game Tester
```

**Art and asset selection**
```
World & Environment Artist (shortlist) ⇄ Character Designer, Animation Director, VFX Artist, Sound Designer
→ AI Lead → Game Director approval (Level 3: visual direction) → integration*
```

**Story content (chapters, Oath Quests, Nexus scenes)**
```
Lore Writer → Game Designer (how it plays) → Enemy & Boss Designer (encounters)
→ UI/UX Designer (how it's shown) → QA & Game Tester (consistency check)
```

`*` = implementation step. **Locked** until Mode 4 opens (see `CLAUDE.md` §10). Until then, these agents write specifications and feasibility notes only.

## 3. When an agent must ask another agent

| If your work… | Consult |
|---|---|
| adds or changes a rule of combat | Game Designer |
| needs or changes a number (stat, cost, drop rate) | Game Economy & Balance Designer |
| mentions a champion's story, oath or faction | Lore & Narrative Writer |
| needs a new data field, save data or a new system in code | Data & Save Systems Engineer |
| touches combat code or the damage pipeline | Combat Systems Programmer |
| needs a new screen or changes what the player sees | UI/UX Designer |
| needs an animation, effect or sound | Animation Director, VFX Artist, Sound Designer |
| needs new art or a new asset pack | World & Environment Artist |
| is ready to be checked | QA & Game Tester |

## 4. Raising problems and conflicts

1. **Describe it** in your report under "Outstanding issues": what conflicts with what (document and section), and why it matters.
2. **Don't resolve it yourself** if it touches another agent's area or a decision.
3. **The AI Lead decides** Level 2 conflicts, or brings Level 3 conflicts to the Game Director with options and a recommendation.
4. **Conflicts with a Game Director decision** always go to the Game Director. The existing decision stands until the Game Director changes it.
