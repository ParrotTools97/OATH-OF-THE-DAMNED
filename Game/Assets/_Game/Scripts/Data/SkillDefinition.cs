using UnityEngine;

namespace Oath.Data
{
    public enum SkillKind { Basic, Active, Passive }
    public enum TargetRule { Unassigned, SingleEnemy, AllEnemies, SingleAlly, AllAllies, Self, RandomEnemy, RandomAlly }

    [CreateAssetMenu(menuName = "Oath/Skill", fileName = "SKILL_New")]
    public sealed class SkillDefinition : ScriptableObject
    {
        public string Id;
        public string DisplayName;
        [TextArea] public string Description;
        public SkillKind Kind;
        [Min(0)] public int CooldownTurns;
        public TargetRule Target;
    }
}
