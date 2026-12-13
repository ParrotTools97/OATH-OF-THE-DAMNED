using System;
using Oath.Data;
using Oath.Roster;

namespace Oath.Combat
{
    public enum Matchup { Neutral, Advantage, Disadvantage }
    public enum HitKind { Normal, Critical, Strong, Weak }

    public readonly struct DamageResult
    {
        public readonly int Damage;
        public readonly HitKind Hit;
        public readonly double EffectiveDefense;
        public bool AllowsAttachedDebuffs => Hit != HitKind.Weak;

        internal DamageResult(int damage, HitKind hit, double effectiveDefense)
        {
            Damage = damage;
            Hit = hit;
            EffectiveDefense = effectiveDefense;
        }
    }

    /// <summary>Resolves one direct hit. The battle owns and reuses the seeded random source.</summary>
    public sealed class DamageCalculator
    {
        private readonly BalanceSettings settings;
        private readonly Random random;

        public DamageCalculator(BalanceSettings settings, Random random)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            this.settings = settings;
            this.random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public double DamageFraction(double effectiveDefense)
        {
            if (!(effectiveDefense >= 0)) throw new ArgumentOutOfRangeException(nameof(effectiveDefense));
            return settings.DefenseFloor + settings.DefenseWeight * Math.Exp(-effectiveDefense / settings.DefenseScale);
        }

        public DamageResult CalculateHit(EffectState attacker, EffectState target, SkillStep step,
            double bonusDamagePercent = 0, Matchup matchup = Matchup.Neutral)
        {
            if (attacker == null) throw new ArgumentNullException(nameof(attacker));
            if (target == null) throw new ArgumentNullException(nameof(target));
            return Resolve(attacker.Stats, target.Stats, step, 0, bonusDamagePercent, matchup, attacker, target);
        }

        // All percentage inputs use points (60 means 60%). The caller supplies the matchup.
        public DamageResult CalculateHit(CalculatedStats attacker, CalculatedStats target, SkillStep step,
            double decreaseDefensePercent = 0, double bonusDamagePercent = 0,
            Matchup matchup = Matchup.Neutral) =>
            Resolve(attacker, target, step, decreaseDefensePercent, bonusDamagePercent, matchup, null, null);

        private DamageResult Resolve(CalculatedStats attacker, CalculatedStats target, SkillStep step,
            double decreaseDefensePercent, double bonusDamagePercent, Matchup matchup,
            EffectState attackEffects, EffectState targetEffects)
        {
            if (attacker == null) throw new ArgumentNullException(nameof(attacker));
            if (target == null) throw new ArgumentNullException(nameof(target));
            if (step.Kind != StepKind.DealDamage || !(step.Multiplier > 0) || float.IsInfinity(step.Multiplier))
                throw new ArgumentException("Expected a direct damage step with a positive finite multiplier.", nameof(step));
            if (!(decreaseDefensePercent >= 0 && decreaseDefensePercent <= 100))
                throw new ArgumentOutOfRangeException(nameof(decreaseDefensePercent));
            if (!(bonusDamagePercent >= 0) || double.IsInfinity(bonusDamagePercent))
                throw new ArgumentOutOfRangeException(nameof(bonusDamagePercent));

            Stat stat = step.Scaling switch
            {
                ScalingStat.Attack => Stat.Attack,
                ScalingStat.Defense => Stat.Defense,
                ScalingStat.MaxHP => Stat.HP,
                _ => throw new ArgumentOutOfRangeException(nameof(step))
            };

            // Decrease DEF affects only the level base (#130). Ignore DEF applies to all remaining DEF.
            double remaining = targetEffects?.Effective(Stat.Defense)
                ?? target.Base(Stat.Defense) * (1 - decreaseDefensePercent / 100)
                + target.Gear(Stat.Defense);
            double effective = remaining * (1 - Math.Clamp(attacker[Stat.IgnoreDefense], 0, 100) / 100);
            // Skill upgrades contribute zero in v0.0.1.
            double damage = (attackEffects?.Effective(stat) ?? attacker[stat]) * step.Multiplier * (1 + bonusDamagePercent / 100);
            damage *= DamageFraction(effective);

            if (!settings.AffinitiesEnabled) matchup = Matchup.Neutral;
            double critRate = attacker[Stat.CriticalRate];
            if (matchup == Matchup.Advantage)
                critRate += settings.AdvantageCritPoints;
            else if (matchup == Matchup.Disadvantage)
            {
                critRate += settings.DisadvantageCritPoints;
                damage *= settings.DisadvantageMultiplier;
            }

            HitKind hit = HitKind.Normal;
            if (!step.CannotCrit && Roll(critRate))
            {
                hit = HitKind.Critical;
                damage *= 1 + attacker[Stat.CriticalDamage] / 100;
            }
            else if (matchup == Matchup.Advantage && Roll(settings.StrongChancePercent))
            {
                hit = HitKind.Strong;
                damage *= settings.StrongMultiplier;
            }
            else if (matchup == Matchup.Disadvantage && Roll(settings.WeakChancePercent))
            {
                hit = HitKind.Weak;
                damage *= settings.WeakMultiplier;
            }

            damage *= settings.MinimumRoll + random.NextDouble() * (settings.MaximumRoll - settings.MinimumRoll);
            int final = checked((int)Math.Round(damage, MidpointRounding.AwayFromZero));
            return new DamageResult(Math.Max(1, final), hit, effective);
        }

        private bool Roll(double percent) => random.NextDouble() < percent / 100;
    }
}
