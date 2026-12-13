using System;
using System.Linq;
using Oath.Data;

namespace Oath.Combat
{
    // One random stream spans the entire run. A new Battle resets meters and temporary effects.
    public sealed class DungeonRun
    {
        private readonly StageDefinition stage;
        private readonly Random stream;
        private readonly bool equipped;
        private readonly ChampionDefinition[] party;
        public int WaveIndex { get; private set; }
        public Battle Battle { get; private set; }
        public string WaveName => stage.Waves[WaveIndex].Name;
        public BattleOutcome Outcome => Battle.Outcome == BattleOutcome.Victory && WaveIndex + 1 < stage.Waves.Length
            ? BattleOutcome.InProgress : Battle.Outcome;

        public DungeonRun(StageDefinition stage, int seed, bool equipped = true)
        {
            if (stage == null || stage.Waves.Length == 0 || stage.Party.Length == 0)
                throw new ArgumentException("A dungeon needs a party and at least one wave.");
            this.stage = stage;
            this.equipped = equipped;
            stream = new Random(seed);
            party = stage.Party.Select(x => x.Champion).ToArray();
            Battle = Enter(null);
        }

        private Battle Enter(Battle previous) => new Battle(stage.Settings, stream, party,
            stage.Waves[WaveIndex].Enemies, stage, previous, equipped);

        public void Advance()
        {
            if (Battle.Outcome != BattleOutcome.Victory || WaveIndex + 1 >= stage.Waves.Length)
                throw new InvalidOperationException("No cleared wave to advance from.");
            WaveIndex++;
            Battle = Enter(Battle);
        }
    }
}
