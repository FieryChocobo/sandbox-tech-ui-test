using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Features.DeathRecap.Scripts.Data.Raw;
using UnityEngine;

namespace Features.DeathRecap.Scripts.Data.UiModel
{
    public partial class DeathRecapUiModel
    {
        public decimal TotalDamage { get; }
        public decimal TotalCrowdControlDurationSeconds { get; }
        public decimal TotalHealing { get; }
        public decimal HighestActorTotalDamage { get; }
        public decimal HighestActorTotalHealing { get; }
        public decimal HighestActorTotalCrowdControlDurationSeconds { get; }
        public List<ActorBreakdown> DamageBreakdown { get; }
        public List<BreakdownEntry<Actor, DamageType>> DamageBySource { get; }
        public List<BreakdownEntry<SpellInfo, Actor>> DamageBySkill { get; }
        public List<BreakdownEntry<DamageType, Actor>> DamageByType { get; }

        public List<BreakdownEntry<Actor, CrowdControlType>> CCBySource { get; }
        public List<BreakdownEntry<SpellInfo, Actor>> CCBySkill { get; }
        public List<BreakdownEntry<CrowdControlType, Actor>> CCByType { get; }
        public List<CrowdControlEvent> CrowdControlEvents { get; }
        public List<CombatAction> CombatActions { get; }

