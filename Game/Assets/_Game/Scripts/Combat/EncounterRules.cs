using System;
using System.Collections.Generic;
using System.Linq;
using Oath.Data;

namespace Oath.Combat
{
    public sealed partial class Battle
    {
        private readonly BalanceSettings settings;
        private Fighter[] Allies(Fighter actor) =>
            fighters.Where(x => x.Alive && x.Team == actor.Team).ToArray();

        // Lists are in permanent slot order. LINQ's stable ordering resolves ties.
        internal static Fighter Lowest(IEnumerable<Fighter> team) => team.OrderBy(x => x.Fraction).First();

        private void Passive(Fighter owner, Fighter[] recipients)
        {
            var skill = owner.Definition.Passive;
            foreach (var step in skill.Steps)
            foreach (var target in recipients)
            {
                if (step.Kind == StepKind.Heal)
                {
                    double basis = step.CasterHP ? owner.MaxHP : target.MaxHP;
                    double amount = Math.Min(target.MaxHP - target.HP, target.Effects.HealingReceived(basis * step.Multiplier));
                    target.HP += amount;
                    Emit(BattleEventKind.Healed, target, skill.DisplayName, amount);
                }
                else
                {
                    decimal before = target.Effects.Meter.Points;
                    var result = effects.Apply(owner.Effects, target.Effects, step);
                    if (step.Kind == StepKind.ChangeTurnMeter)
                        Emit(BattleEventKind.MeterChanged, target, skill.DisplayName, (double)(target.Effects.Meter.Points - before));
                    else Emit(BattleEventKind.EffectResolved, target, $"{skill.DisplayName} {result}");
                }
            }
            Emit(BattleEventKind.PassiveTriggered, owner, skill.DisplayName);
        }

        private void CheckThreshold(Fighter target)
        {
            if (target.ThresholdReached || !(target.Has(Trigger.Threshold) || target.Has(Trigger.BossPhase))) return;
            var skill = target.Definition.Passive;
            if (target.Fraction * 100 >= skill.ThresholdPercent) return;
            target.ThresholdReached = true;
            if (skill.Trigger == Trigger.Threshold) Passive(target, Allies(target));
            else
            {
                target.Effects.BonusAttack = skill.BonusPercent;
                Emit(BattleEventKind.PhaseChanged, target, skill.DisplayName);
            }
        }

        private void ReactToAttack(Dictionary<Fighter, DamageResult> hits)
        {
            foreach (var owner in fighters.Where(x => x.Team != Current.Team && x.Has(Trigger.AllyAttacked)))
            {
                if (!hits.Keys.Any(x => x.Team == owner.Team && x != owner)) continue;
                var skill = owner.Definition.Passive;
                owner.Effects.BonusDefense = Math.Min(skill.MaxBonusPercent, owner.Effects.BonusDefense + skill.BonusPercent);
                foreach (var ally in Allies(owner))
                    if (ally != owner && hits.TryGetValue(ally, out var hit) && hit.Hit == HitKind.Critical)
                        Passive(owner, new[] { ally });
            }
        }

        private static SkillDefinition BossAction(Fighter actor) => (actor.Actions % 4) switch
        {
            0 => actor.Definition.Basic,
            1 => actor.Definition.Active1,
            2 => actor.Definition.Active2,
            _ => actor.Effects.Enemy.Toll
        };

        // This is the enemy controller. Player commands still enter through Battle.Use.
        public void PlayEnemy()
        {
            var actor = Current;
            if (actor == null || actor.Team != BattleTeam.Enemy || actor.Effects.Enemy == null)
                throw new InvalidOperationException("Expected an enemy definition on its own turn.");
            if (Provoker is Fighter forced) { Use(actor.Definition.Basic, forced); return; }
            var enemy = actor.Effects.Enemy;
            var allies = Allies(actor);
            var foes = Candidates(TargetRule.AllEnemies);
            if (enemy.IsBoss)
            {
                var action = BossAction(actor);
                Use(action, action.Target == TargetRule.SingleEnemy ? Lowest(foes) : null);
                return;
            }

            foreach (var rule in enemy.Rules)
            {
                if (!actor.Ready(rule.Skill)) continue;
                bool matches = rule.Condition switch
                {
                    RuleCondition.Always => true,
                    RuleCondition.AllyBelowHP => allies.Any(x => x.Fraction * 100 < rule.HPThresholdPercent),
                    RuleCondition.EnemyBelowHP => foes.Any(x => x.Fraction * 100 < rule.HPThresholdPercent),
                    RuleCondition.MultipleEnemiesAlive => foes.Length > 1,
                    RuleCondition.NoTeamDefense => allies.Length > 1 &&
                        allies.All(x => x.Effects.Find(EffectType.IncreaseDefense) == null),
                    RuleCondition.NeedsFormation => allies.Length > 1 &&
                        allies.Any(x => x.Effects.Shield == 0 || x.Effects.Find(EffectType.IncreaseDefense) == null),
                    RuleCondition.MissingSelfBuff => actor.Effects.Find(rule.RequiredBuff.Type) == null,
                    RuleCondition.MissingAllyBuff => allies.Any(x => x.Effects.Find(rule.RequiredBuff.Type) == null),
                    _ => false
                };
                if (!matches) continue;
                Fighter selected = rule.Priority switch
                {
                    TargetPriority.LowestHPEnemy => Lowest(foes),
                    TargetPriority.HighestHPEnemy => foes.OrderByDescending(x => x.Fraction).First(),
                    TargetPriority.HighestAttack => foes.OrderByDescending(x => x.Effects.Effective(Stat.Attack)).First(),
                    TargetPriority.HighestSpeed => foes.OrderByDescending(x => x.Effects.Meter.Speed).First(),
                    TargetPriority.LowestHPAlly => Lowest(allies),
                    TargetPriority.RandomEnemy => foes[random.Next(foes.Length)],
                    TargetPriority.Self => actor,
                    _ => null
                };
                Use(rule.Skill, selected);
                return;
            }
            Use(enemy.Basic, Lowest(foes));
        }
    }
}
