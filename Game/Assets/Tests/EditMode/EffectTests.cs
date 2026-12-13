using System.Collections.Generic;
using NUnit.Framework;
using Oath.Combat;
using Oath.Data;
using Oath.Roster;
using UnityEditor;
using UnityEngine;
using static Oath.Combat.EffectResult;
using Random = System.Random;

namespace Oath.Tests
{
    public class EffectTests
    {
        private const string Data = "Assets/_Game/Data/";
        private BalanceSettings settings;
        private TurnOrder order;
        private EffectState source, target;
        private EffectResolver resolver;

        private sealed class Rolls : Random
        {
            private readonly Queue<double> values;
            public Rolls(params double[] values) : base(0) => this.values = new Queue<double>(values);
            public override double NextDouble() => values.Dequeue();
        }

        private EffectState Fighter(BattleTeam team, int slot, params ItemDefinition[] items)
        {
            var c = AssetDatabase.LoadAssetAtPath<ChampionDefinition>(Data + "Champions/CHAMP_TestAttacker.asset");
            var stats = StatCalculator.Calculate(c, 60, settings, items);
            return new EffectState(stats, order.Add(team, slot, stats));
        }

        [SetUp]
        public void SetUp()
        {
            settings = Object.Instantiate(AssetDatabase.LoadAssetAtPath<BalanceSettings>(Data + "Settings/BalanceSettings.asset"));
            order = new TurnOrder(settings);
            source = Fighter(BattleTeam.Player, 1);
            target = Fighter(BattleTeam.Enemy, 1);
            resolver = new EffectResolver(settings, order, new Rolls());
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(settings);

        private static SkillStep Timed(string name, int turns = 1, bool guaranteed = true)
        {
            var asset = AssetDatabase.LoadAssetAtPath<EffectDefinition>(Data + "Effects/EFF_" + name + ".asset");
            Assert.That(asset != null, Is.True, name);
            return new SkillStep { Kind = StepKind.ApplyEffect, Effect = asset, DurationTurns = turns,
                PlacementPercent = 100, SkipResistance = guaranteed };
        }

        [TestCase("IncreaseAttack_25", Stat.Attack, 1625)]
        [TestCase("IncreaseAttack_50", Stat.Attack, 1950)]
        [TestCase("IncreaseDefense_30", Stat.Defense, 1170)]
        [TestCase("IncreaseDefense_60", Stat.Defense, 1440)]
        [TestCase("DecreaseDefense_30", Stat.Defense, 630)]
        [TestCase("DecreaseDefense_60", Stat.Defense, 360)]
        [TestCase("IncreaseSpeed_30", Stat.Speed, 130)]
        [TestCase("DecreaseSpeed_30", Stat.Speed, 70)]
        public void EffectsExpireOnlyOnHolderTurn(string name, Stat stat, int expected)
        {
            int expired = 0;
            target.Expired += _ => expired++;
            Assert.That(resolver.Apply(source, target, Timed(name, 2)), Is.EqualTo(Applied));
            source.EndTurn();
            target.EndTurn();
            Assert.That(target.Active[0].Source, Is.SameAs(source));
            Assert.That(target.Active[0].TurnsLeft, Is.EqualTo(1));
            Assert.That(target.Effective(stat), Is.EqualTo(expected));
            target.EndTurn();
            Assert.That(expired, Is.EqualTo(1));
            Assert.That(target.Effective(stat), Is.EqualTo(target.Stats[stat]));
        }

        [Test]
        public void SpeedAffectsFutureTicksAndOppositesCancel()
        {
            resolver.Apply(source, target, Timed("IncreaseSpeed_15", 2));
            order.TryAdvanceTick();
            Assert.That(target.Meter.Points, Is.EqualTo(8.05m));
            resolver.Apply(source, target, Timed("DecreaseSpeed_15"));
            Assert.That(target.Meter.Speed, Is.EqualTo(100));
            target.EndTurn();
            Assert.That(target.Meter.Speed, Is.EqualTo(115));
            target.EndTurn();
            Assert.That(target.Meter.Speed, Is.EqualTo(100));
        }

        [Test]
        public void RefreshKeepsLongestDurationAtCapacity()
        {
            settings.MaxBuffs = 1;
            var step = Timed("IncreaseAttack_25", 2);
            resolver.Apply(source, target, step);
            Assert.That(resolver.Apply(source, target, Timed("IncreaseAttack_25", 1)), Is.EqualTo(Refreshed));
            Assert.That(target.Active[0].TurnsLeft, Is.EqualTo(2));
            resolver.Apply(source, target, Timed("IncreaseAttack_25", 3));
            Assert.That(target.Active[0].TurnsLeft, Is.EqualTo(3));
            Assert.That(resolver.Apply(source, target, Timed("IncreaseSpeed_15")), Is.EqualTo(Full));
            Assert.That(resolver.Apply(source, target, Timed("Stun")), Is.EqualTo(Applied));
        }

        [TestCase(30, 0, 0.299, Resisted)]
        [TestCase(30, 0, 0.30, Applied)]
        [TestCase(30, 50, 0, Applied)]
        [TestCase(150, 0, 0.849, Resisted)]
        [TestCase(150, 0, 0.85, Applied)]
        public void ResistanceThresholds(int resistance, int accuracy, double roll, EffectResult expected)
        {
            settings.Resistance = resistance;
            settings.Accuracy = accuracy;
            var caster = Fighter(BattleTeam.Player, 2);
            var holder = Fighter(BattleTeam.Enemy, 2);
            var r = new EffectResolver(settings, order, new Rolls(roll));
            Assert.That(r.Apply(caster, holder, Timed("Stun", 1, false)), Is.EqualTo(expected));
            Assert.That(holder.Stunned, Is.EqualTo(expected == Applied));
        }

        [Test]
        public void WeakHitPlacementBlockAndResistanceUseApprovedOrder()
        {
            settings.AffinitiesEnabled = true;
            var weak = new DamageCalculator(settings, new Rolls(0.9, 0, 0.5))
                .CalculateHit(source, target, new SkillStep { Multiplier = 1 }, matchup: Matchup.Disadvantage);
            var step = Timed("Stun");
            step.PlacementPercent = 75;
            Assert.That(resolver.Apply(source, target, step, weak), Is.EqualTo(WeakHit));
            var r = new EffectResolver(settings, order, new Rolls(0.75, 0.2, 0.2, 0.2, 0.1));
            Assert.That(r.Apply(source, target, step, blocked: true), Is.EqualTo(Missed));
            Assert.That(r.Apply(source, target, step, blocked: true), Is.EqualTo(Blocked));
            Assert.That(r.Apply(source, target, step), Is.EqualTo(Applied));
            step.SkipResistance = false;
            Assert.That(r.Apply(source, target, step), Is.EqualTo(Resisted));
        }

        [Test]
        public void InstantMeterChangesAreNotTimedEffects()
        {
            var r = new EffectResolver(settings, order, new Rolls(0.1, 0.9));
            var step = new SkillStep { Kind = StepKind.ChangeTurnMeter, PlacementPercent = 100, TurnMeterPoints = 15 };
            r.Apply(source, target, step);
            step.TurnMeterPoints = -20;
            Assert.That(r.Apply(source, target, step), Is.EqualTo(Resisted));
            Assert.That(target.Meter.Points, Is.EqualTo(15));
            Assert.That(r.Apply(source, target, step), Is.EqualTo(Applied));
            Assert.That(target.Meter.Points, Is.Zero);
            Assert.That(target.Active, Is.Empty);
        }

        [TestCase("HealReduction_50", 525)]
        [TestCase("HealReduction_100", 0)]
        public void ReductionAppliesToContinuousAndDirectHealing(string name, int expected)
        {
            resolver.Apply(source, target, Timed("ContinuousHeal_7p5"));
            resolver.Apply(source, target, Timed(name));
            Assert.That(target.HealingReceived(1050), Is.EqualTo(expected));
            Assert.That(target.StartTurn(5000).Healed, Is.EqualTo(expected));
        }

        [Test]
        public void HealingCapsBeforeIndependentPoisonTicks()
        {
            resolver.Apply(source, target, Timed("ContinuousHeal_15"));
            resolver.Apply(source, target, Timed("Poison_2p5", 2));
            resolver.Apply(source, target, Timed("Poison_5"));
            var turn = target.StartTurn(13900);
            Assert.That(turn.Healed, Is.EqualTo(100));
            Assert.That(turn.PoisonDamage, Is.EqualTo(1050));
            Assert.That(turn.RemainingHP, Is.EqualTo(12950));
            target.EndTurn();
            Assert.That(target.StartTurn(1000).RemainingHP, Is.EqualTo(650));
            Assert.That(target.StartTurn(200).CanAct, Is.False);
        }

        [Test]
        public void StunCostsATurnAndDurationsStillExpire()
        {
            resolver.Apply(source, target, Timed("Stun"));
            resolver.Apply(source, target, Timed("Poison_5"));
            order.ApplyMeterChange(target.Meter, 112);
            Assert.That(order.TryBeginTurn(out var actor), Is.True);
            Assert.That(actor, Is.SameAs(target.Meter));
            var result = target.StartTurn(1000);
            Assert.That(result.CanAct, Is.False);
            Assert.That(result.RemainingHP, Is.EqualTo(300));
            target.EndTurn();
            order.EndTurn();
            Assert.That(target.Meter.Points, Is.EqualTo(12));
            Assert.That(target.Active, Is.Empty);
        }

        [Test]
        public void DamageUsesModifiedStatsWithoutMultiplyingGear()
        {
            var sword = ScriptableObject.CreateInstance<ItemDefinition>();
            try
            {
                sword.Bonuses = new[] { new StatBonus { Stat = Stat.Attack, Amount = 250 } };
                var attacker = Fighter(BattleTeam.Player, 2, sword);
                resolver.Apply(source, attacker, Timed("IncreaseAttack_25"));
                resolver.Apply(source, target, Timed("DecreaseDefense_60"));
                resolver.Apply(source, target, Timed("IncreaseDefense_30"));
                var calc = new DamageCalculator(settings, new Rolls(0.9, 0.5));
                var hit = calc.CalculateHit(attacker, target, new SkillStep { Multiplier = 1 });
                Assert.That(hit.EffectiveDefense, Is.EqualTo(630));
                Assert.That(hit.Damage, Is.EqualTo(System.Math.Round(1875 * calc.DamageFraction(630))));
            }
            finally { Object.DestroyImmediate(sword); }
        }

        [Test]
        public void PoisonStopsAtConfiguredLimit()
        {
            var step = Timed("Poison_5");
            for (int i = 0; i < 10; i++)
                Assert.That(resolver.Apply(source, target, step), Is.EqualTo(Applied));
            Assert.That(resolver.Apply(source, target, step), Is.EqualTo(Full));
            Assert.That(target.StartTurn(14000).RemainingHP, Is.EqualTo(7000));
        }

        [Test]
        public void DebuffCapacityDoesNotBlockBuffs()
        {
            settings.MaxDebuffs = 1;
            resolver.Apply(source, target, Timed("Stun"));
            Assert.That(resolver.Apply(source, target, Timed("DecreaseDefense_30")), Is.EqualTo(Full));
            Assert.That(resolver.Apply(source, target, Timed("IncreaseAttack_50")), Is.EqualTo(Applied));
        }

        [Test]
        public void WeakerBuffCannotExtendOrReplaceStrongerBuff()
        {
            var other = Fighter(BattleTeam.Player, 2);
            resolver.Apply(source, target, Timed("IncreaseAttack_50"));
            Assert.That(resolver.Apply(other, target, Timed("IncreaseAttack_25", 3)), Is.EqualTo(WeakerRejected));
            Assert.That(target.Active.Count, Is.EqualTo(1));
            Assert.That(target.Active[0].Source, Is.SameAs(source));
            Assert.That(target.Active[0].TurnsLeft, Is.EqualTo(1));
            Assert.That(target.Effective(Stat.Attack), Is.EqualTo(1950));
            target.EndTurn();
            Assert.That(target.Active, Is.Empty);
        }

        [Test]
        public void StrongerDebuffReplacesInPlaceAndUsesItsOwnDuration()
        {
            settings.MaxDebuffs = 1;
            var other = Fighter(BattleTeam.Player, 2);
            resolver.Apply(source, target, Timed("DecreaseSpeed_15", 3));
            Assert.That(resolver.Apply(other, target, Timed("DecreaseSpeed_30")), Is.EqualTo(Replaced));
            Assert.That(target.Active.Count, Is.EqualTo(1));
            Assert.That(target.Active[0].Source, Is.SameAs(other));
            Assert.That(target.Meter.Speed, Is.EqualTo(70));
            Assert.That(resolver.Apply(source, target, Timed("DecreaseSpeed_15", 3)), Is.EqualTo(WeakerRejected));
            target.EndTurn();
            Assert.That(target.Meter.Speed, Is.EqualTo(100));
        }

        [Test]
        public void SevenPoisonsAndThreeOtherDebuffsFillTenSlotsUntilOneExpires()
        {
            for (int i = 0; i < 7; i++)
                Assert.That(resolver.Apply(source, target, Timed("Poison_5", i == 0 ? 1 : 2)), Is.EqualTo(Applied));
            foreach (var name in new[] { "DecreaseDefense_30", "DecreaseSpeed_15", "HealReduction_50" })
                Assert.That(resolver.Apply(source, target, Timed(name, 2)), Is.EqualTo(Applied));
            Assert.That(resolver.Apply(source, target, Timed("Poison_2p5")), Is.EqualTo(Full));
            Assert.That(resolver.Apply(source, target, Timed("Stun")), Is.EqualTo(Full));
            Assert.That(resolver.Apply(source, target, Timed("DecreaseDefense_30", 3)), Is.EqualTo(Refreshed));
            Assert.That(target.Active.Count, Is.EqualTo(10));
            target.EndTurn();
            Assert.That(target.Active.Count, Is.EqualTo(9));
            Assert.That(resolver.Apply(source, target, Timed("Stun")), Is.EqualTo(Applied));
            Assert.That(target.StartTurn(14000).PoisonDamage, Is.EqualTo(4200));
        }

        [Test]
        public void PoisonCapDoesNotConsumeUnusedDebuffSlots()
        {
            settings.MaxPoisonStacks = 1;
            resolver.Apply(source, target, Timed("Poison_2p5"));
            Assert.That(resolver.Apply(source, target, Timed("Poison_5")), Is.EqualTo(Full));
            Assert.That(resolver.Apply(source, target, Timed("Stun")), Is.EqualTo(Applied));
        }

        [Test]
        public void PoisonStacksBlockOtherDebuffsAtCapacity()
        {
            settings.MaxDebuffs = 2;
            resolver.Apply(source, target, Timed("Poison_5"));
            resolver.Apply(source, target, Timed("Poison_5"));
            Assert.That(resolver.Apply(source, target, Timed("Stun")), Is.EqualTo(Full));
            Assert.That(target.Active.Count, Is.EqualTo(2));
            Assert.That(target.Stunned, Is.False);
        }

        [Test]
        public void PoisonIgnoresDefenseAndKeepsSourceUntilExpiry()
        {
            resolver.Apply(source, target, Timed("IncreaseDefense_60", 3));
            resolver.Apply(source, target, Timed("Poison_2p5", 2));
            var other = Fighter(BattleTeam.Player, 2);
            resolver.Apply(other, target, Timed("Poison_5"));
            Assert.That(target.Active[2].Source, Is.SameAs(other));
            Assert.That(target.StartTurn(5000).PoisonDamage, Is.EqualTo(1050));
            target.EndTurn();
            Assert.That(target.Active[1].Source, Is.SameAs(source));
            Assert.That(target.StartTurn(3950).PoisonDamage, Is.EqualTo(350));
        }
    }
}
