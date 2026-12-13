using System;
using UnityEngine;

namespace Oath.Data
{
    public enum EquipmentSlot { Weapon, Armor, Accessory }
    public enum Stat { HP, Attack, Defense, Speed, CriticalRate, CriticalDamage, Resistance, Accuracy, IgnoreDefense }

    [Serializable]
    public struct StatBonus
    {
        public Stat Stat;
        [Tooltip("Flat points. For critical rate, critical damage and Ignore DEF use percentage points.")]
        public int Amount;
    }

    [CreateAssetMenu(menuName = "Oath/Item", fileName = "ITEM_New")]
    public sealed class ItemDefinition : ScriptableObject
    {
        public string Id;
        public string DisplayName;
        public EquipmentSlot Slot;
        public StatBonus[] Bonuses = Array.Empty<StatBonus>();
        public Sprite Icon;
    }
}
