using UnityEngine;

namespace Oath.Data
{
    public enum ChampionRole { Attack, Defense, HP, Support }
    public enum Affinity { Unassigned, Arcane, Primal, Might, Void }

    [CreateAssetMenu(menuName = "Oath/Champion", fileName = "CHAMP_New")]
    public class ChampionDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string Id;
        public string DisplayName;
        public ChampionRole Role;
        public string FactionId;
        public Affinity Affinity;

        [Header("Level 60, one star, without equipment")]
        [Min(1)] public int Level60HP;
        [Min(1)] public int Level60Attack;
        [Min(1)] public int Level60Defense;
        [Min(1)] public int Speed;

        [Header("Presentation (optional)")]
        public GameObject ModelPrefab;
        public Sprite Portrait;

        [Header("Skills")]
        public SkillDefinition Basic;
        public SkillDefinition Active1;
        public SkillDefinition Active2;
        public SkillDefinition Passive;
    }
}
