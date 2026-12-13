using System;
using System.Collections.Generic;
using Oath.Data;

namespace Oath.Roster
{
    /// <summary>Snapshot before combat effects. Rates and critical damage use percentage points.</summary>
    public sealed class CalculatedStats
    {
        private readonly Dictionary<Stat, double> levelBase;
        private readonly Dictionary<Stat, int> equipment;

        internal CalculatedStats(Dictionary<Stat, double> levelBase, Dictionary<Stat, int> equipment)
        {
            this.levelBase = levelBase;
            this.equipment = equipment;
        }

        // Percentage effects use this value, never the equipped total.
        public double Base(Stat stat) => levelBase[stat];
        public int Gear(Stat stat) => equipment.TryGetValue(stat, out int value) ? value : 0;
        public double this[Stat stat] => Base(stat) + Gear(stat);
    }

    public static class StatCalculator
    {
        public static CalculatedStats Calculate(ChampionDefinition champion, int level,
            BalanceSettings settings, params ItemDefinition[] items)
        {
            if (champion == null) throw new ArgumentNullException(nameof(champion));
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            if (items == null) throw new ArgumentNullException(nameof(items));
            if (settings.LevelCurve == null) throw new ArgumentException("Missing level curve.", nameof(settings));

            double scale = LevelScale(settings.LevelCurve.Points, level);
            var levelBase = new Dictionary<Stat, double>
            {
                [Stat.HP] = champion.Level60HP * scale,
                [Stat.Attack] = champion.Level60Attack * scale,
                [Stat.Defense] = champion.Level60Defense * scale,
                [Stat.Speed] = champion.Speed,
                [Stat.CriticalRate] = settings.CriticalRatePercent,
                [Stat.CriticalDamage] = settings.CriticalDamagePercent,
                [Stat.Resistance] = settings.Resistance,
                [Stat.Accuracy] = settings.Accuracy,
                [Stat.IgnoreDefense] = settings.IgnoreDefensePercent
            };

            if (champion is EnemyDefinition enemy)
                foreach (var stat in enemy.BaseOverrides) levelBase[stat.Stat] = stat.Amount;
            var slots = new HashSet<EquipmentSlot>();
            var gear = new Dictionary<Stat, int>();
            foreach (var item in items)
            {
                if (item == null) continue; // Empty slot.
                if (!slots.Add(item.Slot))
                    throw new ArgumentException($"Duplicate equipment slot: {item.Slot}.", nameof(items));
                foreach (var bonus in item.Bonuses)
                {
                    if (!levelBase.ContainsKey(bonus.Stat))
                        throw new ArgumentException($"Unknown stat: {bonus.Stat}.", nameof(items));
                    gear.TryGetValue(bonus.Stat, out int previous);
                    gear[bonus.Stat] = checked(previous + bonus.Amount);
                }
            }
            return new CalculatedStats(levelBase, gear);
        }

        private static double LevelScale(LevelPoint[] points, int level)
        {
            // The stored stats are anchored at level 60, even if an asset is missing a row.
            if (points == null || points.Length < 2 || points[0].Level != 1 || points[^1].Level != 60)
                throw new ArgumentException("Curve must cover levels 1 through 60.", nameof(points));
            for (int i = 0; i < points.Length; i++)
            {
                double m = points[i].Multiplier;
                if (!(m > 0) || double.IsInfinity(m) || (i > 0 && points[i].Level <= points[i - 1].Level))
                    throw new ArgumentException("Expected ascending levels and positive finite multipliers.", nameof(points));
            }

            if (level < points[0].Level || level > points[^1].Level)
                throw new ArgumentOutOfRangeException(nameof(level));
            if (level == points[^1].Level) return 1;

            int upper = 1;
            while (points[upper].Level < level) upper++;
            var a = points[upper - 1];
            var b = points[upper];
            double t = (double)(level - a.Level) / (b.Level - a.Level);
            return (a.Multiplier + t * (b.Multiplier - a.Multiplier)) / points[^1].Multiplier;
        }
    }
}
