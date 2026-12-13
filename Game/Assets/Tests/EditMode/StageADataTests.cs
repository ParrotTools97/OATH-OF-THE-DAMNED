using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Oath.Data;
using UnityEditor;
using UnityEngine;

namespace Oath.Tests
{
    public class StageADataTests
    {
        private const string Data = "Assets/_Game/Data/";

        private static T Load<T>(string name) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(Data + name + ".asset");
            Assert.That(asset != null, Is.True, name);
            return asset;
        }

        [Test]
        public void BalanceMatchesPrototypeRules()
        {
            var b = Load<BalanceSettings>("Settings/BalanceSettings");
            Assert.That(b.Id, Is.EqualTo("balance_settings"));
            Assert.That(new[] { b.CriticalRatePercent, b.CriticalDamagePercent, b.Resistance, b.Accuracy, b.IgnoreDefensePercent },
                Is.EqualTo(new[] { 15, 50, 30, 0, 0 }));
            Assert.That(new[] { b.MeterPerSpeedPerTick, b.DefenseFloor, b.DefenseWeight, b.DefenseScale, b.MinimumRoll, b.MaximumRoll },
                Is.EqualTo(new[] { 0.07, 0.15, 0.85, 1500, 0.95, 1.05 }));
            Assert.That(new[] { b.ResistCapPercent, b.MaxBuffs, b.MaxDebuffs, b.MaxPoisonStacks },
                Is.EqualTo(new[] { 85, 10, 10, 10 }));
            Assert.That(b.AffinitiesEnabled, Is.False);
            Assert.That(new[] { b.StrongChancePercent, b.WeakChancePercent, b.AdvantageCritPoints, b.DisadvantageCritPoints },
                Is.EqualTo(new[] { 30, 35, 15, -15 }));
            Assert.That(new[] { b.StrongMultiplier, b.WeakMultiplier, b.DisadvantageMultiplier },
                Is.EqualTo(new[] { 1.30, 0.70, 0.80 }));
        }

        [Test]
        public void SettingsReferenceTheSevenApprovedCurvePoints()
        {
            var curve = Load<LevelCurve>("Settings/LevelCurve");
            Assert.That(Load<BalanceSettings>("Settings/BalanceSettings").LevelCurve, Is.EqualTo(curve));
            Assert.That(curve.Id, Is.EqualTo("level_curve"));
            Assert.That(curve.Points.Select(p => p.Level), Is.EqualTo(new[] { 1, 10, 20, 30, 40, 50, 60 }));
            Assert.That(curve.Points.Select(p => p.Multiplier),
                Is.EqualTo(new[] { 6.48, 6.85, 7.30, 7.87, 8.57, 9.56, 11.01 }));
        }

        [TestCase("Attacker", ChampionRole.Attack, 14000, 1300, 900, 100)]
        [TestCase("Defender", ChampionRole.Defense, 18000, 900, 1300, 95)]
        [TestCase("HP", ChampionRole.HP, 20000, 850, 1100, 98)]
        [TestCase("Support", ChampionRole.Support, 16000, 950, 1050, 105)]
        public void ChampionMatchesReference(string label, ChampionRole role, int hp, int atk, int def, int spd)
        {
            var c = Load<ChampionDefinition>("Champions/CHAMP_Test" + label);
            Assert.That(c.Id, Is.EqualTo("champion_test_" + label.ToLowerInvariant()));
            Assert.That(c.Role, Is.EqualTo(role));
            Assert.That(new[] { c.Level60HP, c.Level60Attack, c.Level60Defense, c.Speed },
                Is.EqualTo(new[] { hp, atk, def, spd }));
        }

        [Test]
        public void AllSixteenSkillsAreDistinctAndLinkedToTheirOwner()
        {
            var ids = new HashSet<string>();
            foreach (var label in new[] { "Attacker", "Defender", "HP", "Support" })
            {
                var c = Load<ChampionDefinition>("Champions/CHAMP_Test" + label);
                var slots = new[] { c.Basic, c.Active1, c.Active2, c.Passive };
                var kinds = new[] { SkillKind.Basic, SkillKind.Active, SkillKind.Active, SkillKind.Passive };
                for (int i = 0; i < slots.Length; i++)
                {
                    var skill = slots[i];
                    Assert.That(skill != null && AssetDatabase.Contains(skill), Is.True, label);
                    Assert.That(skill.Id, Does.StartWith("skill_test_" + label.ToLowerInvariant() + "_"));
                    Assert.That(ids.Add(skill.Id), Is.True, skill.Id);
                    Assert.That(skill.Kind, Is.EqualTo(kinds[i]));
                }
            }
        }

        [Test]
        public void EncounterDefinitionsExposeNestedInspectorFields()
        {
            var stage = ScriptableObject.CreateInstance<StageDefinition>();
            var enemy = ScriptableObject.CreateInstance<EnemyDefinition>();
            var skill = ScriptableObject.CreateInstance<SkillDefinition>();
            var effect = ScriptableObject.CreateInstance<EffectDefinition>();
            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            try
            {
                effect.Type = EffectType.Poison;
                Assert.That(effect.StackLimit(Load<BalanceSettings>("Settings/BalanceSettings")), Is.EqualTo(10));
                skill.Steps = new[] { new SkillStep { Kind = StepKind.ApplyEffect, Effect = effect } };
                enemy.Rules = new[] { new EnemyRule { Skill = skill } };
                stage.Waves = new[] { new Wave { Enemies = new[] { enemy } } };
                item.Bonuses = new[] { new StatBonus { Stat = Stat.Speed, Amount = 15 } };
                Assert.That(stage.CarryHP && stage.CarryCooldowns, Is.True);
                Check(stage, "Waves.Array.data[0].Enemies.Array.data[0]", enemy);
                Check(enemy, "Rules.Array.data[0].Skill", skill);
                Check(skill, "Steps.Array.data[0].Effect", effect);
                using var inspector = new SerializedObject(item);
                Assert.That(inspector.FindProperty("Bonuses.Array.data[0].Amount").intValue, Is.EqualTo(15));
            }
            finally
            {
                foreach (var obj in new ScriptableObject[] { stage, enemy, skill, effect, item })
                    Object.DestroyImmediate(obj);
            }
        }

        private static void Check(Object owner, string path, Object expected)
        {
            using var inspector = new SerializedObject(owner);
            Assert.That(inspector.FindProperty(path).objectReferenceValue, Is.EqualTo(expected));
        }
    }
}
