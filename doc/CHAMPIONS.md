# Oath of the Damned — Playable Champions

> **Purpose:** Keep the starting roster, personal oaths, shared history, visual briefs and combat abilities together. Use this document to author and test champions against [Combat Mechanics](COMBAT_MECHANICS.md).

**v0.0.1 · Phase 2** *(decided, #141–148)*. The four identities, starting values and 16 preliminary abilities are approved for simulation. Balance changes require review. The Unity Endura dungeon uses the four editable profiles. Run Text Battle remains a separate test demo. **[TBD]** points to [Open Questions](OPEN_QUESTIONS.md). **[PROPOSAL]** marks ideas outside the approved kits.

## Roster

Ungeared level 60, one star. Each champion represents a different [group and faction](FACTIONS.md). Affinity modifiers stay off in v0.0.1.

| Champion | Role | Group | Faction | Affinity | HP | ATK | DEF | SPD |
|---|---|---|---|---|---:|---:|---:|---:|
| Vaelric | Attack | The Draventh | Bloodfiends | Void | 13,500 | 1,400 | 850 | 102 |
| Il-Mec | Defence | Vaelorian Empire | Crown Lords | Might | 18,500 | 850 | 1,400 | 94 |
| Nerissa | HP/Healer | Eryndal Concord | Thalassari | Primal | 21,000 | 800 | 1,150 | 98 |
| Elyra | Support | Xytherian Alliance | Echoes | Arcane | 15,500 | 1,000 | 1,000 | 108 |

Use the existing Defense role for Il-Mec. Shared starting values are 15% C. RATE, 50% C. DMG, 30 RES, 0 ACC and 0% Ignore DEF. Cooldowns below count the user's own turns. A1 is the default attack. Placement chances precede the resistance check. Final models wait for art selection.

## The fall of Endura

Il-Mec defended Endura. Vaelric fought against it. As the kingdom drowned, Nerissa obeyed the order to save its memories. Elyra came into being from those memories when the Khaeroth shattered.

The four remember different parts of the catastrophe. Il-Mec blames the collapse of allegiance. Vaelric remembers the mercy of an enemy. Nerissa remembers the people she left behind. Elyra remembers a life she cannot prove was hers. Their accounts leave the cause of the Khaeroth's destruction unexplained.

## Vaelric — The Bloodbound

> "No debt of blood shall remain unpaid."

An arrogant, disciplined vampire who served an ancient dynasty as executioner. He considers compassion a weakness. During the war, Il-Mec spared him. The Shattering denied Vaelric the chance to repay that kindness. Now the two fight together, and Vaelric still owes a debt to a man who distrusts changes of allegiance.

**Look.** Tall and pale, crimson eyes, black armour with dark silver ornaments, a torn crimson cloak and paired curved blades. Blood-red effects.

**Combat.** Clears waves and executes weakened targets. Fragile under concentrated attacks. An isolated boss gives him few opportunities to heal.

| Slot | Ability | Preliminary effect | Cooldown |
|---|---|---|---|
| A1 | Crimson Cut | Strike one enemy twice for 1.6× ATK per hit (3.2× total). | None |
| A2 | Bloodstorm | Attack all enemies for 2.8× ATK each. | 3 turns |
| A3 | Final Debt | Attack one enemy for 4.5× ATK. Deal 30% more damage if that enemy is below 50% HP before the strike. | 4 turns |
| Passive | Crimson Hunger | When Vaelric defeats an enemy, restore 15% of his own MAX HP. | On kill |

## Il-Mec — Defender of Endura

### Il-Mec – The Unbroken Crown

Il-Mec: a noble knight sworn to restore the lost kingdom of Endura.

He believes that the Endura did not fall because its enemies were stronger, but because its people abandoned their allegiance, loyalty and laws.

**Personality**

- Noble, disciplined and unwavering in his convictions.
- Respects courage, loyalty and sacrifice.
- Believes authority must be earned through service.
- Distrusts mercenaries, traitors and those who change allegiance for personal gain.
- Protects his soldiers as a father protects his children.
- Can be uncompromising, sometimes confusing obedience with justice.

**Defining belief**

> "An Empire is not built upon the strength of its walls, but upon the loyalty of those who defend them."

### Oath of the Crown

> "By the the light of Endura, I swear allegiance to the Empire.
>
> I shall uphold its laws, defend its people and honour its fallen.
>
> No throne shall stand without loyalty. No kingdom shall endure without order.
>
> While my heart still beats and my sword remains in my hand, Endura shall never kneel."
>
> — Il-Mec, Defender of Endura

### The Crown Lord and the Imperial Standard-Bearer

Il-Mec is the shield and authority of the Empire. The Imperial Standard-Bearer is the keeper of the Imperial Banner and the symbol of allegiance and unity. The Standard-Bearer saved the Imperial banner during the fall of Endura. Il-Mec considers protecting this champion and the banner a sacred duty.

**[PROPOSAL] Future synergy.** Il-Mec gains additional DEF while the Standard-Bearer lives. The Standard-Bearer gains damage mitigation while Il-Mec lives. Together they could activate Imperial Allegiance. This future Crown Lords champion is outside the starting four. A named team bonus would require revisiting decision #62.

**Look.** Noble knight with a sword and the heraldry of the Crown Lords. **[PROPOSAL]** A damaged shield and royal blue mantle bearing Endura's crest would distinguish the protector from the banner keeper.

**Combat.** Defensive tank and team protector. High DEF, control and strong team protection come at the cost of speed and offensive pressure. He relies on allies, has limited self-healing and is vulnerable to buff removal. Control immunity reduces his options against bosses.

| Slot | Ability | Preliminary effect | Cooldown |
|---|---|---|---|
| A1 | Oathbound Strike | Attack one enemy for 3.0× DEF. 40% chance to place Decrease ATK 25% for 2 turns, rising to 60% while Il-Mec has Increase DEF. | None |
| A2 | Shield of Endura | All allies gain Increase DEF 60% and Strengthen 25% for 2 turns. Shield the living ally with the lowest HP percentage, including Il-Mec, for 20% of his MAX HP for 2 turns. Ties go to the lowest slot. | 4 turns |
| A3 | Imperial Judgement | Attack all enemies for 2.0× DEF each. 75% chance to Provoke for 1 turn. Separately attempt Decrease ACC 25% on each enemy for 2 turns at 100% placement, resistible. Heal all allies for 10% of each recipient's MAX HP. | 4 turns |
| Passive | Allegiance Unbroken | After another ally takes a critical hit, 50% chance to grant that ally Ally Protection for 1 turn. Redirect 25% of subsequent direct damage to Il-Mec. Gain one 5% base DEF stack per enemy attack skill that hits at least one other ally, up to 25%. Cannot trigger under Block Passive Skills. | On ally attacks received |

**Timing (#145–148).** The triggering critical hit is already resolved. Il-Mec cannot protect himself. Multiple hits or targets grant at most one DEF stack per skill. Stacks use level-adjusted base DEF before gear and persist until the run ends. At the reference stats, the Shield absorbs 3,700 damage and five stacks add 350 DEF. Strengthen reduces damage before Shield absorption. See Combat Mechanics §5 (#172).

**Deferred (#147).** Counterattacking when allies are attacked remains a future idea.

## Nerissa — Keeper of the Drowned

> "No voice shall disappear beneath the waves again."

A calm, compassionate and secretive tide mage. Her order preserved the memories of dying civilizations. When Endura sank, her elders told her to preserve its history instead of rescuing its inhabitants. She obeyed. She recognizes in Elyra the memories of a young woman she could not save.

**Look.** Turquoise scales, pearl ornaments, coral armour, dark blue robes and a ceremonial staff. Bioluminescent water accompanies healing.

**Combat.** Sustains the group through repeated encounters. Limited damage and vulnerable to control. Cleansing before healing lets her answer Heal Reduction.

| Slot | Ability | Preliminary effect | Cooldown |
|---|---|---|---|
| A1 | Tidal Pulse | Attack one enemy for 15% of Nerissa's MAX HP before mitigation. | None |
| A2 | Restoring Waters | Remove all debuffs from one ally, then heal that ally for 30% of Nerissa's MAX HP. | 3 turns |
| A3 | Ocean's Embrace | Heal all allies for 15% of Nerissa's MAX HP. Apply Continuous Heal 7.5% for 2 turns. Each tick uses the holder's MAX HP. | 5 turns |
| Passive | Echoes of the Deep | After Continuous Heal and Poison, if Nerissa survives, heal the living ally with the lowest HP percentage for 5% of her MAX HP. Break ties by lowest slot. Stun allows this passive. Block Passive Skills prevents it. | Own turn start |

## Elyra — The Forgotten Hour

> "I will remember what existence has forgotten."

A living memory. Curious and detached, Elyra remembers events from incompatible realities. She recognizes Nerissa but cannot decide whether to thank her for preserving those memories or condemn her for abandoning Endura. She fears learning which memories belong to her.

**Look.** Partially veiled face, pale silver and black robes, a floating arcane relic and fragments of luminous memories. Distorted light suggests the instability of her form.

**Combat.** Usually acts first. She can accelerate the team or expose enemy defences. Low DEF and limited direct damage make timing important.

| Slot | Ability | Preliminary effect | Cooldown |
|---|---|---|---|
| A1 | Fading Memory | Attack one enemy for 2.8× ATK. 50% chance to remove 15 Turn Meter points. | None |
| A2 | Borrowed Time | Give all allies 15 Turn Meter points and Increase ATK 50% for 2 turns. | 4 turns |
| A3 | Fractured Reality | Attack all enemies for 2.2× ATK. 75% chance to place Decrease DEF 60% for 2 turns. | 4 turns |
| Passive | Lingering Echo | After meter initialization, give all allies 10 Turn Meter points once at the start of the dungeon run. | Battle start |

## Simulation checks

- Compare Elyra opening with Borrowed Time and Fractured Reality. Only Vaelric and Elyra use ATK for damage. Decrease DEF benefits all four.
- Compare Il-Mec with and without the Ring of Haste. At 109 SPD he can act before Elyra at 108 SPD. Measure damage prevented, redirected damage and survival after casting Imperial Judgement.
- Test Nerissa's cleanse against Heal Reduction and Poison. At 21,000 HP, Restoring Waters heals 6,300 before the recipient's missing-HP cap.
- Compare Vaelric against waves and a lone boss. Record kills and actual healing separately from overhealing.
- Use identical seeds and equipment when comparing individual changes. Measure the [approved pacing targets](VERSION_PLAN.md) across the entire dungeon.
