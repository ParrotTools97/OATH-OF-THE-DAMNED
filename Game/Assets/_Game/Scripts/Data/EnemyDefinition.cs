using System;
using UnityEngine;

namespace Oath.Data
{
    public enum RuleCondition { Always, AllyBelowHP, MultipleEnemiesAlive, MissingSelfBuff, MissingAllyBuff,
        EnemyBelowHP, NoTeamDefense, NeedsFormation }
    public enum TargetPriority { SkillTarget, LowestHPEnemy, HighestHPEnemy, RandomEnemy, LowestHPAlly, Self,
        HighestAttack, HighestSpeed }

    [Serializable]
    public struct EnemyRule
    {
        public RuleCondition Condition;
        [Range(0, 100)] public int HPThresholdPercent;
        public EffectDefinition RequiredBuff;
        public SkillDefinition Skill;
        public TargetPriority Priority;
    }

    [CreateAssetMenu(menuName = "Oath/Enemy", fileName = "ENEMY_New")]
    public sealed class EnemyDefinition : ChampionDefinition
    {
        public bool IsBoss;
        public bool Elite;
        public SkillDefinition Toll;
        public int EarlyShield, LateShield;
        public float BrokenMultiplier;
        public string Warning;
        public bool ImmuneToStun, ImmuneToProvoke;
        [Range(0,1)] public float PoisonFactor = 1, MeterLossFactor = 1;
        public StatBonus[] BaseOverrides = Array.Empty<StatBonus>();
        [Tooltip("First matching available skill wins. The basic attack is the fallback.")]
        public EnemyRule[] Rules = Array.Empty<EnemyRule>();
    }
}
