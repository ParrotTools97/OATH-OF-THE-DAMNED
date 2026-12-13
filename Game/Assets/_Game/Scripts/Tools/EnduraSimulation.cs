using System;
using System.Linq;
using System.Text;
using Oath.Combat;
using Oath.Data;
using UnityEditor;
using UnityEngine;

namespace Oath.Tools
{
    // Test policies only. The battle engine never chooses the player's skill.
    public enum Strategy { Burst, Guard, Basic }

    public static class EnduraSimulation
    {
        public const string StagePath = "Assets/_Game/Data/Stages/STAGE_Endura.asset";
        public static StageDefinition Stage => AssetDatabase.LoadAssetAtPath<StageDefinition>(StagePath);

        [MenuItem("Oath/Endura/Run dungeon")]
        public static void Demo()
        {
            Run(Stage, 125, true, Strategy.Burst, b =>
            {
                var log = new StringBuilder();
                foreach (var e in b.History)
                    log.AppendLine($"{e.Turn} {e.Name} {e.Kind} {e.Detail} {e.Amount:0.##} (HP {e.HP:0.##})");
                Debug.Log(log.ToString());
            });
        }

        [MenuItem("Oath/Endura/Compare 100 seeds")]
        public static void Compare() => Debug.Log(Report(Stage, 100));

        public static string Report(StageDefinition stage, int count)
        {
            var log = new StringBuilder($"Endura • seeds 1–{count} • means include defeats\n");
            foreach (bool gear in new[] {false,true})
            foreach (Strategy policy in Enum.GetValues(typeof(Strategy)))
            {
                int wins = 0, broken = 0, full = 0, survivors = 0;
                var turns = new int[stage.Waves.Length];
                var entered = new int[turns.Length];
                for (int seed = 1; seed <= count; seed++)
                {
                    int wave = 0;
                    var run = Run(stage, seed, gear, policy, battle =>
                    {
                        turns[wave] += battle.Turns;
                        entered[wave++]++;
                        foreach (var e in battle.History.Where(e => e.Kind == BattleEventKind.TollResolved))
                            if (e.Detail == "Broken") broken++; else full++;
                    });
                    if (run.Outcome == BattleOutcome.Victory) wins++;
                    survivors += run.Battle.Fighters.Count(x => x.Team == BattleTeam.Player && x.Alive);
                }
                string waves = string.Join("/", turns.Select((n,i) => entered[i] == 0 ? "-" : ((double)n/entered[i]).ToString("F1")));
                log.AppendLine($"Gear {gear} {policy}: {wins}/{count} wins, {(double)survivors/count:F2} survivors, "+
                    $"{(double)turns.Sum()/count:F1} turns, per entered wave {waves}, Toll broken/full {broken}/{full}");
            }
            return log.ToString();
        }

        public static DungeonRun Run(StageDefinition stage, int seed, bool gear, Strategy policy, Action<Battle> onWave)
        {
            var run = new DungeonRun(stage, seed, gear);
            while (true)
            {
                var b = run.Battle;
                while (b.NextActor() is Fighter actor)
                {
                    if (b.Turns > 500) throw new InvalidOperationException($"Seed {seed}, wave {run.WaveName}: turn guard.");
                    if (actor.Team == BattleTeam.Enemy) b.PlayEnemy();
                    else Play(b, actor, policy);
                }
                onWave?.Invoke(b);
                if (run.Outcome != BattleOutcome.InProgress) return run;
                run.Advance();
            }
        }

        private static void Play(Battle b, Fighter actor, Strategy policy)
        {
            var d = actor.Definition;
            if (b.Provoker is Fighter forced) { b.Use(d.Basic, forced); return; }
            var foes = b.Candidates(TargetRule.AllEnemies);
            var target = foes.OrderBy(x => x.Definition.Role switch
            {
                ChampionRole.Support => 0, ChampionRole.Attack => 1, _ => x.Effects.Enemy.Elite ? 3 : 2
            }).First();
            bool boss = target.Effects.Enemy.IsBoss;
            bool guard = policy == Strategy.Guard;
            var weak = b.Candidates(TargetRule.AllAllies).OrderBy(x => x.Fraction).First();
            bool a2 = actor.Ready(d.Active1), a3 = actor.Ready(d.Active2);
            if (policy != Strategy.Basic)
            {
                switch (d.Role)
                {
                    case ChampionRole.Attack:
                        if (a2 && foes.Length > 1) { b.Use(d.Active1); return; }
                        if (a3 && (!boss || guard || target.Charging)) { b.Use(d.Active2, target); return; }
                        break;
                    case ChampionRole.Defense:
                        if (a2 && (!boss || guard && target.Charging)) { b.Use(d.Active1); return; }
                        if (a3 && !boss) { b.Use(d.Active2); return; }
                        break;
                    case ChampionRole.HP:
                        if (a2 && weak.Fraction < .55) { b.Use(d.Active1, weak); return; }
                        if (a3 && weak.Fraction < .8) { b.Use(d.Active2); return; }
                        break;
                    case ChampionRole.Support:
                        if (a2) { b.Use(d.Active1); return; }
                        if (a3) { b.Use(d.Active2); return; }
                        break;
                }
            }
            b.Use(d.Basic, target);
        }
    }
}
