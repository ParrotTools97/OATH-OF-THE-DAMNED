using System;
using System.Collections.Generic;
using Oath.Data;
using Oath.Roster;

namespace Oath.Combat
{
    public enum BattleTeam { Player, Enemy }

    /// <summary>One fighter's runtime meter. Decimal points preserve exact ties over many ticks.</summary>
    public sealed class TurnMeter
    {
        public const decimal ReadyAt = 100m;
        public BattleTeam Team { get; }
        public int Slot { get; }
        public decimal Speed { get; private set; }
        public decimal Points { get; private set; }
        public bool IsReady => Points >= ReadyAt;

        internal TurnMeter(BattleTeam team, int slot, decimal speed)
        {
            Team = team;
            Slot = slot;
            SetEffectiveSpeed(speed);
        }

        // Gear and speed effects are resolved upstream. A speed change never rescales stored points.
        public void SetEffectiveSpeed(decimal speed)
        {
            if (speed <= 0) throw new ArgumentOutOfRangeException(nameof(speed));
            Speed = speed;
        }

        internal void Change(decimal points) => Points = Math.Max(0m, Points + points);

        internal bool Precedes(TurnMeter other)
        {
            if (Points != other.Points) return Points > other.Points;
            if (Speed != other.Speed) return Speed > other.Speed;
            if (Team != other.Team) return Team == BattleTeam.Player;
            return Slot < other.Slot;
        }
    }

    /// <summary>One battle clock. Only living participants belong to the ready queue.</summary>
    public sealed class TurnOrder
    {
        private readonly List<TurnMeter> participants = new List<TurnMeter>();
        private readonly decimal gainPerSpeed;
        public long Ticks { get; private set; }
        public TurnMeter Current { get; private set; }

        public TurnOrder(BalanceSettings settings)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            gainPerSpeed = (decimal)settings.MeterPerSpeedPerTick;
            if (gainPerSpeed <= 0) throw new ArgumentException("Meter gain must be positive.", nameof(settings));
        }

        public TurnMeter Add(BattleTeam team, int slot, CalculatedStats stats)
        {
            if (stats == null) throw new ArgumentNullException(nameof(stats));
            return Add(team, slot, (decimal)stats[Stat.Speed]);
        }

        public TurnMeter Add(BattleTeam team, int slot, decimal speed)
        {
            if (team != BattleTeam.Player && team != BattleTeam.Enemy)
                throw new ArgumentOutOfRangeException(nameof(team));
            if (slot < 1 || slot > 4) throw new ArgumentOutOfRangeException(nameof(slot));
            foreach (var member in participants)
                if (member.Team == team && member.Slot == slot)
                    throw new ArgumentException("Occupied team slot.", nameof(slot));

            var meter = new TurnMeter(team, slot, speed);
            participants.Add(meter);
            return meter;
        }

        // A defeated actor may still need its end-of-turn cleanup before time can advance.
        public bool Remove(TurnMeter meter) => participants.Remove(meter);

        // Call after effect resolution. Step 6 checks resistance before applying negative points.
        public void ApplyMeterChange(TurnMeter meter, decimal points)
        {
            if (!participants.Contains(meter))
                throw new ArgumentException("Target is not in this battle.", nameof(meter));
            meter.Change(points);
        }

        private TurnMeter FirstReady()
        {
            TurnMeter best = null;
            foreach (var member in participants)
                if (member.IsReady && (best == null || member.Precedes(best)))
                    best = member;
            return best;
        }

        public bool TryAdvanceTick()
        {
            if (Current != null || participants.Count == 0 || FirstReady() != null) return false;
            foreach (var member in participants)
                member.Change(member.Speed * gainPerSpeed);
            Ticks++;
            return true;
        }

        public bool TryBeginTurn(out TurnMeter actor)
        {
            actor = null;
            if (Current != null) return false;
            // Re-evaluate the live meters after every action, including boosts and reductions.
            actor = FirstReady();
            Current = actor;
            return actor != null;
        }

        // Also called for a lost turn (for example, Stun).
        public void EndTurn()
        {
            if (Current == null) throw new InvalidOperationException("No turn is active.");
            Current.Change(-TurnMeter.ReadyAt);
            Current = null;
        }
    }
}
