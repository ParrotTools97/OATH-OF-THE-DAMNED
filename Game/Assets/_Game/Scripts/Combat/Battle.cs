using System;
using System.Collections.Generic;
using System.Linq;
using Oath.Data;
using Oath.Roster;

namespace Oath.Combat
{
    public enum BattleOutcome { InProgress, Victory, Defeat }
    public enum BattleEventKind
    {
        Started, TurnStarted, Skipped, SkillUsed, DamageDealt, Healed, EffectResolved,
        EffectExpired, MeterChanged, Defeated, WaveCleared, Won, Lost, Absorbed, Redirected,
        PassiveTriggered, Charging, TollResolved, PhaseChanged
    }

    // Snapshot the values when the event occurs so later turns cannot change the transcript.
    public readonly struct BattleEvent
    {
        public readonly BattleEventKind Kind;
        public readonly int Turn;
        public readonly long Tick;
        public readonly string Name, Detail;
        // Two Legionaries can share a name. Presentation identifies the actor by side and slot.
        public readonly BattleTeam? Team;
        public readonly int Slot;
        public readonly double HP, Amount;

        internal BattleEvent(BattleEventKind kind, int turn, long tick, Fighter fighter, string detail, double amount)
        {
            Kind = kind;
            Turn = turn;
            Tick = tick;
            Name = fighter?.Name;
            Team = fighter?.Team;
            Slot = fighter?.Effects.Meter.Slot ?? 0;
            HP = fighter?.HP ?? 0;
            Detail = detail;
            Amount = amount;
        }
    }

    public sealed class Fighter
    {
        public string Name { get; }
        public ChampionDefinition Definition { get; }
        public double Fraction => HP / MaxHP;
        public int Actions { get; internal set; }
        public bool Charging { get; internal set; }
        public bool ThresholdReached { get; internal set; }
        public bool Has(Trigger trigger) => Alive && Definition.Passive != null &&
            Definition.Passive.Trigger == trigger && Effects.Find(EffectType.BlockPassiveSkills) == null;
        public BattleTeam Team => Effects.Meter.Team;
        public double HP { get; internal set; }
        public double MaxHP => Effects.Stats[Stat.HP];
        public bool Alive => HP > 0;
        public EffectState Effects { get; }
        public IReadOnlyList<SkillDefinition> Skills { get; }
        private readonly Dictionary<SkillDefinition, int> cooldowns = new Dictionary<SkillDefinition, int>();

        internal Fighter(ChampionDefinition data, EffectState effects)
        {
            Name = data.DisplayName;
            Definition = data;
            Effects = effects;
            HP = MaxHP;
            if (HP <= 0) throw new ArgumentException("Battle participants need positive HP.");
            Skills = Array.AsReadOnly(new[] { data.Basic, data.Active1, data.Active2, effects.Enemy?.Toll }
                .Where(skill => skill != null && skill.Kind != SkillKind.Passive).Distinct().ToArray());
            foreach (var skill in Skills) cooldowns.Add(skill, 0);
        }

        public int Cooldown(SkillDefinition skill) => cooldowns[skill];
        public bool Ready(SkillDefinition skill) => Alive && skill != null &&
            cooldowns.TryGetValue(skill, out int turns) && turns == 0;
        internal void Used(SkillDefinition skill) => cooldowns[skill] = skill.CooldownTurns;
        internal void Carry(Fighter last, StageDefinition stage)
        {
            if (stage.CarryHP || !last.Alive) HP = last.HP;
            if (stage.CarryCooldowns)
                foreach (var skill in Skills) cooldowns[skill] = last.Cooldown(skill);
            Effects.BonusDefense = last.Effects.BonusDefense;
        }
        internal void ReduceCooldowns()
        {
            foreach (var skill in Skills)
                if (cooldowns[skill] > 0) cooldowns[skill]--;
        }
    }

