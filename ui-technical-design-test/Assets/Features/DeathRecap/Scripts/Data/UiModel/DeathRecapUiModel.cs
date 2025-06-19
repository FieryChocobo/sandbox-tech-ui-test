using System;
using System.Collections.Generic;
using System.Linq;
using Features.DeathRecap.Scripts.Data.Raw;

namespace Features.DeathRecap.Scripts.Data.UiModel
{
    public class DeathRecapUiModel
    {
        public decimal TotalDamage { get; }
        public decimal TotalCrowdControlDurationSeconds { get; }
        public decimal HighestActorTotalDamage { get; }
        public decimal HighestActorTotalCrowdControlDurationSeconds { get; }
        public List<ActorBreakdown> DamageBreakdown { get; }
        public List<CrowdControlEvent> CrowdControlEvents { get; }
        public List<CombatAction> CombatActions {get; }

        public DeathRecapUiModel(DeathData data)
        {
            this.TotalDamage = 0;
            this.TotalCrowdControlDurationSeconds = 0;
            this.HighestActorTotalDamage = 0;
            this.HighestActorTotalCrowdControlDurationSeconds = 0;

            this.CrowdControlEvents = new List<CrowdControlEvent>();
            Dictionary<Actor, ActorBreakdown> actorBreakdowns = new();
            foreach (var action in data.CombatActions)
            {
                TotalDamage += action.TotalDamage;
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
                        actorBreakdown = new ActorBreakdown {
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

            if (DamageBreakdown.Count > 0)
            {
                this.HighestActorTotalDamage = DamageBreakdown[0].TotalDamage;
                this.HighestActorTotalCrowdControlDurationSeconds = DamageBreakdown.Max(breakdown => breakdown.TotalCrowdControlDurationSeconds);
            }
            
            this.CombatActions = new List<CombatAction>(data.CombatActions);
            // Sort descending by timestamp
            this.CombatActions.Sort((a, b) => b.Timestamp.CompareTo(a.Timestamp));
        }

        public class ActorBreakdown
        {
            public Actor Actor { get; set; }
            public decimal TotalDamage { get; set; }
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
                        group = new ActorBreakdown.SpellSummary() {
                            SpellInfo = action.castSpell.SpellInfo
                        };
                        _spells[spellName] = group;
                    }
                    group.TotalDamage += action.castSpell.DamageAmount;
                    group.Casts++;
                }
            }

            public ActorBreakdown Finish()
            {
                Spells = _spells.Values
                    .OrderByDescending(s => s.TotalDamage)
                    .Select(s => new ActorBreakdown.SpellSummary {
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
    }
}
