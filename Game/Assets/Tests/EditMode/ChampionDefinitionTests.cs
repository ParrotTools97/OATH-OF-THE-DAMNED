using NUnit.Framework;
using Oath.Data;
using UnityEditor;
using UnityEngine;

namespace Oath.Tests
{
    public class ChampionDefinitionTests
    {
        private const string Path = "Assets/_Game/Data/Champions/CHAMP_TestAttacker.asset";

        [Test]
        public void TestAttackerHasUngearedLevel60Stats()
        {
            var champion = AssetDatabase.LoadAssetAtPath<ChampionDefinition>(Path);
            Assert.That(champion, Is.Not.Null);
            Assert.That(champion.Id, Is.EqualTo("champion_test_attacker"));
            Assert.That(champion.Role, Is.EqualTo(ChampionRole.Attack));
            Assert.That(champion.Level60HP, Is.EqualTo(14000));
            Assert.That(champion.Level60Attack, Is.EqualTo(1300));
            Assert.That(champion.Level60Defense, Is.EqualTo(900));
            Assert.That(champion.Speed, Is.EqualTo(100));
        }

        [Test]
        public void InspectorHasFourDistinctPersistentSkillReferences()
        {
            var champion = AssetDatabase.LoadAssetAtPath<ChampionDefinition>(Path);
            Assert.That(champion, Is.Not.Null);
            var inspector = new SerializedObject(champion);
            var skills = new[] { champion.Basic, champion.Active1, champion.Active2, champion.Passive };
            var fields = new[] { "Basic", "Active1", "Active2", "Passive" };
            var kinds = new[] { SkillKind.Basic, SkillKind.Active, SkillKind.Active, SkillKind.Passive };
            CollectionAssert.AllItemsAreUnique(skills);
            for (int i = 0; i < fields.Length; i++)
            {
                Assert.That(skills[i] != null, Is.True, fields[i]);
                Assert.That(AssetDatabase.Contains(skills[i]), Is.True);
                Assert.That(inspector.FindProperty(fields[i]).objectReferenceValue, Is.EqualTo(skills[i]));
                Assert.That(skills[i].Kind, Is.EqualTo(kinds[i]));
                Assert.That(skills[i].Id, Is.Not.Null.And.Not.Empty);
            }
        }
    }
}