    /// <summary>One encounter. The caller supplies choices for either team. No scene or UI required.</summary>
    public sealed partial class Battle
    {
        private readonly TurnOrder order;
        private readonly DamageCalculator damage;
        private readonly EffectResolver effects;
        private readonly Random random;
        private readonly List<Fighter> fighters = new List<Fighter>();
        private readonly List<BattleEvent> history = new List<BattleEvent>();
        public IReadOnlyList<Fighter> Fighters { get; }
        public IReadOnlyList<BattleEvent> History { get; }
        public Fighter Current { get; private set; }
        public BattleOutcome Outcome { get; private set; }
        public int Turns { get; private set; }

        public Battle(BalanceSettings settings, int seed, ChampionDefinition[] players, ChampionDefinition[] enemies)
            : this(settings, new Random(seed), players, enemies, null, null, false) { }

        internal Battle(BalanceSettings settings, Random stream, ChampionDefinition[] players,
            ChampionDefinition[] enemies, StageDefinition stage, Battle previous, bool equipped)
        {
            order = new TurnOrder(settings);
            random = stream;
            this.settings = settings;
            damage = new DamageCalculator(settings, random);
            effects = new EffectResolver(settings, order, random);
            Fighters = fighters.AsReadOnly();
            History = history.AsReadOnly();
            AddTeam(players, BattleTeam.Player);
            AddTeam(enemies, BattleTeam.Enemy);
            Emit(BattleEventKind.Started);
            if (previous == null)
                foreach (var f in fighters.Where(x => x.Has(Trigger.RunStart)))
                    Passive(f, Allies(f));

            void AddTeam(ChampionDefinition[] team, BattleTeam side)
            {
                if (team == null || team.Length == 0) throw new ArgumentException("Both teams need fighters.");
                for (int i = 0; i < team.Length; i++)
                {
                    var items = equipped && side == BattleTeam.Player ? stage.Party[i].Items : Array.Empty<ItemDefinition>();
                    var stats = StatCalculator.Calculate(team[i], settings.LevelCurve.Points[^1].Level, settings, items);
                    var state = new EffectState(stats, order.Add(side, i + 1, stats)) { Enemy = team[i] as EnemyDefinition };
                    var fighter = new Fighter(team[i], state);
                    if (side == BattleTeam.Player && previous != null)
                    {
                        fighter.Carry(previous.Fighters[i], stage);
                        if (!fighter.Alive) order.Remove(state.Meter);
                    }
                    state.Expired += e => Emit(BattleEventKind.EffectExpired, fighter, e.Definition.DisplayName);
                    fighters.Add(fighter);
                }
            }
        }

        private void Emit(BattleEventKind kind, Fighter fighter = null, string detail = null, double amount = 0)
            => history.Add(new BattleEvent(kind, Turns, order.Ticks, fighter, detail, amount));

        // Repeated calls while waiting for input must never advance time or reapply start effects.
        public Fighter NextActor()
        {
            while (Outcome == BattleOutcome.InProgress && Current == null)
            {
                while (order.TryAdvanceTick()) { }
                if (!order.TryBeginTurn(out var meter)) throw new InvalidOperationException("No ready fighter.");
                Current = fighters.First(f => f.Effects.Meter == meter);
                Turns++;
                Emit(BattleEventKind.TurnStarted, Current);
                var start = Current.Effects.StartTurn(Current.HP);
                if (start.Healed > 0)
                {
                    Current.HP += start.Healed;
                    Emit(BattleEventKind.Healed, Current, "Continuous Heal", start.Healed);
                }
                if (start.PoisonDamage > 0) TakeDamage(Current, start.PoisonDamage, "Poison");
                if (Current.Has(Trigger.TurnStart)) Passive(Current, new[] { Lowest(Allies(Current)) });
                if (start.CanAct) Current.ReduceCooldowns();
                else
                {
                    if (Current.Alive) Emit(BattleEventKind.Skipped, Current, "Stun");
                    EndTurn();
                }
            }
            return Current;
        }

