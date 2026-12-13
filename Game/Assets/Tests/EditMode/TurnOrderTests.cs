using System;
using NUnit.Framework;
using Oath.Combat;
using Oath.Data;
using Oath.Roster;
using UnityEditor;
using UnityEngine;
using static Oath.Combat.BattleTeam;

namespace Oath.Tests
{
    public class TurnOrderTests
    {
        private BalanceSettings settings;
        private TurnOrder order;

        [SetUp]
        public void SetUp()
        {
            settings = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<BalanceSettings>(
                "Assets/_Game/Data/Settings/BalanceSettings.asset"));
            order = new TurnOrder(settings);
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(settings);

        private void Act(TurnMeter expected)
        {
            Assert.That(order.TryBeginTurn(out var actor), Is.True);
            Assert.That(actor, Is.SameAs(expected));
            order.EndTurn();
        }

        [TestCase(100, 15, 105)]
        [TestCase(150, 10, 105)]
        [TestCase(200, 8, 112)]
        [TestCase(250, 6, 105)]
        [TestCase(300, 5, 105)]
        public void FirstTurnAndOverflow(int speed, int ticks, int points)
        {
            var meter = order.Add(Player, 1, speed);
            Assert.That(meter.Points, Is.Zero);
            for (int i = 0; i < ticks; i++)
            {
                Assert.That(order.TryBeginTurn(out _), Is.False);
                Assert.That(order.TryAdvanceTick(), Is.True);
            }
            Assert.That(order.Ticks, Is.EqualTo(ticks));
            Assert.That(meter.Points, Is.EqualTo(points));
            Assert.That(order.TryAdvanceTick(), Is.False);
            Act(meter);
            Assert.That(meter.Points, Is.EqualTo(points - 100));
        }

        [Test]
        public void HighestMeterBeatsSpeedAndClockStops()
        {
            var b = order.Add(Player, 1, 300);
            var c = order.Add(Player, 2, 200);
            var a = order.Add(Enemy, 1, 250);
            order.ApplyMeterChange(a, 112);
            order.ApplyMeterChange(b, 105);
            order.ApplyMeterChange(c, 100);
            Act(a);
            Assert.That(order.TryAdvanceTick(), Is.False);
            Act(b);
            Act(c);
            Assert.That(order.Ticks, Is.Zero);
            Assert.That(order.TryAdvanceTick(), Is.True);
        }

        [Test]
        public void TiesUseEffectiveSpeedThenTeamThenSlotRegardlessOfRegistrationOrder()
        {
            var enemy = order.Add(Enemy, 1, 100);
            var fourth = order.Add(Player, 4, 100);
            var first = order.Add(Player, 1, 100);
            var fast = order.Add(Enemy, 3, 100);
            foreach (var m in new[] { enemy, fourth, first, fast }) order.ApplyMeterChange(m, 100);
            fast.SetEffectiveSpeed(101);
            Act(fast);
            Act(first);
            Act(fourth);
            Act(enemy);
        }

        [Test]
        public void MeterChangesReorderWaitingFightersWithoutInterruptingActor()
        {
            var actor = order.Add(Player, 1, 100);
            var waiting = order.Add(Enemy, 1, 100);
            var boosted = order.Add(Player, 2, 100);
            order.ApplyMeterChange(actor, 110);
            order.ApplyMeterChange(waiting, 105);
            order.ApplyMeterChange(boosted, 99);
            Assert.That(order.TryBeginTurn(out var active), Is.True);
            Assert.That(active, Is.SameAs(actor));
            order.ApplyMeterChange(waiting, -15);
            order.ApplyMeterChange(boosted, 15);
            Assert.That(order.TryBeginTurn(out _), Is.False);
            Assert.That(order.Current, Is.SameAs(actor));
            order.EndTurn();
            Act(boosted);
            Assert.That(boosted.Points, Is.EqualTo(14));
            Assert.That(waiting.Points, Is.EqualTo(90));
            Assert.That(order.TryBeginTurn(out _), Is.False);
            order.ApplyMeterChange(waiting, -150);
            Assert.That(waiting.Points, Is.Zero);
        }

