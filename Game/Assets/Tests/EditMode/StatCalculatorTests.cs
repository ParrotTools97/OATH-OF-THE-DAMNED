using System;
using System.Collections.Generic;
using NUnit.Framework;
using Oath.Data;
using Oath.Roster;
using UnityEditor;
using UnityEngine;

namespace Oath.Tests
{
    public class StatCalculatorTests
    {
        private const double Tolerance = 1e-8;
        private const string Data = "Assets/_Game/Data/";
        private readonly List<ScriptableObject> temporary = new List<ScriptableObject>();
        private BalanceSettings settings;
        private ChampionDefinition attacker;

        private static ChampionDefinition Champion(string role) =>
            AssetDatabase.LoadAssetAtPath<ChampionDefinition>(Data + "Champions/CHAMP_Test" + role + ".asset");

        [SetUp]
        public void SetUp()
        {
            attacker = Champion("Attacker");
            settings = UnityEngine.Object.Instantiate(
                AssetDatabase.LoadAssetAtPath<BalanceSettings>(Data + "Settings/BalanceSettings.asset"));
            temporary.Add(settings);
            settings.LevelCurve = UnityEngine.Object.Instantiate(settings.LevelCurve);
            temporary.Add(settings.LevelCurve);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var obj in temporary) UnityEngine.Object.DestroyImmediate(obj);
            temporary.Clear();
        }

        private ItemDefinition Item(EquipmentSlot slot, params (Stat stat, int amount)[] bonuses)
        {
            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            temporary.Add(item);
            item.Slot = slot;
            item.Bonuses = Array.ConvertAll(bonuses, x => new StatBonus { Stat = x.stat, Amount = x.amount });
            return item;
        }

        [TestCase("Attacker")]
        [TestCase("Defender")]
        [TestCase("HP")]
        [TestCase("Support")]
        public void ReferenceLevelsScaleOnlyPrimaryStats(string role)
        {
            var c = Champion(role);
            var first = StatCalculator.Calculate(c, 1, settings);
            var last = StatCalculator.Calculate(c, 60, settings);
            Assert.That(last[Stat.HP], Is.EqualTo(c.Level60HP));
            Assert.That(last[Stat.Attack], Is.EqualTo(c.Level60Attack));
            Assert.That(last[Stat.Defense], Is.EqualTo(c.Level60Defense));
            Assert.That(first[Stat.Speed], Is.EqualTo(c.Speed));
            foreach (Stat stat in Enum.GetValues(typeof(Stat)))
            {
                bool grows = stat == Stat.HP || stat == Stat.Attack || stat == Stat.Defense;
                double expected = grows ? last[stat] * 6.48 / 11.01 : last[stat];
                Assert.That(first[stat], Is.EqualTo(expected).Within(Tolerance), stat.ToString());
            }
        }

        [TestCase(2, 6.521111111111111)]
        [TestCase(10, 6.85)]
        [TestCase(25, 7.585)]
        [TestCase(59, 10.865)]
        public void GearIsAddedAfterInterpolation(int level, double multiplier)
        {
            var sword = Item(EquipmentSlot.Weapon, (Stat.Attack, 250));
            var stats = StatCalculator.Calculate(attacker, level, settings, sword);
            Assert.That(stats[Stat.Attack], Is.EqualTo(1300 * multiplier / 11.01 + 250).Within(Tolerance));
        }

        [Test]
        public void FullLoadoutPreservesBaseForPercentageEffects()
        {
            var sword = Item(EquipmentSlot.Weapon, (Stat.Attack, 250));
            var plate = Item(EquipmentSlot.Armor, (Stat.Defense, 250));
            var ring = Item(EquipmentSlot.Accessory, (Stat.Speed, 15));
            var stats = StatCalculator.Calculate(attacker, 60, settings, sword, plate, ring);
            Assert.That(stats[Stat.Attack], Is.EqualTo(1550));
            Assert.That(stats.Base(Stat.Attack) * 0.25, Is.EqualTo(325));
            Assert.That(stats[Stat.Defense], Is.EqualTo(1150));
            Assert.That(stats[Stat.Speed], Is.EqualTo(115));
            Assert.That(StatCalculator.Calculate(attacker, 60, settings)[Stat.Attack], Is.EqualTo(1300));
            Assert.That(stats.Gear(Stat.Attack), Is.EqualTo(250));
        }