        public Fighter[] Candidates(TargetRule rule)
        {
            if (Current == null) throw new InvalidOperationException("No active turn.");
            if (rule == TargetRule.Self) return new[] { Current };
            bool allies = rule switch
            {
                TargetRule.SingleAlly or TargetRule.AllAllies or TargetRule.RandomAlly => true,
                TargetRule.SingleEnemy or TargetRule.AllEnemies or TargetRule.RandomEnemy => false,
                _ => throw new ArgumentException("Missing target rule.")
            };
            return fighters.Where(f => f.Alive && (f.Team == Current.Team) == allies).ToArray();
        }

        public Fighter Provoker => Current?.Effects.Find(EffectType.Provoke) is ActiveEffect forced
            ? fighters.FirstOrDefault(x => x.Alive && x.Effects == forced.Source) : null;

        public void Use(SkillDefinition skill, Fighter selected = null)
        {
            if (Current == null || !Current.Ready(skill)) throw new InvalidOperationException("Skill unavailable.");
            var boss = Current.Effects.Enemy;
            if (boss != null && boss.IsBoss && skill != BossAction(Current))
                throw new InvalidOperationException("Boss must follow the encounter rotation.");
            if (Provoker is Fighter forced && (skill.Kind != SkillKind.Basic || selected != forced))
                throw new InvalidOperationException("Provoke forces the basic attack against its source.");
            if (skill.Steps == null || skill.Steps.Length == 0) throw new ArgumentException("Empty skill.");
            var targets = Candidates(skill.Target);
            if (skill.Target == TargetRule.SingleEnemy || skill.Target == TargetRule.SingleAlly)
            {
                if (!targets.Contains(selected)) throw new ArgumentException("Select a living eligible target.");
                targets = new[] { selected };
            }
            else if (selected != null) throw new ArgumentException("This skill selects its own targets.");
            else if (skill.Target == TargetRule.RandomEnemy || skill.Target == TargetRule.RandomAlly)
                targets = new[] { targets[random.Next(targets.Length)] };

            Emit(BattleEventKind.SkillUsed, Current, skill.DisplayName);
            Current.Used(skill);
            Current.Actions++;
            bool toll = boss != null && skill == boss.Toll;
            if (toll) Emit(BattleEventKind.TollResolved, Current, Current.Effects.Shield > 0 ? "Full" : "Broken");
            var hits = new Dictionary<Fighter, DamageResult>();
            foreach (var step in skill.Steps)
            {
                var group = step.Targets switch
                {
                    StepTargets.Allies => Allies(Current),
                    StepTargets.LowestAlly => new[] { Lowest(Allies(Current)) },
                    _ => targets
                };
                foreach (var target in group.Where(x => x.Alive))
                {
                    DamageResult? hit = hits.TryGetValue(target, out var prior) ? prior : null;
                    Resolve(step, target, ref hit);
                    if (hit.HasValue) hits[target] = hit.Value;
                }
            }
            if (hits.Count > 0) ReactToAttack(hits);
            if (toll)
            {
                Current.Effects.RemoveWhere(e => e.Definition.Type == EffectType.Shield);
                Current.Charging = false;
            }
            EndTurn();
        }

