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

        private ActiveEffect Find(EffectType type)
        {
            foreach (var effect in active)
                if (effect.Definition.Type == type) return effect;
            return null;
        }

        private double Strength(EffectType type) => Find(type)?.Definition.StrengthPercent ?? 0;

        public double Effective(Stat stat)
        {
            double change = stat switch
            {
                Stat.Attack => Strength(EffectType.IncreaseAttack),
                Stat.Defense => Strength(EffectType.IncreaseDefense) - Strength(EffectType.DecreaseDefense),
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
            poison = Math.Min(hp + heal, poison);
            double remaining = hp + heal - poison;
            return (heal, poison, remaining, remaining > 0 && !Stunned);
        }

        public void EndTurn()
        {
            for (int i = active.Count - 1; i >= 0; i--)
            {
                var effect = active[i];
                if (--effect.TurnsLeft > 0) continue;
                active.RemoveAt(i);
                Expired?.Invoke(effect);
            }
            SyncSpeed();
        }

        internal EffectResult Place(EffectState source, EffectDefinition data, int turns, BalanceSettings settings)
        {
            var existing = Find(data.Type);
            if (existing != null && data.Type != EffectType.Poison)
            {
                if (data.StrengthPercent < existing.Definition.StrengthPercent)
                    return EffectResult.WeakerRejected;
                if (data.StrengthPercent > existing.Definition.StrengthPercent)
                {
                    // Replacement uses the incoming source and duration, even at capacity.
                    existing.Definition = data;
                    existing.Source = source;
                    existing.TurnsLeft = turns;
                    SyncSpeed();
                    return EffectResult.Replaced;
                }
                existing.TurnsLeft = Math.Max(existing.TurnsLeft, turns);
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
            active.Add(new ActiveEffect(source, data, turns));
            SyncSpeed();
            return EffectResult.Applied;
        }
    }
}