        [Test]
        public void BonusesAcrossSlotsAddInPercentagePoints()
        {
            var axe = Item(EquipmentSlot.Weapon, (Stat.Attack, 150), (Stat.CriticalRate, 10));
            var mail = Item(EquipmentSlot.Armor, (Stat.Defense, 125), (Stat.HP, 1250));
            var amulet = Item(EquipmentSlot.Accessory, (Stat.CriticalRate, 10), (Stat.CriticalDamage, 20));
            var stats = StatCalculator.Calculate(attacker, 60, settings, axe, mail, amulet);
            Assert.That(stats[Stat.CriticalRate], Is.EqualTo(35));
            Assert.That(stats[Stat.CriticalDamage], Is.EqualTo(70));
            Assert.That(stats[Stat.HP], Is.EqualTo(15250));
            Assert.That(stats[Stat.Defense], Is.EqualTo(1025));
        }

        [Test]
        public void PartialLoadoutAndSharedDefaults()
        {
            var armor = Item(EquipmentSlot.Armor, (Stat.HP, 2500));
            var stats = StatCalculator.Calculate(Champion("Defender"), 60, settings, null, armor, null);
            Assert.That(stats[Stat.HP], Is.EqualTo(20500));
            Assert.That(stats[Stat.Resistance], Is.EqualTo(30));
            Assert.That(stats[Stat.Accuracy], Is.Zero);
            Assert.That(stats[Stat.IgnoreDefense], Is.Zero);
        }

        [Test]
        public void ReadsTunedValuesAndDoesNotMutateData()
        {
            settings.Resistance = 47;
            settings.IgnoreDefensePercent = 7;
            settings.LevelCurve.Points[0] = new LevelPoint(1, 5.505);
            var spear = Item(EquipmentSlot.Weapon, (Stat.Attack, 150), (Stat.Accuracy, 40));
            var robe = Item(EquipmentSlot.Armor, (Stat.Defense, 100), (Stat.Resistance, 40));
            var charm = Item(EquipmentSlot.Accessory, (Stat.Accuracy, 60));
            var stats = StatCalculator.Calculate(attacker, 1, settings, spear, robe, charm);
            Assert.That(stats[Stat.HP], Is.EqualTo(7000).Within(Tolerance));
            Assert.That(stats[Stat.Resistance], Is.EqualTo(87));
            Assert.That(stats[Stat.Accuracy], Is.EqualTo(100));
            Assert.That(stats[Stat.IgnoreDefense], Is.EqualTo(7));
            Assert.That(settings.Resistance, Is.EqualTo(47));
            Assert.That(attacker.Level60HP, Is.EqualTo(14000));
            Assert.That(spear.Bonuses[1].Amount, Is.EqualTo(40));
        }

        [TestCase(0)]
        [TestCase(61)]
        public void RejectsOutOfRangeLevel(int level) =>
            Assert.Throws<ArgumentOutOfRangeException>(() => StatCalculator.Calculate(attacker, level, settings));

        [Test]
        public void RejectsDuplicateSlots() =>
            Assert.Throws<ArgumentException>(() => StatCalculator.Calculate(attacker, 60, settings,
                Item(EquipmentSlot.Weapon), Item(EquipmentSlot.Weapon)));

        [Test]
        public void RejectsInvalidCurves()
        {
            var curve = settings.LevelCurve;
            curve.Points[1] = curve.Points[0];
            Assert.Throws<ArgumentException>(() => StatCalculator.Calculate(attacker, 25, settings));
            curve.Points = new[] { new LevelPoint(1, 1), new LevelPoint(60, 0) };
            Assert.Throws<ArgumentException>(() => StatCalculator.Calculate(attacker, 60, settings));
            curve.Points = new[] { new LevelPoint(1, 1), new LevelPoint(50, 2) };
            Assert.Throws<ArgumentException>(() => StatCalculator.Calculate(attacker, 1, settings));
        }
    }
}