        private void Resolve(SkillStep step, Fighter target, ref DamageResult? hit)
        {
            switch (step.Kind)
            {
                case StepKind.DealDamage:
                    if (step.Hits < 1) throw new ArgumentException("Damage requires at least one hit.");
                    for (int i = 0; i < step.Hits && target.Alive; i++)
                    {
                        double bonus = target.Fraction * 100 < step.BelowHP ? step.BonusPercent : 0;
                        if (Current.Charging && Current.Effects.Shield == 0)
                            step.Multiplier = Current.Effects.Enemy.BrokenMultiplier;
                        hit = damage.CalculateHit(Current.Effects, target.Effects, step, bonus);
                        DirectDamage(target, hit.Value.Damage, hit.Value.Hit.ToString());
                        if (!target.Alive && Current.Has(Trigger.Kill)) Passive(Current, new[] { Current });
                    }
                    break;
                case StepKind.Cleanse:
                    target.Effects.RemoveWhere(e => e.Definition.Kind == EffectKind.Debuff);
                    break;
                case StepKind.Heal:
                    double basis = step.Scaling switch
                    {
                        ScalingStat.MaxHP => step.CasterHP ? Current.MaxHP : target.MaxHP,
                        ScalingStat.Attack => Current.Effects.Effective(Stat.Attack),
                        ScalingStat.Defense => Current.Effects.Effective(Stat.Defense),
                        _ => throw new ArgumentException("Unknown healing stat.")
                    };
                    double healed = Math.Min(target.MaxHP - target.HP, target.Effects.HealingReceived(basis * step.Multiplier));
                    target.HP += healed;
                    Emit(BattleEventKind.Healed, target, "Skill", healed);
                    break;
                case StepKind.ApplyEffect:
                case StepKind.ChangeTurnMeter:
                    if (step.ArmoredChance > 0 && Current.Effects.Find(EffectType.IncreaseDefense) != null)
                        step.PlacementPercent = step.ArmoredChance;
                    if (step.Effect != null && step.Effect.Type == EffectType.Shield && Current.Effects.Enemy?.IsBoss == true)
                    {
                        var boss = Current.Effects.Enemy;
                        Current.Effects.Place(Current.Effects, step.Effect, step.DurationTurns, settings,
                            Current.ThresholdReached ? boss.LateShield : boss.EarlyShield);
                        Current.Charging = true;
                        Emit(BattleEventKind.Charging, Current, boss.Warning, Current.Effects.Shield);
                        break;
                    }
                    decimal before = target.Effects.Meter.Points;
                    var result = effects.Apply(Current.Effects, target.Effects, step, hit);
                    if (step.Kind == StepKind.ChangeTurnMeter && result == EffectResult.Applied)
                        Emit(BattleEventKind.MeterChanged, target, null, (double)(target.Effects.Meter.Points - before));
                    else
                        Emit(BattleEventKind.EffectResolved, target, $"{step.Effect?.DisplayName ?? "Meter"} {result}");
                    break;
                default: throw new ArgumentException("Unknown skill step.");
            }
        }

        private void DirectDamage(Fighter target, int amount, string detail)
        {
            double strength = target.Effects.Strength(EffectType.Strengthen);
            double reduced = Math.Round(amount * (1 - strength / 100), MidpointRounding.AwayFromZero);
            var cover = target.Effects.Find(EffectType.AllyProtection);
            if (cover != null)
            {
                var protector = fighters.FirstOrDefault(x => x.Alive && x != target && x.Effects == cover.Source);
                if (protector != null)
                {
                    double share = Math.Round(reduced * cover.Definition.StrengthPercent / 100, MidpointRounding.AwayFromZero);
                    reduced -= share;
                    Emit(BattleEventKind.Redirected, protector, target.Name, share);
                    TakeDamage(protector, share, "Ally Protection");
                }
            }
            TakeDamage(target, reduced, detail);
        }

        private void TakeDamage(Fighter target, double amount, string detail)
        {
            double left = target.Effects.Absorb(amount);
            if (left < amount) Emit(BattleEventKind.Absorbed, target, detail, amount - left);
            amount = left;
            double lost = Math.Min(target.HP, amount);
            target.HP -= lost;
            Emit(BattleEventKind.DamageDealt, target, detail, lost);
            if (target.Alive) { CheckThreshold(target); return; }
            order.Remove(target.Effects.Meter);
            foreach (var f in fighters)
                f.Effects.RemoveWhere(e => e.Source == target.Effects &&
                    (e.Definition.Type == EffectType.Provoke || e.Definition.Type == EffectType.AllyProtection));
            Emit(BattleEventKind.Defeated, target);
        }

        private void EndTurn()
        {
            Current.Effects.EndTurn();
            order.EndTurn();
            Current = null;
            if (!fighters.Any(f => f.Alive && f.Team == BattleTeam.Enemy))
            {
                Outcome = BattleOutcome.Victory;
                Emit(BattleEventKind.WaveCleared);
                Emit(BattleEventKind.Won);
            }
            else if (!fighters.Any(f => f.Alive && f.Team == BattleTeam.Player))
            {
                Outcome = BattleOutcome.Defeat;
                Emit(BattleEventKind.Lost);
            }
        }
    }
}