        public DeathRecapUiModel(DeathData data)
        {
            this.TotalDamage = 0;
            this.TotalHealing = 0;
            this.TotalCrowdControlDurationSeconds = 0;
            this.HighestActorTotalDamage = 0;
            this.HighestActorTotalHealing = 0;
            this.HighestActorTotalCrowdControlDurationSeconds = 0;

            this.CrowdControlEvents = new List<CrowdControlEvent>();
            Dictionary<Actor, ActorBreakdown> actorBreakdowns = new();
            foreach (var action in data.CombatActions)
            {
                TotalDamage += action.TotalDamage;
                TotalHealing += action.TotalHealing;
                if (action.castSpell != null && action.castSpell.ControlType != CrowdControlType.None)
                {
                    TotalCrowdControlDurationSeconds += action.castSpell.ControlDurationMS / 1000m;
                    var startMS = (int)(action.Timestamp - data.TimeOfDeath).TotalMilliseconds;
                    CrowdControlEvents.Add(new CrowdControlEvent
                    {
                        Actor = action.Actor,
                        SpellInfo = action.castSpell.SpellInfo,
                        // Cap durations to time of death
                        DurationMS = Math.Min(-startMS, action.castSpell.ControlDurationMS),
                        StartMS = startMS,
                        Type = action.castSpell.ControlType
                    });
                }

                if (action.Actor != null)
                {
                    if (!actorBreakdowns.TryGetValue(action.Actor, out var actorBreakdown))
                    {
                        actorBreakdown = new ActorBreakdown
                        {
                            Actor = action.Actor
                        };
                        actorBreakdowns[action.Actor] = actorBreakdown;
                    }

                    actorBreakdown.AddAction(action);
                }
            }

            DamageBreakdown = actorBreakdowns.Values
                .Select(b => b.Finish())
                .OrderByDescending(b => b.TotalDamage)
                .ToList();

            // 1) flatten all spell and attack actions into a uniform shape
            var allHits = data.CombatActions
                //for each combat action do this and then concatenate the returned list:
                .SelectMany(a =>
                    {
                        var list = new List<(Actor actor, SpellInfo skill, DamageType type, decimal dmg)>();
                        //if the action contains a spell
                        if (a.castSpell != null && a.castSpell.DamageAmount > 0)
                            list.Add((
                                a.Actor,
                                a.castSpell.SpellInfo,
                                a.castSpell.DamageType,
                                a.castSpell.DamageAmount
                            ));
                        //if the action has an attack
                        if (a.Attack != null && a.Attack.DamageAmount > 0)
                            list.Add((
                                a.Actor,
                                new SpellInfo
                                {
                                    IconColor = Color.red,
                                    Name = "Attack"
                                },
                                a.Attack.DamageType,
                                a.Attack.DamageAmount
                            ));
                        return list;
                    }
                )
                .ToList();

            // 1) bySource: key = actor, expanded entries = per‐DamageType
            var bySource = allHits
                .GroupBy(hit => hit.actor)
                .ToDictionary(
                    grp => grp.Key,
                    grp => grp
                        .GroupBy(hit => hit.type)
                        .Select(g2 =>
                            new ExpandedEntry<DamageType>(
                                g2.Key,
                                g2.Sum(h => h.dmg)
                            )
                        )
                        .OrderByDescending(e => e.Total)
                        .ToList()
                );

            // 2) bySkill: key = skill name, expanded entries = per‐Actor
            //This one is a little weird because we can't compare by reference, so we are grouping by name and then afterward grabbing a sample to keep a SpellInfo around
            //Ideally we would want an ID or extend SpellInfo with an EqualityComparer but in theory SpellInfo could be used in other places, so I'm not touching it
            var bySkill = allHits
                .GroupBy(hit => hit.skill.Name)
                .ToDictionary(
                    grp => grp.First().skill,
                    grp => grp
                        .GroupBy(hit => hit.actor)
                        .Select(g2 =>
                            new ExpandedEntry<Actor>(
                                g2.Key,
                                g2.Sum(h => h.dmg)
                            )
                        )
                        .OrderByDescending(e => e.Total)
                        .ToList()
                );

            // 3) byType: key = DamageType, expanded entries = per‐Actor
            var byType = allHits
                .GroupBy(hit => hit.type)
                .ToDictionary(
                    grp => grp.Key,
                    grp => grp
                        .GroupBy(hit => hit.actor)
                        .Select(g2 =>
                            new ExpandedEntry<Actor>(
                                g2.Key,
                                g2.Sum(h => h.dmg)
                            )
                        )
                        .OrderByDescending(e => e.Total)
                        .ToList()
                );

            DamageBySource = bySource
                .Select(b => new BreakdownEntry<Actor, DamageType>(b.Key, b.Value))
                .OrderByDescending(b => b.Total)
                .ToList();

            DamageBySkill = bySkill
                .Select(b => new BreakdownEntry<SpellInfo, Actor>(b.Key, b.Value))
                .OrderByDescending(b => b.Total)
                .ToList();

            DamageByType = byType
                .Select(b => new BreakdownEntry<DamageType, Actor>(b.Key, b.Value))
                .OrderByDescending(b => b.Total)
                .ToList();
            
            // Group by Actor -> ControlType
            var ccBySourceDict = CrowdControlEvents
                .GroupBy(e => e.Actor)
                .ToDictionary(
                    grp => grp.Key,
                    grp => grp
                        .GroupBy(e => e.Type)
                        .Select(g2 => new ExpandedEntry<CrowdControlType>(
                            g2.Key,
                            g2.Sum(e => e.DurationMS / 1000m)
                        ))
                        .OrderByDescending(e => e.Total)
                        .ToList()
                );

            // Group by SpellInfo.Name -> Actor
            var ccBySkillDict = CrowdControlEvents
                .GroupBy(e => e.SpellInfo.Name)
                .ToDictionary(
                    grp => grp.First().SpellInfo,
                    grp => grp
                        .GroupBy(e => e.Actor)
                        .Select(g2 => new ExpandedEntry<Actor>(
                            g2.Key,
                            g2.Sum(e => e.DurationMS / 1000m)
                        ))
                        .OrderByDescending(e => e.Total)
                        .ToList()
                );

            // Group by CrowdControlType -> Actor
            var ccByTypeDict = CrowdControlEvents
                .GroupBy(e => e.Type)
                .ToDictionary(
                    grp => grp.Key,
                    grp => grp
                        .GroupBy(e => e.Actor)
                        .Select(g2 => new ExpandedEntry<Actor>(
                            g2.Key,
                            g2.Sum(e => e.DurationMS / 1000m)
                        ))
                        .OrderByDescending(e => e.Total)
                        .ToList()
                );

            CCBySource = ccBySourceDict
                .Select(b => new BreakdownEntry<Actor, CrowdControlType>(b.Key, b.Value))
                .OrderByDescending(b => b.Total)
                .ToList();

            CCBySkill = ccBySkillDict
                .Select(b => new BreakdownEntry<SpellInfo, Actor>(b.Key, b.Value))
                .OrderByDescending(b => b.Total)
                .ToList();

            CCByType = ccByTypeDict
                .Select(b => new BreakdownEntry<CrowdControlType, Actor>(b.Key, b.Value))
                .OrderByDescending(b => b.Total)
                .ToList();

            if (DamageBreakdown.Count > 0)
            {
                this.HighestActorTotalDamage = DamageBreakdown[0].TotalDamage;
                this.HighestActorTotalHealing = DamageBreakdown.Max(a => a.TotalHealing);
                this.HighestActorTotalCrowdControlDurationSeconds =
                    DamageBreakdown.Max(breakdown => breakdown.TotalCrowdControlDurationSeconds);
            }

            this.CombatActions = new List<CombatAction>(data.CombatActions);
            this.CombatActions.Sort((a, b) => b.Timestamp.CompareTo(a.Timestamp));
        }

