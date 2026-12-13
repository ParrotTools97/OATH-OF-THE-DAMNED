using System;
using System.Collections.Generic;
using NUnit.Framework;
using Oath.Combat;
using Oath.Data;
using Oath.Roster;
using UnityEditor;
using UnityEngine;
using Random = System.Random;

namespace Oath.Tests
{
    public class DamageCalculatorTests
    {
        private BalanceSettings settings;
        private ChampionDefinition source;
        private ChampionDefinition victim;
        private SkillStep step;

        private sealed class Rolls : Random
        {
            private readonly Queue<double> values;
            public Rolls(params double[] values) : base(0) => this.values = new Queue<double>(values);
            public override double NextDouble() => values.Dequeue();
        }

        [SetUp]
        public void SetUp()
        {
            settings = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<BalanceSettings>(
                "Assets/_Game/Data/Settings/BalanceSettings.asset"));
            source = ScriptableObject.CreateInstance<ChampionDefinition>();
            victim = ScriptableObject.CreateInstance<ChampionDefinition>();
            source.Level60Attack = 10000;
            source.Level60Defense = 1200;
            source.Level60HP = 16000;
            step = new SkillStep { Kind = StepKind.DealDamage, Multiplier = 1, Hits = 1 };
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(source);
            UnityEngine.Object.DestroyImmediate(victim);
            UnityEngine.Object.DestroyImmediate(settings);
        }

        private CalculatedStats Stats(ChampionDefinition c) => StatCalculator.Calculate(c, 60, settings);

        private DamageResult Hit(Random random, Matchup matchup = Matchup.Neutral, double decrease = 0, double bonus = 0)
            => new DamageCalculator(settings, random).CalculateHit(Stats(source), Stats(victim), step,
                decrease, bonus, matchup);

        [TestCase(0.9, 0.7, 13232, HitKind.Normal)]
        [TestCase(0.9, 0.5, 12973, HitKind.Normal)]
        [TestCase(0.1, 0.5, 38919, HitKind.Critical)]
        public void WorkedExample(double criticalRoll, double variation, int expected, HitKind kind)
        {
            source.Level60Attack = 5000;
            victim.Level60Defense = 4000;
            settings.IgnoreDefensePercent = 50;
            settings.CriticalDamagePercent = 200;
            step.Multiplier = 4;
            var hit = Hit(new Rolls(criticalRoll, variation), decrease: 60);
            Assert.That(hit.EffectiveDefense, Is.EqualTo(800));
            Assert.That(hit.Hit, Is.EqualTo(kind));
            Assert.That(hit.Damage, Is.EqualTo(expected));
        }

        [Test]
        public void GearSurvivesDecreaseButNotIgnore()
        {
            victim.Level60Defense = 1000;
            settings.IgnoreDefensePercent = 50;
            var plate = ScriptableObject.CreateInstance<ItemDefinition>();
            try
            {
                plate.Slot = EquipmentSlot.Armor;
                plate.Bonuses = new[] { new StatBonus { Stat = Stat.Defense, Amount = 250 } };
                var target = StatCalculator.Calculate(victim, 60, settings, plate);
                var result = new DamageCalculator(settings, new Rolls(0.9, 0.5))
                    .CalculateHit(Stats(source), target, step, decreaseDefensePercent: 60);
                Assert.That(result.EffectiveDefense, Is.EqualTo(325));
            }
            finally { UnityEngine.Object.DestroyImmediate(plate); }
        }

        [Test]
        public void DefenseFloorAndFullBypass()
        {
            victim.Level60Defense = 1000000;
            Assert.That(Hit(new Rolls(0.9, 0.5)).Damage, Is.EqualTo(1500));
            settings.IgnoreDefensePercent = 100;
            Assert.That(Hit(new Rolls(0.9, 0.5)).Damage, Is.EqualTo(10000));
        }

        [TestCase(ScalingStat.Attack, 24000)]
        [TestCase(ScalingStat.Defense, 2880)]
        [TestCase(ScalingStat.MaxHP, 38400)]
        public void UsesSelectedStatMultiplierAndBonus(ScalingStat scaling, int expected)
        {
            step.Scaling = scaling;
            step.Multiplier = 2;
            Assert.That(Hit(new Rolls(0.9, 0.5), bonus: 20).Damage, Is.EqualTo(expected));
        }

