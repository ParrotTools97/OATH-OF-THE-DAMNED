using System;
using UnityEngine;

namespace Oath.Data
{
    [Serializable]
    public struct LevelPoint
    {
        [Min(1)] public int Level;
        public double Multiplier;

        public LevelPoint(int level, double multiplier)
        {
            Level = level;
            Multiplier = multiplier;
        }
    }

    [CreateAssetMenu(menuName = "Oath/Level Curve", fileName = "LevelCurve")]
    public sealed class LevelCurve : ScriptableObject
    {
        public string Id;
        [Tooltip("Ascending raw multipliers. Normalize against the final point before scaling level-60 stats.")]
        public LevelPoint[] Points = Array.Empty<LevelPoint>();
    }
}
