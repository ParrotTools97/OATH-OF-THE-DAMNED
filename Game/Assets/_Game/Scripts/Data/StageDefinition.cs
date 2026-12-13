using System;
using UnityEngine;

namespace Oath.Data
{
    [Serializable]
    public sealed class Wave
    {
        public string Name;
        public EnemyDefinition[] Enemies = Array.Empty<EnemyDefinition>();
    }

    [Serializable]
    public sealed class PartySlot
    {
        public ChampionDefinition Champion;
        public ItemDefinition[] Items = Array.Empty<ItemDefinition>();
    }

    [CreateAssetMenu(menuName = "Oath/Stage", fileName = "STAGE_New")]
    public sealed class StageDefinition : ScriptableObject
    {
        public string Id;
        public string DisplayName;
        public BalanceSettings Settings;
        public PartySlot[] Party = Array.Empty<PartySlot>();
        public Wave[] Waves = Array.Empty<Wave>();
        public bool CarryHP = true;
        public bool CarryCooldowns = true;
    }
}
