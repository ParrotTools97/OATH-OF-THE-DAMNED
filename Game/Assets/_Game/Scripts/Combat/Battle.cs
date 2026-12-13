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
        EffectExpired, MeterChanged, Defeated, WaveCleared, Won, Lost, Absorbed, Redirected
    }

    // Snapshot the values when the event occurs so later turns cannot change the transcript.
    public readonly struct BattleEvent
    {
        public readonly BattleEventKind Kind;
        public readonly int Turn;
        public readonly long Tick;
        public readonly string Name, Detail;
        public readonly double HP, Amount;

        internal BattleEvent(BattleEventKind kind, int turn, long tick, Fighter fighter, string detail, double amount)
        {
            Kind = kind;
            Turn = turn;
            Tick = tick;
            Name = fighter?.Name;
            HP = fighter?.HP ?? 0;
            Detail = detail;
            Amount = amount;
        }
    }

    public sealed class Fighter
    {
        public string Name { get; }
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
            Effects = effects;
            HP = MaxHP;
            if (HP <= 0) throw new ArgumentException("Battle participants need positive HP.");
            Skills = Array.AsReadOnly(new[] { data.Basic, data.Active1, data.Active2 }
                .Where(skill => skill != null && skill.Kind != SkillKind.Passive).Distinct().ToArray());
            foreach (var skill in Skills) cooldowns.Add(skill, 0);
        }

        public int Cooldown(SkillDefinition skill) => cooldowns[skill];
        public bool Ready(SkillDefinition skill) => Alive && skill != null &&
            cooldowns.TryGetValue(skill, out int turns) && turns == 0;
        internal void Used(SkillDefinition skill) => cooldowns[skill] = skill.CooldownTurns;
        internal void ReduceCooldowns()
        {
            foreach (var skill in Skills)
                if (cooldowns[skill] > 0) cooldowns[skill]--;
        }
    }

    /// <summary>One encounter. The caller supplies choices for either team. No scene or UI required.</summary>
    public sealed class Battle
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
        {
            order = new TurnOrder(settings);
            random = new Random(seed);
            damage = new DamageCalculator(settings, random);
            effects = new EffectResolver(settings, order, random);
            Fighters = fighters.AsReadOnly();
            History = history.AsReadOnly();
            AddTeam(players, BattleTeam.Player);
            AddTeam(enemies, BattleTeam.Enemy);
            Emit(BattleEventKind.Started);

            void AddTeam(ChampionDefinition[] team, BattleTeam side)
            {
                if (team == null || team.Length == 0) throw new ArgumentException("Both teams need fighters.");
                for (int i = 0; i < team.Length; i++)
                {
                    var stats = StatCalculator.Calculate(team[i], settings.LevelCurve.Points[^1].Level, settings);
                    var state = new EffectState(stats, order.Add(side, i + 1, stats)) { Enemy = team[i] as EnemyDefinition };
                    var fighter = new Fighter(team[i], state);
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
            var hits = new DamageResult?[targets.Length];
            foreach (var step in skill.Steps)
                for (int i = 0; i < targets.Length; i++)
                    if (targets[i].Alive) Resolve(step, targets[i], ref hits[i]);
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
                        hit = damage.CalculateHit(Current.Effects, target.Effects, step);
                        DirectDamage(target, hit.Value.Damage, hit.Value.Hit.ToString());
                    }
                    break;
                case StepKind.Cleanse:
                    target.Effects.RemoveWhere(e => e.Definition.Kind == EffectKind.Debuff);
                    break;
                case StepKind.Heal:
                    double basis = step.Scaling switch
                    {
                        ScalingStat.MaxHP => target.MaxHP,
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
            if (target.Alive) return;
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
