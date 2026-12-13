using System.Linq;
using NUnit.Framework;
using Oath.Data;
using Oath.Combat;
using UnityEditor;

namespace Oath.Tests
{
    public class EnduraTests
    {
        private StageDefinition stage;

        [SetUp]
        public void Load()
        {
            stage = AssetDatabase.LoadAssetAtPath<StageDefinition>("Assets/_Game/Data/Stages/STAGE_Endura.asset");
            Assert.IsNotNull(stage);
            Assert.IsNotNull(stage.Settings);
        }

        [Test]
        public void InspectorReferencesResolve()
        {
            Assert.AreEqual(4, stage.Party.Length);
            Assert.AreEqual(12, stage.Party.SelectMany(x => x.Items).Where(x => x != null).Distinct().Count());
            Assert.AreEqual(new[] {2,3,4,1}, stage.Waves.Select(w => w.Enemies.Length).ToArray());
            foreach (var slot in stage.Party)
            {
                Assert.AreEqual(3, slot.Items.Select(i => i.Slot).Distinct().Count());
                Assert.NotNull(slot.Champion.Passive);
                Assert.NotNull(slot.Champion.Active2);
            }
            foreach (var unit in stage.Party.Select(p => p.Champion).Concat(stage.Waves.SelectMany(w => w.Enemies)))
            {
                Assert.NotNull(unit.Basic);
                Assert.NotNull(unit.Active1);
                foreach (var skill in new[] {unit.Basic,unit.Active1,unit.Active2,unit.Passive}.Where(x=>x!=null))
                    foreach (var step in skill.Steps.Where(x=>x.Kind==StepKind.ApplyEffect))
                        Assert.NotNull(step.Effect, skill.Id);
            }
            Assert.True(stage.Waves[3].Enemies[0].Toll.Steps[0].CannotCrit);
        }
    }
}
