using System;
using Oath.Data;

namespace Oath.Combat
{
    public enum EffectResult { Applied, Refreshed, WeakHit, Missed, Blocked, Resisted, Full, WeakerRejected, Replaced }

    /// <summary>One resolver per battle. Pass the same seeded random source used by damage.</summary>
    public sealed class EffectResolver
    {
        private readonly BalanceSettings settings;
        private readonly Random random;
        private readonly TurnOrder order;

        public EffectResolver(BalanceSettings settings, TurnOrder order, Random random)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            this.settings = settings;
            this.order = order ?? throw new ArgumentNullException(nameof(order));
            this.random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public double ResistPercent(EffectState source, EffectState target) =>
            Math.Clamp(target.Stats[Stat.Resistance] - source.Effective(Stat.Accuracy), 0, settings.ResistCapPercent);

        public EffectResult Apply(EffectState source, EffectState target, SkillStep step,
            DamageResult? attachedHit = null, bool blocked = false)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (target == null) throw new ArgumentNullException(nameof(target));
            bool instant = step.Kind == StepKind.ChangeTurnMeter;
            if (instant)
            {
                if (step.TurnMeterPoints == 0 || !float.IsFinite(step.TurnMeterPoints))
                    throw new ArgumentException("Expected a signed change in meter points.", nameof(step));
            }
            else if (step.Kind != StepKind.ApplyEffect || step.Effect == null || step.DurationTurns < 1)
                throw new ArgumentException("Expected an effect with a positive duration.", nameof(step));

            bool harmful = instant ? step.TurnMeterPoints < 0 : step.Effect.Kind == EffectKind.Debuff;
            if (harmful && attachedHit.HasValue && !attachedHit.Value.AllowsAttachedDebuffs)
                return EffectResult.WeakHit;
            if (!(step.PlacementPercent >= 0 && step.PlacementPercent <= 100))
                throw new ArgumentOutOfRangeException(nameof(step));
            if (step.PlacementPercent < 100 && random.NextDouble() >= step.PlacementPercent / 100d)
                return EffectResult.Missed;
            var enemy = target.Enemy;
            if (!instant && enemy != null)
                blocked |= step.Effect.Type == EffectType.Stun && enemy.ImmuneToStun ||
                           step.Effect.Type == EffectType.Provoke && enemy.ImmuneToProvoke;
            if (blocked) return EffectResult.Blocked;
            if (harmful && !step.SkipResistance && (instant || step.Effect.Resistible)
                && random.NextDouble() < ResistPercent(source, target) / 100d)
                return EffectResult.Resisted;

            if (!instant) return target.Place(source, step.Effect, step.DurationTurns, settings);
            decimal points = (decimal)step.TurnMeterPoints;
            if (points < 0 && enemy != null) points *= (decimal)enemy.MeterLossFactor;
            order.ApplyMeterChange(target.Meter, points);
            return EffectResult.Applied;
        }
    }
}