        public class ActorBreakdown
        {
            public Actor Actor { get; set; }
            public decimal TotalDamage { get; set; }
            public decimal TotalHealing { get; set; }
            public decimal TotalCrowdControlDurationSeconds { get; set; }
            public Dictionary<CrowdControlType, decimal> CrowdControlPerType { get; set; } = new();
            public int AttackCount { get; set; }
            public decimal AttackDamage { get; set; }
            public List<SpellSummary> Spells { get; set; }

            private readonly Dictionary<string, SpellSummary> _spells = new();

            public class SpellSummary
            {
                public SpellInfo SpellInfo { get; set; }
                public decimal TotalDamage { get; set; }
                public int Casts { get; set; }
            }

            public void AddAction(CombatAction action)
            {
                TotalDamage += action.TotalDamage;
                TotalHealing += action.TotalHealing;

                if (action.castSpell != null && action.castSpell.ControlType != CrowdControlType.None)
                {
                    var durationSeconds = action.castSpell.ControlDurationMS / 1000m;
                    TotalCrowdControlDurationSeconds += durationSeconds;
                    if (CrowdControlPerType.TryGetValue(action.castSpell.ControlType, out var value))
                    {
                        CrowdControlPerType[action.castSpell.ControlType] = value + durationSeconds;
                    }
                    else
                    {
                        CrowdControlPerType[action.castSpell.ControlType] = durationSeconds;
                    }
                }

                if (action.Attack != null)
                {
                    AttackCount += 1;
                    AttackDamage += action.Attack.DamageAmount;
                }

                if (action.castSpell != null)
                {
                    var spellName = action.castSpell.SpellInfo.Name;
                    if (!_spells.TryGetValue(spellName, out var group))
                    {
                        group = new ActorBreakdown.SpellSummary()
                        {
                            SpellInfo = action.castSpell.SpellInfo
                        };
                        _spells[spellName] = group;
                    }
                    group.Casts++;
                }
            }

            public ActorBreakdown Finish()
            {
                Spells = _spells.Values
                    .OrderByDescending(s => s.TotalDamage)
                    .Select(s => new ActorBreakdown.SpellSummary
                    {
                        SpellInfo = s.SpellInfo,
                        TotalDamage = s.TotalDamage,
                        Casts = s.Casts,
                    })
                    .ToList();

                return this;
            }
        }

        public class CrowdControlEvent
        {
            public Actor Actor;
            public SpellInfo SpellInfo;
            public int StartMS;
            public int DurationMS;
            public CrowdControlType Type;
        }
        
        public class BreakdownEntry<TKey1, TKey2>
        {
            public TKey1 Key { get; }
            public decimal Total { get; }
            public List<ExpandedEntry<TKey2>> ExpandedEntries { get; }

            public BreakdownEntry(TKey1 key, List<ExpandedEntry<TKey2>> expandedEntries)
            {
                Key = key;
                ExpandedEntries = expandedEntries;
                Total = expandedEntries.Sum(e => e.Total);
            }
        }

        public class ExpandedEntry<TKey>
        {
            public TKey Key { get; }
            public decimal Total { get; }

            public ExpandedEntry(TKey key, decimal total)
            {
                Key = key;
                Total = total;
            }
        }
    }
}