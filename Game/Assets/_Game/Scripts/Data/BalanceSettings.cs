using UnityEngine;

namespace Oath.Data
{
    [CreateAssetMenu(menuName = "Oath/Balance Settings", fileName = "BalanceSettings")]
    public sealed class BalanceSettings : ScriptableObject
    {
        public string Id;
        public LevelCurve LevelCurve;

        [Header("Shared champion stats (percentages in points)")]
        [Range(0, 100)] public int CriticalRatePercent;
        [Min(0)] public int CriticalDamagePercent;
        [Min(0)] public int Resistance;
        [Min(0)] public int Accuracy;
        [Range(0, 100)] public int IgnoreDefensePercent;

        [Header("Combat")]
        public double MeterPerSpeedPerTick;
        public double DefenseFloor;
        public double DefenseWeight;
        public double DefenseScale;
        public double MinimumRoll;
        public double MaximumRoll;
        [Range(0, 100)] public int ResistCapPercent;
        [Min(1)] public int MaxBuffs;
        [Min(1)] public int MaxDebuffs;
        [Min(1)] public int MaxPoisonStacks;

        [Header("Affinities")]
        public bool AffinitiesEnabled;
        [Range(0, 100)] public int StrongChancePercent;
        public double StrongMultiplier;
        [Range(0, 100)] public int WeakChancePercent;
        public double WeakMultiplier;
        public double DisadvantageMultiplier;
        public int AdvantageCritPoints;
        public int DisadvantageCritPoints;
    }
}