        [Test]
        public void ActiveTurnHoldsClockEvenWhenActorLosesMeter()
        {
            var actor = order.Add(Enemy, 1, 100);
            order.ApplyMeterChange(actor, 100);
            Assert.That(order.TryBeginTurn(out _), Is.True);
            order.ApplyMeterChange(actor, -15);
            Assert.That(order.TryAdvanceTick(), Is.False);
            order.EndTurn();
            Assert.That(actor.Points, Is.Zero);
            Assert.Throws<InvalidOperationException>(() => order.EndTurn());
        }

        [Test]
        public void DefeatedFightersLeaveTheOrder()
        {
            var a = order.Add(Player, 1, 100);
            var b = order.Add(Enemy, 1, 100);
            order.ApplyMeterChange(a, 100);
            order.ApplyMeterChange(b, 100);
            Assert.That(order.Remove(a), Is.True);
            Act(b);
            Assert.Throws<ArgumentException>(() => order.ApplyMeterChange(a, 15));
            order.Remove(b);
            Assert.That(order.TryAdvanceTick(), Is.False);
            Assert.That(order.TryBeginTurn(out _), Is.False);
        }

        [Test]
        public void EquippedSpeedUsesTuningAndChangesOnlyFutureTicks()
        {
            var attacker = AssetDatabase.LoadAssetAtPath<ChampionDefinition>(
                "Assets/_Game/Data/Champions/CHAMP_TestAttacker.asset");
            var ring = ScriptableObject.CreateInstance<ItemDefinition>();
            try
            {
                ring.Slot = EquipmentSlot.Accessory;
                ring.Bonuses = new[] { new StatBonus { Stat = Stat.Speed, Amount = 15 } };
                settings.MeterPerSpeedPerTick = 0.1;
                order = new TurnOrder(settings);
                var meter = order.Add(Player, 1, StatCalculator.Calculate(attacker, 60, settings, ring));
                order.TryAdvanceTick();
                Assert.That(meter.Points, Is.EqualTo(11.5m));
                meter.SetEffectiveSpeed(130);
                order.TryAdvanceTick();
                Assert.That(meter.Points, Is.EqualTo(24.5m));
            }
            finally { UnityEngine.Object.DestroyImmediate(ring); }
        }

        [Test]
        public void TenThousandTicksGiveExactDoubleTurnsWithoutDrift()
        {
            var slow = order.Add(Player, 1, 100);
            var fast = order.Add(Enemy, 1, 200);
            var fractional = order.Add(Player, 2, 95);
            int slowCount = 0, fastCount = 0, fractionalCount = 0;
            for (int i = 0; i < 10000; i++)
            {
                if (!order.TryAdvanceTick()) Assert.Fail("Clock stalled.");
                while (order.TryBeginTurn(out var actor))
                {
                    if (actor == fast) fastCount++;
                    else if (actor == slow) slowCount++;
                    else fractionalCount++;
                    order.EndTurn();
                }
            }
            Assert.That(order.Ticks, Is.EqualTo(10000));
            Assert.That(slowCount, Is.EqualTo(700));
            Assert.That(fastCount, Is.EqualTo(1400));
            Assert.That(fractionalCount, Is.EqualTo(665));
            Assert.That(fast.Points + slow.Points + fractional.Points, Is.Zero);
        }

        [Test]
        public void InvalidSetupCannotCreateAmbiguousTiesOrStallClock()
        {
            order.Add(Player, 1, 100);
            Assert.Throws<ArgumentException>(() => order.Add(Player, 1, 200));
            Assert.Throws<ArgumentOutOfRangeException>(() => order.Add(Enemy, 0, 100));
            Assert.Throws<ArgumentOutOfRangeException>(() => order.Add(Enemy, 1, 0));
            settings.MeterPerSpeedPerTick = 0;
            Assert.Throws<ArgumentException>(() => new TurnOrder(settings));
        }
    }
}
