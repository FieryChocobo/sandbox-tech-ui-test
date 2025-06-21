using System;
using Features.DeathRecap.Scripts.Data.Raw;
using UnityEngine;

namespace Features.DeathRecap.Scripts.Data.MockData
{
    [CreateAssetMenu(fileName = "Complex", menuName = "DeathRecap/MockData/ReallyComplex")]
    public class ReallyComplexDeathData_SO : DeathData_SO
    {
        protected override void FillMockData(DeathData deathData)
        {
            var timestamp = DateTime.Today.AddHours(11).AddMinutes(23).AddSeconds(26);
            Func<DateTime> getTimestamp = () => { timestamp = timestamp.AddMilliseconds(300); return timestamp; };
            
            var avalonianWizard1 = new Actor {
                Name = "Avalonian Wizard",
                IconColor = MockUtil.FromHex("#FDFAD6"),
                Type = ActorType.Mob,
            }; 
            var avalonianWizard2 = new Actor {
                Name = "Avalonian Wizard",
                IconColor = MockUtil.FromHex("#FDFAD6"),
                Type = ActorType.Mob,
            };
            var wolf1 = new Actor {
                Name = "Wolf",
                IconColor = MockUtil.FromHex("#50549A"),
                Type = ActorType.Mob,
            };
            var wolf2 = new Actor {
                Name = "Wolf",
                IconColor = MockUtil.FromHex("#50549A"),
                Type = ActorType.Mob,
            };
            var wolf3 = new Actor {
                Name = "Wolf",
                IconColor = MockUtil.FromHex("#50549A"),
                Type = ActorType.Mob,
            };
            var strangeFirestarter = new Actor {
                Name = "Strange Firestarter",
                IconColor = MockUtil.FromHex("#6C1206"),
                Type = ActorType.Mob,
            };
            var spellFlamingCircle = new SpellInfo {
                Name = "Flaming Circle",
                IconColor = MockUtil.FromHex("#F37D19")
            };
            var spellEnergyDischarge = new SpellInfo {
                Name = "Energy Discharge",
                IconColor = MockUtil.FromHex("#FFF988")
            };
            var volatileMephit = new Actor {
                Name = "Volatile Mephit",
                IconColor = MockUtil.FromHex("#A71316"),
                Type = ActorType.Mob,
            };
            var arcaneMephit = new Actor {
                Name = "Arcane Mephit",
                IconColor = MockUtil.FromHex("#371B5D"),
                Type = ActorType.Mob,
            };
            var spellFieldOfSilence = new SpellInfo
            {
                IconColor = MockUtil.FromHex("#4C1476"),
                Name = "Field of Silence",
            };
            var spellZoomies = new SpellInfo
            {
                IconColor = MockUtil.FromHex("#4C1476"),
                Name = "Zoomies",
            };
            var spellLayOnHands = new SpellInfo
            {
                IconColor = MockUtil.FromHex("#4C1476"),
                Name = "Lay On Hands",
            };
            var spellSummonHammer = new SpellInfo
            {
                IconColor = MockUtil.FromHex("#4C1476"),
                Name = "Summon Hammer",
            };
            var actorEnvironment = new Actor
            {
                Name = "Environment",
                IconColor = MockUtil.FromHex("#4D5E5C"),
                Type = ActorType.Environmental,
            };
            var actorSelf = new Actor
            {
                Name = "AVeryLongName123",
                IconColor = MockUtil.FromHex("#0E7B54"),
                Type = ActorType.Player,
            };
            var actorAllyPlayer = new Actor
            {
                Name = "ALongerName12345",
                IconColor = MockUtil.FromHex("#3A7B0D"),
                Type = ActorType.Player,
            };
            deathData.CombatActions = new() {
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = wolf1,
                    Attack = new Attack { DamageAmount = 25, DamageType = DamageType.Physical},
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = wolf2,
                    Attack = new Attack { DamageAmount = 25, DamageType = DamageType.Physical},
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = arcaneMephit,
                    castSpell = new CastSpell()
                    {
                        SpellInfo = spellFieldOfSilence,
                        
                        DamageAmount = 0,
                        DamageType = DamageType.Magical,
                     
                        ControlType = CrowdControlType.Silence,
                        ControlDurationMS = 3700,
                    },
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = wolf3,
                    Attack = new Attack { DamageAmount = 25, DamageType = DamageType.Physical},
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = avalonianWizard1,
                    Attack = new Attack { DamageAmount = 690, DamageType = DamageType.Magical},
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = actorSelf,
                    castSpell = new CastSpell()
                    {
                        SpellInfo = spellZoomies,
                        
                        DamageAmount = 543,
                        DamageType = DamageType.Healing,
                     
                        ControlType = CrowdControlType.None,
                        ControlDurationMS = 0,
                    },
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = avalonianWizard2,
                    Attack = new Attack { DamageAmount = 690, DamageType = DamageType.Magical},
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = strangeFirestarter,
                    castSpell = new CastSpell {
                        SpellInfo = spellFlamingCircle,
                        
                        DamageAmount = 79,
                        DamageType = DamageType.Magical,
                        
                        ControlType = CrowdControlType.Slow,
                        ControlDurationMS = 400,
                    },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = actorEnvironment,
                    Attack = new Attack
                    {
                        DamageAmount = 51,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = strangeFirestarter,
                    Attack = new Attack { DamageAmount = 22, DamageType = DamageType.Magical},
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = avalonianWizard1,
                    castSpell = new CastSpell {
                        SpellInfo = spellEnergyDischarge,
                        
                        DamageAmount = 386,
                        DamageType = DamageType.Magical,
                        
                        ControlType = CrowdControlType.Stun,
                        ControlDurationMS = 550,
                    },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = actorAllyPlayer,
                    castSpell = new CastSpell()
                    {
                        SpellInfo = spellLayOnHands,
                        
                        DamageAmount = 424,
                        DamageType = DamageType.Healing,
                     
                        ControlType = CrowdControlType.None,
                        ControlDurationMS = 0,
                    },
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = wolf1,
                    Attack = new Attack { DamageAmount = 21, DamageType = DamageType.Physical},
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = wolf2,
                    Attack = new Attack { DamageAmount = 21, DamageType = DamageType.Physical},
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = avalonianWizard1,
                    castSpell = new CastSpell {
                        SpellInfo = spellEnergyDischarge,
                        DamageAmount = 386,
                        DamageType = DamageType.Magical,
                    }
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = avalonianWizard1,
                    castSpell = new CastSpell {
                        SpellInfo = spellSummonHammer,
                        DamageAmount = 586,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = actorEnvironment,
                    Attack = new Attack
                    {
                        DamageAmount = 51,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = avalonianWizard1,
                    castSpell = new CastSpell {
                        SpellInfo = spellEnergyDischarge,
                        
                        DamageAmount = 386,
                        DamageType = DamageType.Magical,
                        
                        ControlType = CrowdControlType.Stun,
                        ControlDurationMS = 550,
                    },
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = wolf3,
                    Attack = new Attack { DamageAmount = 21, DamageType = DamageType.Physical},
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = strangeFirestarter,
                    Attack = new Attack { DamageAmount = 22, DamageType = DamageType.Magical},
                },
            };

            deathData.TimeOfDeath = getTimestamp().AddSeconds(1);
        }
    }
}
