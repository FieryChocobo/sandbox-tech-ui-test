using System;
using Features.DeathRecap.Scripts.Data.Raw;
using UnityEngine;

namespace Features.DeathRecap.Scripts.Data.MockData
{
    [CreateAssetMenu(fileName = "ComplexExpanded", menuName = "DeathRecap/MockData/CrazyDeathData")]
    public class CrazyDeathData_SO : DeathData_SO
    {
        protected override void FillMockData(DeathData deathData)
        {
            var timestamp = DateTime.Today.AddHours(11).AddMinutes(23).AddSeconds(26);
            Func<DateTime> getTimestamp = () =>
            {
                timestamp = timestamp.AddMilliseconds(300 + UnityEngine.Random.Range(-200,200));
                return timestamp;
            };

            // Existing actors
            var avalonianWizard1 = new Actor
                { Name = "Avalonian Wizard", IconColor = MockUtil.FromHex("#FDFAD6"), Type = ActorType.Mob };
            var avalonianWizard2 = new Actor
                { Name = "Avalonian Wizard", IconColor = MockUtil.FromHex("#FDFAD6"), Type = ActorType.Mob };
            var wolf1 = new Actor { Name = "Wolf", IconColor = MockUtil.FromHex("#50549A"), Type = ActorType.Mob };
            var wolf2 = new Actor { Name = "Wolf", IconColor = MockUtil.FromHex("#50549A"), Type = ActorType.Mob };
            var wolf3 = new Actor { Name = "Wolf", IconColor = MockUtil.FromHex("#50549A"), Type = ActorType.Mob };
            var strangeFirestarter = new Actor
                { Name = "Strange Firestarter", IconColor = MockUtil.FromHex("#6C1206"), Type = ActorType.Mob };
            var volatileMephit = new Actor
                { Name = "Volatile Mephit", IconColor = MockUtil.FromHex("#A71316"), Type = ActorType.Mob };
            var arcaneMephit = new Actor
                { Name = "Arcane Mephit", IconColor = MockUtil.FromHex("#371B5D"), Type = ActorType.Mob };
            var actorEnvironment = new Actor
                { Name = "Environment", IconColor = MockUtil.FromHex("#4D5E5C"), Type = ActorType.Environmental };

            // New entities
            var actorSelf = new Actor
                { Name = "AVeryLongName123", IconColor = MockUtil.FromHex("#0E7B54"), Type = ActorType.Player };
            var actorAllyPlayer = new Actor
                { Name = "ALongerName12345", IconColor = MockUtil.FromHex("#3A7B0D"), Type = ActorType.Player };
            var goblinRaider = new Actor
                { Name = "Goblin Raider", IconColor = MockUtil.FromHex("#6B8E23"), Type = ActorType.Mob };
            var forestEnt = new Actor
                { Name = "Forest Ent", IconColor = MockUtil.FromHex("#2E8B57"), Type = ActorType.Mob };
            var necromancerLord = new Actor
                { Name = "Necromancer Lord", IconColor = MockUtil.FromHex("#3F2A2A"), Type = ActorType.Mob };
            var spikesTrap = new Actor
                { Name = "Spikes Trap", IconColor = MockUtil.FromHex("#8B4513"), Type = ActorType.Environmental };

            // Existing spells
            var spellFlamingCircle = new SpellInfo { Name = "Flaming Circle", IconColor = MockUtil.FromHex("#F37D19") };
            var spellEnergyDischarge = new SpellInfo
                { Name = "Energy Discharge", IconColor = MockUtil.FromHex("#FFF988") };
            var spellFieldOfSilence = new SpellInfo
                { Name = "Field of Silence", IconColor = MockUtil.FromHex("#4C1476") };

            // New spells
            var spellThunderClap = new SpellInfo { Name = "Thunder Clap", IconColor = MockUtil.FromHex("#FFD700") };
            var spellIceShard = new SpellInfo { Name = "Ice Shard", IconColor = MockUtil.FromHex("#A2D5F2") };
            var spellPoisonCloud = new SpellInfo { Name = "Poison Cloud", IconColor = MockUtil.FromHex("#7F4E52") };
            var spellHealingWave = new SpellInfo { Name = "Healing Wave", IconColor = MockUtil.FromHex("#AFFFD5") };
            var spellZoomies = new SpellInfo { Name = "Zoomies", IconColor = MockUtil.FromHex("#4C1476") };
            var spellLayOnHands = new SpellInfo { Name = "Lay On Hands", IconColor = MockUtil.FromHex("#4C1476") };
            var spellSummonHammer = new SpellInfo { Name = "Summon Hammer", IconColor = MockUtil.FromHex("#4C1476") };

            deathData.CombatActions = new()
            {
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = wolf1,
                    Attack = new Attack { DamageAmount = 25, DamageType = DamageType.Physical },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = wolf2,
                    Attack = new Attack { DamageAmount = 25, DamageType = DamageType.Physical },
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
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = wolf3,
                    Attack = new Attack { DamageAmount = 25, DamageType = DamageType.Physical },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = avalonianWizard1,
                    Attack = new Attack { DamageAmount = 690, DamageType = DamageType.Magical },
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
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = avalonianWizard2,
                    Attack = new Attack { DamageAmount = 690, DamageType = DamageType.Magical },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = strangeFirestarter,
                    castSpell = new CastSpell
                    {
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
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = strangeFirestarter,
                    Attack = new Attack { DamageAmount = 22, DamageType = DamageType.Magical },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = avalonianWizard1,
                    castSpell = new CastSpell
                    {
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
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = wolf1,
                    Attack = new Attack { DamageAmount = 21, DamageType = DamageType.Physical },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = wolf2,
                    Attack = new Attack { DamageAmount = 21, DamageType = DamageType.Physical },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = avalonianWizard1,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellEnergyDischarge,
                        DamageAmount = 386,
                        DamageType = DamageType.Magical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = avalonianWizard1,
                    castSpell = new CastSpell
                    {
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
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = avalonianWizard1,
                    castSpell = new CastSpell
                    {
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
                    Actor = wolf3,
                    Attack = new Attack { DamageAmount = 21, DamageType = DamageType.Physical },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = strangeFirestarter,
                    Attack = new Attack { DamageAmount = 22, DamageType = DamageType.Magical },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = goblinRaider,
                    Attack = new Attack { DamageAmount = 34, DamageType = DamageType.Physical }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = goblinRaider,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellPoisonCloud,
                        DamageAmount = 45,
                        DamageType = DamageType.Magical,
                        ControlType = CrowdControlType.Slow,
                        ControlDurationMS = 2000,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = forestEnt,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellThunderClap,
                        DamageAmount = 120,
                        DamageType = DamageType.Magical,
                        ControlType = CrowdControlType.Stun,
                        ControlDurationMS = 800,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = forestEnt,
                    Attack = new Attack { DamageAmount = 50, DamageType = DamageType.Physical }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = necromancerLord,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellIceShard,
                        DamageAmount = 220,
                        DamageType = DamageType.Magical,
                        ControlType = CrowdControlType.None,
                        ControlDurationMS = 0,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = necromancerLord,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellPoisonCloud,
                        DamageAmount = 60,
                        DamageType = DamageType.Magical,
                        ControlType = CrowdControlType.Slow,
                        ControlDurationMS = 3000,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = spikesTrap,
                    Attack = new Attack { DamageAmount = 75, DamageType = DamageType.Physical }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = actorSelf,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellHealingWave,
                        DamageAmount = 300,
                        DamageType = DamageType.Healing,
                        ControlType = CrowdControlType.None,
                        ControlDurationMS = 0,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = actorAllyPlayer,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellHealingWave,
                        DamageAmount = 150,
                        DamageType = DamageType.Healing,
                        ControlType = CrowdControlType.None,
                        ControlDurationMS = 0,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = actorSelf,
                    Attack = new Attack { DamageAmount = 88, DamageType = DamageType.Physical }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = wolf1,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellIceShard,
                        DamageAmount = 30,
                        DamageType = DamageType.Magical,
                        ControlType = CrowdControlType.None,
                        ControlDurationMS = 0,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = wolf2,
                    Attack = new Attack { DamageAmount = 18, DamageType = DamageType.Physical }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = wolf3,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellPoisonCloud,
                        DamageAmount = 55,
                        DamageType = DamageType.Magical,
                        ControlType = CrowdControlType.Slow,
                        ControlDurationMS = 2500,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = strangeFirestarter,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellFlamingCircle,
                        DamageAmount = 95,
                        DamageType = DamageType.Magical,
                        ControlType = CrowdControlType.Slow,
                        ControlDurationMS = 500,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = volatileMephit,
                    Attack = new Attack { DamageAmount = 47, DamageType = DamageType.Physical }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = volatileMephit,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellThunderClap,
                        DamageAmount = 110,
                        DamageType = DamageType.Magical,
                        ControlType = CrowdControlType.Stun,
                        ControlDurationMS = 600,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = arcaneMephit,
                    Attack = new Attack { DamageAmount = 39, DamageType = DamageType.Magical }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = arcaneMephit,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellFieldOfSilence,
                        DamageAmount = 0,
                        DamageType = DamageType.Magical,
                        ControlType = CrowdControlType.Silence,
                        ControlDurationMS = 4200,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = avalonianWizard1,
                    Attack = new Attack { DamageAmount = 705, DamageType = DamageType.Magical }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = avalonianWizard2,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellEnergyDischarge,
                        DamageAmount = 400,
                        DamageType = DamageType.Magical,
                        ControlType = CrowdControlType.Stun,
                        ControlDurationMS = 600,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = actorSelf,
                    Attack = new Attack { DamageAmount = 95, DamageType = DamageType.Physical }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = actorSelf,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellZoomies,
                        DamageAmount = 600,
                        DamageType = DamageType.Healing,
                        ControlType = CrowdControlType.None,
                        ControlDurationMS = 0,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = actorAllyPlayer,
                    Attack = new Attack { DamageAmount = 65, DamageType = DamageType.Physical }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = actorAllyPlayer,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellLayOnHands,
                        DamageAmount = 500,
                        DamageType = DamageType.Healing,
                        ControlType = CrowdControlType.None,
                        ControlDurationMS = 0,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(), Actor = actorEnvironment,
                    Attack = new Attack { DamageAmount = 60, DamageType = DamageType.Physical }
                }
            };
            deathData.TimeOfDeath = getTimestamp().AddSeconds(1);
        }
    }
}