        [TestCase(Matchup.Advantage)]
        [TestCase(Matchup.Disadvantage)]
        public void PrototypeDisablesAllAffinityEffects(Matchup matchup)
        {
            var hit = Hit(new Rolls(0.2, 0.5), matchup);
            Assert.That(hit.Hit, Is.EqualTo(HitKind.Normal));
            Assert.That(hit.Damage, Is.EqualTo(10000));
        }

        [TestCase(Matchup.Advantage, 0.29, HitKind.Strong, 13000)]
        [TestCase(Matchup.Advantage, 0.30, HitKind.Normal, 10000)]
        [TestCase(Matchup.Disadvantage, 0.34, HitKind.Weak, 5600)]
        [TestCase(Matchup.Disadvantage, 0.35, HitKind.Normal, 8000)]
        public void ConditionalHitRolls(Matchup matchup, double roll, HitKind kind, int expected)
        {
            settings.AffinitiesEnabled = true;
            settings.Accuracy = 400;
            var hit = Hit(new Rolls(0.9, roll, 0.5), matchup);
            Assert.That(hit.Hit, Is.EqualTo(kind));
            Assert.That(hit.Damage, Is.EqualTo(expected));
            Assert.That(hit.AllowsAttachedDebuffs, Is.EqualTo(kind != HitKind.Weak));
        }

        [TestCase(Matchup.Neutral, 15, 0.14, 15000)]
        [TestCase(Matchup.Advantage, 15, 0.29, 15000)]
        [TestCase(Matchup.Advantage, 100, 0.99, 15000)]
        [TestCase(Matchup.Disadvantage, 30, 0.14, 12000)]
        public void CriticalSkipsSpecialRoll(Matchup matchup, int rate, double roll, int expected)
        {
            settings.AffinitiesEnabled = true;
            settings.CriticalRatePercent = rate;
            var hit = Hit(new Rolls(roll, 0.5), matchup);
            Assert.That(hit.Hit, Is.EqualTo(HitKind.Critical));
            Assert.That(hit.Damage, Is.EqualTo(expected));
        }

        [Test]
        public void DisadvantageRemovesFifteenCriticalPoints()
        {
            settings.AffinitiesEnabled = true;
            Assert.That(Hit(new Rolls(0, 0, 0.5), Matchup.Disadvantage).Hit, Is.EqualTo(HitKind.Weak));
        }

        [Test]
        public void VariationAndMinimumDamage()
        {
            Assert.That(Hit(new Rolls(0.9, 0)).Damage, Is.EqualTo(9500));
            Assert.That(Hit(new Rolls(0.9, 0.999999)).Damage, Is.EqualTo(10500));
            source.Level60Attack = 1;
            step.Multiplier = 0.1f;
            Assert.That(Hit(new Rolls(0.9, 0)).Damage, Is.EqualTo(1));
        }

        [Test]
        public void ReadsBalanceAssetAndRoundsOnce()
        {
            settings.DefenseFloor = 0.25;
            settings.DefenseWeight = 0.75;
            settings.DefenseScale = 100;
            settings.MinimumRoll = settings.MaximumRoll = 1;
            victim.Level60Defense = 100;
            Assert.That(Hit(new Rolls(0.9, 0)).Damage, Is.EqualTo(5259));
            victim.Level60Defense = 0;
            source.Level60Attack = 3;
            step.Multiplier = 1.5f;
            Assert.That(Hit(new Rolls(0.9, 0)).Damage, Is.EqualTo(5));
        }

        [Test]
        public void SeedReplaysTheSameSequence()
        {
            var first = new Random(123);
            var replay = new Random(123);
            var values = new HashSet<int>();
            for (int i = 0; i < 32; i++)
            {
                var hit = Hit(first);
                values.Add(hit.Damage);
                Assert.That(Hit(replay), Is.EqualTo(hit));
            }
            Assert.That(values.Count, Is.GreaterThan(1));
        }

        [Test]
        public void InvalidStepsDoNotConsumeRolls()
        {
            var empty = new Rolls();
            Assert.Throws<ArgumentOutOfRangeException>(() => Hit(empty, decrease: 101));
            step.Kind = StepKind.Heal;
            Assert.Throws<ArgumentException>(() => Hit(empty));
            step.Kind = StepKind.DealDamage;
            step.Multiplier = 0;
            Assert.Throws<ArgumentException>(() => Hit(empty));
        }
    }
}
