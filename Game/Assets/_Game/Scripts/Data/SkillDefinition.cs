using UnityEngine;

namespace Oath.Data
{
    public enum SkillKind { Basic, Active, Passive }
    public enum TargetRule { Unassigned, SingleEnemy, AllEnemies, SingleAlly, AllAllies, Self, RandomEnemy, RandomAlly }

    public enum StepKind { DealDamage, Heal, ApplyEffect, ChangeTurnMeter, Cleanse }
    public enum ScalingStat { Attack, Defense, MaxHP }
    public enum StepTargets { Selected, Allies, LowestAlly }
    public enum Trigger { None, Kill, AllyAttacked, TurnStart, RunStart, Threshold, BossPhase }

    [System.Serializable]
    public struct SkillStep
    {
        public StepKind Kind;
        public StepTargets Targets;
        public bool CasterHP;
        public float BelowHP, BonusPercent, ArmoredChance;
        public bool CannotCrit;
        public ScalingStat Scaling;
        [Tooltip("Stat multiplier for damage or healing. Use 0.15 for 15% of max HP.")]
        public float Multiplier;
        [Min(1)] public int Hits;
        [Tooltip("References a specific strength of the effect.")]
        public EffectDefinition Effect;
        [Min(1)] public int DurationTurns;
        [Range(0, 100)] public float PlacementPercent;
        public bool SkipResistance;
        [Tooltip("Positive adds meter, negative removes it.")]
        public float TurnMeterPoints;
    }

    [CreateAssetMenu(menuName = "Oath/Skill", fileName = "SKILL_New")]
    public sealed class SkillDefinition : ScriptableObject
    {
        public string Id;
        public string DisplayName;
        [TextArea] public string Description;
        public SkillKind Kind;
        public Trigger Trigger;
        public float ThresholdPercent, BonusPercent, MaxBonusPercent;
        [Min(0)] public int CooldownTurns;
        public TargetRule Target;
        public SkillStep[] Steps = System.Array.Empty<SkillStep>();
    }
}
