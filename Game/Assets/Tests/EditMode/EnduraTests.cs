using System.Linq;
using NUnit.Framework;
using Oath.Data;
using Oath.Combat;
using Oath.Tools;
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
        public void EquippedRunAndOpenerUseRealData()
        {
            var run = new DungeonRun(stage, 125);
            Assert.AreEqual(14750, run.Battle.Fighters[0].MaxHP);
            Assert.AreEqual(109, run.Battle.Fighters[1].Effects.Meter.Speed);
            Assert.True(run.Battle.Fighters.Take(4).All(f => f.Effects.Meter.Points == 10));
            Assert.AreEqual(20, run.Battle.Fighters[4].Effects.Stats[Stat.Resistance]);
            Assert.Throws<System.InvalidOperationException>(() => run.Advance());
        }

        [Test]
        public void ReplayAndWaveTransitions()
        {
            string Trace()
            {
                var waves = new System.Collections.Generic.List<string>();
                var run = EnduraSimulation.Run(stage, 125, true, Strategy.Burst, b =>
                {
                    if (waves.Count > 0) Assert.False(b.History.TakeWhile(e => e.Kind != BattleEventKind.TurnStarted)
                        .Any(e => e.Kind == BattleEventKind.MeterChanged));
                    waves.Add(string.Join("|", b.History.Select(e => $"{e.Kind}/{e.Name}/{e.Detail}/{e.Amount}")));
                });
                Assert.AreEqual(BattleOutcome.Victory, run.Outcome);
                Assert.AreEqual(4, waves.Count);
                Assert.That(waves.Last(), Does.Contain("Charging"));
                Assert.That(waves.Last(), Does.Contain("PhaseChanged"));
                return string.Join(";", waves);
            }
            Assert.AreEqual(Trace(), Trace());
        }

        [Test]
        public void TransitionPreservesHealthCooldownsAndStacksOnly()
        {
            double[] hp = null, defense = null;
            int[][] cooldowns = null;
            int visited = 0;
            var run = new DungeonRun(stage, 125);
            while (true)
            {
                var b = run.Battle;
                var party = b.Fighters.Take(4).ToArray();
                if (visited++ > 0)
                    for (int i = 0; i < party.Length; ++i)
                    {
                        var f = party[i];
                        Assert.AreEqual(hp[i], f.HP);
                        Assert.AreEqual(defense[i], f.Effects.BonusDefense);
                        Assert.AreEqual(cooldowns[i], f.Skills.Select(f.Cooldown).ToArray());
                        Assert.IsEmpty(f.Effects.Active);
                        Assert.AreEqual(0m, f.Effects.Meter.Points);
                    }
                while (b.NextActor() is Fighter actor)
                {
                    if (actor.Team == BattleTeam.Enemy) b.PlayEnemy();
                    else if (b.Provoker != null) b.Use(actor.Definition.Basic, b.Provoker);
                    else if (actor.Definition.Role == ChampionRole.Attack && actor.Ready(actor.Definition.Active1))
                        b.Use(actor.Definition.Active1);
                    else b.Use(actor.Definition.Basic, b.Candidates(TargetRule.SingleEnemy)[0]);
                    Assert.Less(b.Turns, 500);
                }
                if (run.Outcome != BattleOutcome.InProgress) break;
                hp = party.Select(f => f.HP).ToArray();
                defense = party.Select(f => f.Effects.BonusDefense).ToArray();
                cooldowns = party.Select(f => f.Skills.Select(f.Cooldown).ToArray()).ToArray();
                run.Advance();
            }
            Assert.AreEqual(4, visited);
        }

        [Test]
        public void BossAlternatesAndTollNeverCrits()
        {
            var boss = stage.Waves.Last().Enemies.Single();
            var settings = UnityEngine.Object.Instantiate(stage.Settings);
            var forcedCrit = UnityEngine.Object.Instantiate(boss);
            try
            {
                forcedCrit.BaseOverrides = new[] { new StatBonus { Stat = Stat.CriticalRate, Amount = 100 } };
                var b = new Battle(settings, 25, stage.Party.Select(p => p.Champion).ToArray(), new[] { forcedCrit });
                int count = 0;
                while (b.NextActor() is Fighter f && count < 4)
                {
                    if (f.Team == BattleTeam.Player)
                    {
                        b.Use(f.Definition.Basic, b.Fighters.Last());
                        continue;
                    }
                    var start = b.History.Count;
                    b.PlayEnemy();
                    var events = b.History.Skip(start).ToArray();
                    var rotation = new[] {boss.Basic,boss.Active1,boss.Active2,boss.Toll};
                    Assert.AreEqual(rotation[count].DisplayName, events.Single(e => e.Kind == BattleEventKind.SkillUsed).Detail);
                    if (++count == 3)
                    {
                        Assert.IsTrue(f.Charging);
                        Assert.AreEqual(f.ThresholdReached ? 8500 : 6500, f.Effects.Shield);
                    }
                    if (count == 4)
                    {
                        Assert.IsFalse(f.Charging);
                        Assert.AreEqual(0, f.Effects.Shield);
                        Assert.True(events.Any(e => e.Kind == BattleEventKind.TollResolved));
                        Assert.False(events.Any(e => e.Detail == "Critical"));
                    }
                }
                Assert.AreEqual(4, count);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(settings);
                UnityEngine.Object.DestroyImmediate(forcedCrit);
            }
        }

        [Test]
        public void SixPoliciesCompleteAcrossOneHundredSeeds()
        {
            var report = EnduraSimulation.Report(stage, 100);
            TestContext.Out.WriteLine(report);
            Assert.AreEqual(6, report.Split(" wins,").Length - 1);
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
