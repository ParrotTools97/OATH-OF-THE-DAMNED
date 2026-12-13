using UnityEngine;

namespace Oath.Data
{
    public enum EffectKind { Buff, Debuff }
    public enum EffectType
    {
        IncreaseAttack, IncreaseDefense, IncreaseSpeed, ContinuousHeal,
        DecreaseDefense, DecreaseSpeed, Poison, Stun, HealReduction,
        Shield, Strengthen, DecreaseAttack, DecreaseAccuracy, Provoke, AllyProtection, BlockPassiveSkills
    }

    [CreateAssetMenu(menuName = "Oath/Effect", fileName = "EFF_New")]
    public sealed class EffectDefinition : ScriptableObject
    {
        public string Id;
        public string DisplayName;
        public EffectKind Kind;
        public EffectType Type;
        [Min(0)] public float StrengthPercent;
        public bool Resistible;
        [Tooltip("One means refresh. Poison uses the global stack limit.")]
        [Min(1)] public int MaxStacks = 1;
        public Sprite Icon;
        public GameObject VisualEffect;

        public int StackLimit(BalanceSettings settings) =>
            Type == EffectType.Poison ? settings.MaxPoisonStacks : MaxStacks;
    }
}
