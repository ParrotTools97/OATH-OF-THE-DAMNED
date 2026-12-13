using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Oath.Combat;
using Oath.Data;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Oath.Tools
{
    // Disposable test data only. No scene changes, imported assets or production AI.
    public static class TextBattle
    {
        private const string Root = "Assets/_Game/Data/";

        [MenuItem("Oath/Run Text Battle")]
        public static void Run()
        {
            string transcript = Simulate(125);
            foreach (var chunk in transcript.Split(new[] { "\n---\n" }, StringSplitOptions.RemoveEmptyEntries))
                Debug.Log(chunk);
        }

        private static T Load<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(Root + path + ".asset");
            if (asset == null) throw new InvalidOperationException("Missing demo data: " + path);
            return asset;
        }

        public static string Simulate(int seed)
        {
            var temporary = new List<ScriptableObject>();
            try
            {
                var heroes = new[] { "Attacker", "Defender", "HP", "Support" }.Select(Clone).ToArray();
                var enemies = new[] { Clone("Attacker"), Clone("Defender"), Clone("Support") };
                for (int i = 0; i < enemies.Length; i++) enemies[i].DisplayName = $"Test Enemy {i + 1}";

                foreach (var c in heroes.Concat(enemies))
                {
                    c.Basic = Skill("Strike", TargetRule.SingleEnemy, 0, Attack(2));
                    c.Active1 = null;
                    c.Active2 = null;
                }
                heroes[0].Active1 = Skill("Sweep", TargetRule.AllEnemies, 3, Attack(1.5f));
                heroes[1].Active1 = Skill("Bash", TargetRule.SingleEnemy, 3, Attack(2), Effect("Stun", 1));
                heroes[2].Active1 = Skill("Mend", TargetRule.SingleAlly, 3,
                    new SkillStep { Kind = StepKind.Heal, Scaling = ScalingStat.MaxHP, Multiplier = 0.15f });
                heroes[3].Active1 = Skill("Rally", TargetRule.AllAllies, 3, Effect("IncreaseAttack_25", 2));
                enemies[2].Active1 = Skill("Venom", TargetRule.SingleEnemy, 3, Attack(1), Effect("Poison_5", 2));

                var battle = new Battle(Load<BalanceSettings>("Settings/BalanceSettings"), seed, heroes, enemies);
                while (battle.NextActor() is Fighter actor)
                {
                    if (battle.Turns > 500) throw new InvalidOperationException("Demo exceeded its test budget.");
                    var skill = actor.Skills.FirstOrDefault(s => s.Kind == SkillKind.Active && actor.Ready(s));
                    var ally = battle.Candidates(TargetRule.SingleAlly).OrderBy(f => f.HP / f.MaxHP).First();
                    if (skill == null || (skill.Target == TargetRule.SingleAlly && ally.HP >= ally.MaxHP))
                        skill = actor.Skills.First(s => s.Kind == SkillKind.Basic);
                    Fighter target = skill.Target switch
                    {
                        TargetRule.SingleEnemy => battle.Candidates(skill.Target).OrderBy(f => f.HP).First(),
                        TargetRule.SingleAlly => ally,
                        _ => null
                    };
                    battle.Use(skill, target);
                }
                return Format(battle, seed);
            }
            finally
            {
                foreach (var obj in temporary) Object.DestroyImmediate(obj);
            }

            ChampionDefinition Clone(string role)
            {
                var c = Object.Instantiate(Load<ChampionDefinition>("Champions/CHAMP_Test" + role));
                temporary.Add(c);
                return c;
            }

            SkillDefinition Skill(string name, TargetRule rule, int cooldown, params SkillStep[] steps)
            {
                var skill = ScriptableObject.CreateInstance<SkillDefinition>();
                temporary.Add(skill);
                skill.DisplayName = name;
                skill.Kind = cooldown == 0 ? SkillKind.Basic : SkillKind.Active;
                skill.CooldownTurns = cooldown;
                skill.Target = rule;
                skill.Steps = steps;
                return skill;
            }
        }

        private static SkillStep Attack(float multiplier) =>
            new SkillStep { Kind = StepKind.DealDamage, Multiplier = multiplier, Hits = 1 };

        private static SkillStep Effect(string name, int turns) => new SkillStep
        {
            Kind = StepKind.ApplyEffect, Effect = Load<EffectDefinition>("Effects/EFF_" + name),
            DurationTurns = turns, PlacementPercent = 100
        };

        private static string Format(Battle battle, int seed)
        {
            var log = new StringBuilder($"Oath of the Damned | Test battle | Seed {seed}");
            foreach (var e in battle.History)
            {
                if (e.Kind == BattleEventKind.TurnStarted)
                {
                    if (e.Turn > 1 && (e.Turn - 1) % 8 == 0) log.Append("\n---\n");
                    log.Append($"\nTurn {e.Turn} | Tick {e.Tick} | {e.Name}");
                }
                else if (e.Kind == BattleEventKind.SkillUsed) log.Append($" uses {e.Detail}");
                else if (e.Kind == BattleEventKind.DamageDealt || e.Kind == BattleEventKind.Healed)
                    log.Append($"\n  {e.Name} {(e.Kind == BattleEventKind.Healed ? "recovers" : "loses")} {e.Amount:0.##} HP ({e.Detail}) | {e.HP:0.##} HP left");
                else if (e.Kind == BattleEventKind.MeterChanged) log.Append($"\n  {e.Name} meter {e.Amount:+0.##;-0.##;0}");
                else if (e.Name != null) log.Append($"\n  {e.Name} {e.Kind} {e.Detail}");
            }
            log.Append($"\n{battle.Outcome} after {battle.Turns} turns");
            foreach (var fighter in battle.Fighters)
                log.Append($"\n  {fighter.Name}: {fighter.HP:0.##}/{fighter.MaxHP:0.##} HP");
            return log.ToString();
        }
    }
}
