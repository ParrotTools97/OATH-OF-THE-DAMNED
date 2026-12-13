using System;
using System.Collections.Generic;
using Oath.Data;
using Oath.Roster;

namespace Oath.Combat
{
    public sealed class ActiveEffect
    {
        public EffectDefinition Definition { get; internal set; }
        public EffectState Source { get; internal set; }
        public int TurnsLeft { get; internal set; }
        public double Absorption { get; internal set; }
        internal bool Fresh;
        internal ActiveEffect(EffectState source, EffectDefinition definition, int turns)
        {
            Source = source;
            Definition = definition;
            TurnsLeft = turns;
        }
    }

    /// <summary>One holder's timed effects. Start and end are called only on that holder's turn.</summary>
    public sealed class EffectState
    {
        private readonly List<ActiveEffect> active = new List<ActiveEffect>();
        public IReadOnlyList<ActiveEffect> Active { get; }
        public CalculatedStats Stats { get; }
        public TurnMeter Meter { get; }
        public bool Stunned => Find(EffectType.Stun) != null;
        public event Action<ActiveEffect> Expired;

        public EffectState(CalculatedStats stats, TurnMeter meter)
        {
            Stats = stats ?? throw new ArgumentNullException(nameof(stats));
            Meter = meter ?? throw new ArgumentNullException(nameof(meter));
            Active = active.AsReadOnly();
        }

        public ActiveEffect Find(EffectType type)
        {
            foreach (var effect in active)
                if (effect.Definition.Type == type) return effect;
            return null;
        }

        public double Strength(EffectType type) => Find(type)?.Definition.StrengthPercent ?? 0;
        public double Shield => Find(EffectType.Shield)?.Absorption ?? 0;
        public double BonusDefense { get; internal set; }
        public double BonusAttack { get; internal set; }
        public EnemyDefinition Enemy { get; internal set; }
        private bool takingTurn;

        public void RemoveWhere(Predicate<ActiveEffect> match)
        {
            for (int i = active.Count - 1; i >= 0; --i)
            {
                var effect = active[i];
                if (!match(effect)) continue;
                active.RemoveAt(i);
                Expired?.Invoke(effect);
            }
            SyncSpeed();
        }

        internal double Absorb(double amount)
        {
            var shield = Find(EffectType.Shield);
            if (shield == null) return amount;
            double used = Math.Min(amount, shield.Absorption);
            shield.Absorption -= used;
            if (shield.Absorption == 0) RemoveWhere(e => e == shield);
            return amount - used;
        }

        public double Effective(Stat stat)
        {
            double change = stat switch
            {
                Stat.Attack => BonusAttack + Strength(EffectType.IncreaseAttack) - Strength(EffectType.DecreaseAttack),
                Stat.Accuracy => -Strength(EffectType.DecreaseAccuracy),
                Stat.Defense => BonusDefense + Strength(EffectType.IncreaseDefense) - Strength(EffectType.DecreaseDefense),
                Stat.Speed => Strength(EffectType.IncreaseSpeed) - Strength(EffectType.DecreaseSpeed),
                _ => 0
            };
            return Stats[stat] + Stats.Base(stat) * change / 100;
        }

        private void SyncSpeed() => Meter.SetEffectiveSpeed((decimal)Effective(Stat.Speed));

        public double HealingReceived(double amount)
        {
            if (!(amount >= 0) || double.IsInfinity(amount)) throw new ArgumentOutOfRangeException(nameof(amount));
            return amount * (1 - Strength(EffectType.HealReduction) / 100);
        }

        // The battle owns HP. Return the ordered changes without mutating its state.
        public (double Healed, double PoisonDamage, double RemainingHP, bool CanAct) StartTurn(double hp)
        {
            double max = Stats[Stat.HP];
            if (!(hp > 0 && hp <= max)) throw new ArgumentOutOfRangeException(nameof(hp));
            double heal = Math.Min(max - hp, HealingReceived(max * Strength(EffectType.ContinuousHeal) / 100));
            double poison = 0;
            foreach (var effect in active)
                if (effect.Definition.Type == EffectType.Poison)
                    poison += max * effect.Definition.StrengthPercent / 100;
            takingTurn = true;
            if (Enemy != null) poison *= Enemy.PoisonFactor;
            poison = Math.Min(hp + heal + Shield, poison);
            double remaining = hp + heal - Math.Max(0, poison - Shield);
            return (heal, poison, remaining, remaining > 0 && !Stunned);
        }

        public void EndTurn()
        {
            takingTurn = false;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                var effect = active[i];
                if (effect.Fresh) { effect.Fresh = false; continue; }
                if (--effect.TurnsLeft > 0) continue;
                active.RemoveAt(i);
                Expired?.Invoke(effect);
            }
            SyncSpeed();
        }

        internal EffectResult Place(EffectState source, EffectDefinition data, int turns, BalanceSettings settings,
            double shieldOverride = 0)
        {
            bool fresh = takingTurn && source == this && data.Kind == EffectKind.Buff;
            double capacity = data.Type != EffectType.Shield ? 0 :
                shieldOverride > 0 ? shieldOverride : source.Stats[Stat.HP] * data.StrengthPercent / 100;
            var existing = Find(data.Type);
            if (existing != null && data.Type != EffectType.Poison)
            {
                double delta = data.Type == EffectType.Shield ? capacity - existing.Absorption :
                    data.StrengthPercent - existing.Definition.StrengthPercent;
                if (delta < 0)
                    return EffectResult.WeakerRejected;
                if (delta > 0 || data.Type == EffectType.Provoke)
                {
                    // Replacement uses the incoming source and duration, even at capacity.
                    existing.Definition = data;
                    existing.Source = source;
                    existing.TurnsLeft = turns;
                    existing.Fresh = fresh;
                    existing.Absorption = capacity;
                    SyncSpeed();
                    return EffectResult.Replaced;
                }
                if (turns + (fresh ? 1 : 0) > existing.TurnsLeft + (existing.Fresh ? 1 : 0))
                {
                    existing.TurnsLeft = turns;
                    existing.Fresh = fresh;
                }
                SyncSpeed();
                return EffectResult.Refreshed;
            }

            int count = 0, poisons = 0;
            foreach (var effect in active)
            {
                if (effect.Definition.Kind == data.Kind) count++;
                if (effect.Definition.Type == EffectType.Poison) poisons++;
            }
            if (data.Type == EffectType.Poison && poisons >= settings.MaxPoisonStacks)
                return EffectResult.Full;
            if (data.Kind == EffectKind.Buff && count >= settings.MaxBuffs)
                return EffectResult.Full;
            // Each Poison instance counts toward both the Poison cap and the debuff cap.
            if (data.Kind == EffectKind.Debuff && count >= settings.MaxDebuffs)
                return EffectResult.Full;
            active.Add(new ActiveEffect(source, data, turns) { Fresh = fresh, Absorption = capacity });
            SyncSpeed();
            return EffectResult.Applied;
        }
    }
}
