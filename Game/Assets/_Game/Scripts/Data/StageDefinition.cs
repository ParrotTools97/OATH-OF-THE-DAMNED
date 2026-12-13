using System;
using UnityEngine;

namespace Oath.Data
{
    [Serializable]
    public sealed class Wave
    {
        public EnemyDefinition[] Enemies = Array.Empty<EnemyDefinition>();
    }

    [CreateAssetMenu(menuName = "Oath/Stage", fileName = "STAGE_New")]
    public sealed class StageDefinition : ScriptableObject
    {
        public string Id;
        public string DisplayName;
        public Wave[] Waves = Array.Empty<Wave>();
        public bool CarryHP = true;
        public bool CarryCooldowns = true;
    }
}
