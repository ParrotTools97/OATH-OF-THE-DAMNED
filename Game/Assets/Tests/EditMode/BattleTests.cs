using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Oath.Combat;
using Oath.Data;
using Oath.Tools;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Oath.Tests
{
    public class BattleTests
    {
        private const string Data = "Assets/_Game/Data/";
        private readonly List<ScriptableObject> objects = new List<ScriptableObject>();
        private BalanceSettings settings;
        private ChampionDefinition player, enemy;
        private SkillDefinition basic;

        private T Create<T>() where T : ScriptableObject
        {
            var obj = ScriptableObject.CreateInstance<T>();
            objects.Add(obj);
            return obj;
        }

        [SetUp]
        public void SetUp()
        {
            settings = Object.Instantiate(AssetDatabase.LoadAssetAtPath<BalanceSettings>(Data + "Settings/BalanceSettings.asset"));
            objects.Add(settings);
            settings.CriticalRatePercent = 0;
            settings.MinimumRoll = settings.MaximumRoll = 1;
            basic = Skill(TargetRule.SingleEnemy, Hit(1));
            basic.Kind = SkillKind.Basic;
            player = Unit("Player");
            enemy = Unit("Enemy");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var obj in objects) Object.DestroyImmediate(obj);
            objects.Clear();
        }

        private ChampionDefinition Unit(string name)
        {
            var c = Create<ChampionDefinition>();
            c.DisplayName = name;
            c.Level60HP = 1000;
            c.Level60Attack = 100;
            c.Speed = 100;
            c.Basic = basic;
            return c;
        }

        private SkillDefinition Skill(TargetRule rule, params SkillStep[] steps)
        {
            var s = Create<SkillDefinition>();
            s.Kind = SkillKind.Active;
            s.Target = rule;
            s.Steps = steps;
            return s;
        }

        private static SkillStep Hit(float multiplier, int hits = 1) =>
            new SkillStep { Kind = StepKind.DealDamage, Multiplier = multiplier, Hits = hits };

        private static SkillStep Effect(string name) => new SkillStep
        {
            Kind = StepKind.ApplyEffect, DurationTurns = 1, PlacementPercent = 100, SkipResistance = true,
            Effect = AssetDatabase.LoadAssetAtPath<EffectDefinition>(Data + "Effects/EFF_" + name + ".asset")
        };

        private Battle Duel() => new Battle(settings, 42, new[] { player }, new[] { enemy });

        [Test]
        public void SelfBuffSkipsCastingTurnAndShieldAbsorbsBeforeHP()
        {
            var step = Effect("IncreaseAttack_50");
            step.Effect = Create<EffectDefinition>();
            step.Effect.Type = EffectType.Shield;
            step.Effect.StrengthPercent = 15;
            player.Active1 = Skill(TargetRule.Self, step);
            var b = Duel();
            var p = b.NextActor();
            b.Use(player.Active1);
            Assert.AreEqual(150, p.Effects.Shield);
            b.NextActor();
            b.Use(basic, p);
            Assert.AreEqual(50, p.Effects.Shield);
            Assert.AreEqual(1000, p.HP);
            b.NextActor();
            b.Use(basic, b.Fighters[1]);
            Assert.AreEqual(0, p.Effects.Shield);
        }

        [Test]
        public void StrengthenRoundsBeforeTransferAndEachShieldAbsorbsOnce()
        {
            var ally = Unit("Ally");
            player.Speed = 120;
            enemy.Speed = 110;
            SkillStep Buff(EffectType type, float percent)
            {
                var step = Effect("IncreaseAttack_50");
                step.Effect = Create<EffectDefinition>();
                step.Effect.Type = type;
                step.Effect.StrengthPercent = percent;
                return step;
            }
            player.Active1 = Skill(TargetRule.AllAllies, Buff(EffectType.Strengthen,25),
                Buff(EffectType.Shield,1), Buff(EffectType.AllyProtection,25));
            enemy.Level60Attack = 114;
            var b = new Battle(settings, 77, new[] {player, ally}, new[] {enemy});
            var protector = b.NextActor();
            b.Use(player.Active1);
            b.NextActor();
            b.Use(basic, b.Fighters[1]);
            // 114 -> 85.5 rounds to 86. Redirect 21.5 -> 22. Each shield absorbs 10.
            Assert.AreEqual(988, protector.HP);
            Assert.AreEqual(946, b.Fighters[1].HP);
        }

        [Test]
        public void DemoReplaysAndLeavesSavedSkillsIntact()
        {
            var saved = AssetDatabase.LoadAssetAtPath<ChampionDefinition>(Data + "Champions/CHAMP_TestAttacker.asset");
            var original = saved.Basic;
            var text = TextBattle.Simulate(125);
            Assert.That(text, Is.EqualTo(TextBattle.Simulate(125)));
            Assert.That(text, Does.Contain("Victory after"));
            Assert.That(text, Does.Contain("uses Rally"));
            Assert.That(saved.Basic, Is.SameAs(original));
            Assert.That(saved.Basic.Steps, Is.Empty);
        }

        [TestCase(true, BattleOutcome.Victory, BattleEventKind.Won)]
        [TestCase(false, BattleOutcome.Defeat, BattleEventKind.Lost)]
        public void LethalHitStopsRemainingHitsAndEndsBattle(bool win, BattleOutcome outcome, BattleEventKind last)
        {
            var lethal = Skill(TargetRule.SingleEnemy, Hit(10, 3), Effect("Poison_5"));
            (win ? player : enemy).Active1 = lethal;
            if (!win) enemy.Speed = 200;
            var b = Duel();
            b.NextActor();
            b.Use(lethal, b.Candidates(TargetRule.SingleEnemy).Single());
            Assert.That(b.Outcome, Is.EqualTo(outcome));
            Assert.That(b.NextActor(), Is.Null);
            Assert.That(b.History.Last().Kind, Is.EqualTo(last));
            Assert.That(b.History.Count(e => e.Kind == BattleEventKind.DamageDealt), Is.EqualTo(1));
            Assert.That(b.History.Any(e => e.Kind == BattleEventKind.EffectResolved), Is.False);
            Assert.Throws<InvalidOperationException>(() => b.Use(basic));
        }

        [Test]
        public void InvalidCommandsLeaveTheSameTurnOpen()
        {
            var b = Duel();
            var actor = b.NextActor();
            var count = b.History.Count;
            Assert.Throws<ArgumentException>(() => b.Use(basic, actor));
            Assert.Throws<InvalidOperationException>(() => b.Use(Skill(TargetRule.Self, Hit(1))));
            Assert.That(b.NextActor(), Is.SameAs(actor));
            Assert.That(b.History.Count, Is.EqualTo(count));
            Assert.That(b.Turns, Is.EqualTo(1));
        }

        [Test]
        public void CooldownCountsOnlyThreeSubsequentOwnTurns()
        {
            var special = player.Active1 = Skill(TargetRule.SingleEnemy, Hit(1));
            special.CooldownTurns = 3;
            var b = Duel();
            var hero = b.NextActor();
            var foe = b.Fighters[1];
            b.Use(special, foe);
            for (int n = 3; n > 0; n--)
            {
                Assert.That(b.NextActor(), Is.SameAs(foe));
                Assert.That(hero.Cooldown(special), Is.EqualTo(n));
                b.Use(basic, hero);
                Assert.That(b.NextActor(), Is.SameAs(hero));
                Assert.That(hero.Cooldown(special), Is.EqualTo(n - 1));
                if (n > 1)
                {
                    Assert.Throws<InvalidOperationException>(() => b.Use(special, foe));
                    b.Use(basic, foe);
                }
            }
            b.Use(special, foe);
            Assert.That(hero.Cooldown(special), Is.EqualTo(3));
        }

        [Test]
        public void StunSkipsChoiceAndPausesCooldownButExpires()
        {
            player.Active1 = Skill(TargetRule.SingleEnemy, Hit(1));
            player.Active1.CooldownTurns = 3;
            enemy.Active1 = Skill(TargetRule.SingleEnemy, Effect("Stun"));
            var b = Duel();
            var hero = b.NextActor();
            b.Use(player.Active1, b.Fighters[1]);
            var foe = b.NextActor();
            b.Use(enemy.Active1, hero);
            Assert.That(b.NextActor(), Is.SameAs(foe));
            Assert.That(hero.Cooldown(player.Active1), Is.EqualTo(3));
            Assert.That(hero.Effects.Stunned, Is.False);
            Assert.That(b.History.Count(e => e.Kind == BattleEventKind.Skipped), Is.EqualTo(1));
        }

        [Test]
        public void PoisonCanEndBattleBeforeTargetActs()
        {
            player.Active1 = Skill(TargetRule.SingleEnemy, Hit(9.75f), Effect("Poison_5"));
            var b = Duel();
            b.NextActor();
            b.Use(player.Active1, b.Fighters[1]);
            Assert.That(b.NextActor(), Is.Null);
            Assert.That(b.Outcome, Is.EqualTo(BattleOutcome.Victory));
            Assert.That(b.History.Count(e => e.Kind == BattleEventKind.SkillUsed), Is.EqualTo(1));
            Assert.That(b.History.Any(e => e.Detail == "Poison"), Is.True);
        }

        [Test]
        public void DeadTargetsAreExcludedAndAreaDamageHitsEachSurvivor()
        {
            var extra = Unit("Extra");
            enemy.Level60HP = 100;
            player.Active1 = Skill(TargetRule.AllEnemies, Hit(1, 2));
            var b = new Battle(settings, 1, new[] { player }, new[] { enemy, extra });
            var hero = b.NextActor();
            b.Use(player.Active1);
            Assert.That(b.Fighters[2].HP, Is.EqualTo(800));
            Assert.That(b.NextActor(), Is.SameAs(b.Fighters[2]));
            b.Use(basic, hero);
            b.NextActor();
            Assert.Throws<ArgumentException>(() => b.Use(basic, b.Fighters[1]));
            Assert.That(b.Candidates(TargetRule.SingleEnemy), Has.Length.EqualTo(1));
        }

        [TestCase(TargetRule.SingleAlly)]
        [TestCase(TargetRule.AllAllies)]
        [TestCase(TargetRule.Self)]
        [TestCase(TargetRule.RandomAlly)]
        public void HealingTargetsAndCapsAtMaxHP(TargetRule rule)
        {
            enemy.Speed = 150;
            player.Active1 = Skill(rule, new SkillStep { Kind = StepKind.Heal, Scaling = ScalingStat.MaxHP, Multiplier = 0.25f });
            var b = Duel();
            b.NextActor();
            b.Use(basic, b.Fighters[0]);
            var hero = b.NextActor();
            Assert.That(hero.HP, Is.EqualTo(900));
            b.Use(player.Active1, rule == TargetRule.SingleAlly ? hero : null);
            Assert.That(hero.HP, Is.EqualTo(1000));
            Assert.That(b.History.Last(e => e.Kind == BattleEventKind.Healed).Amount, Is.EqualTo(100));
        }

        [Test]
        public void RandomEnemyMeterReductionChangesTheNextActor()
        {
            player.Active1 = Skill(TargetRule.RandomEnemy, new SkillStep
            {
                Kind = StepKind.ChangeTurnMeter, TurnMeterPoints = -100, PlacementPercent = 100, SkipResistance = true
            });
            var b = new Battle(settings, 42, new[] { player }, new[] { enemy, Unit("Other") });
            b.NextActor();
            b.Use(player.Active1);
            var reduced = b.History.Single(e => e.Kind == BattleEventKind.MeterChanged);
            Assert.That(reduced.Amount, Is.EqualTo(-100));
            Assert.That(b.NextActor().Name, Is.Not.EqualTo(reduced.Name));
        }
    }
}
