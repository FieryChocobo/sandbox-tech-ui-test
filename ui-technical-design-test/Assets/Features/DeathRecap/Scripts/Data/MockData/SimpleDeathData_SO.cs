using System;
using Features.DeathRecap.Scripts.Data.Raw;
using UnityEngine;

namespace Features.DeathRecap.Scripts.Data.MockData
{
    [CreateAssetMenu(fileName = "Simple", menuName = "DeathRecap/MockData/Simple")]
    public class SimpleDeathData_SO : DeathData_SO
    {
        protected override void FillMockData(DeathData deathData)
        {
            var timestamp = DateTime.Today.AddHours(11).AddMinutes(23).AddSeconds(26);
            Func<DateTime> getTimestamp = () => { timestamp = timestamp.AddMilliseconds(300); return timestamp; };
            
            
            var playerMountey = new Actor
            {
                Name = "Mountey",
                IconColor = MockUtil.FromHex("#7B4B5C"),
                Type = ActorType.Player,
            };
            var weaponEldersGrovekeeper = new ItemInfo
            {
                Name = "T8.3 Elder's Grovekeeper",
                IconColor = MockUtil.FromHex("#925638"),
            };
            var spellThreateningStrike = new SpellInfo
            {
                Name = "Threatening Strike",
                IconColor = MockUtil.FromHex("#FF8838"),
            };
            var spellSeismicTremor = new SpellInfo
            {
                Name = "Seismic Tremor",
                IconColor = MockUtil.FromHex("#FF9A5A"),
            };
            var spellEnergyDischarge = new SpellInfo {
                IconColor = Color.yellow,
                Name = "Energy Discharge",
            };
            deathData.CombatActions = new() {
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    castSpell = new CastSpell
                    {
                        SpellInfo = new SpellInfo
                        {
                            Name = "Jump Stun",
                            IconColor = MockUtil.FromHex("#831608"),
                        },
                        DamageAmount = 212,
                        DamageType = DamageType.Physical,
                        ControlType = CrowdControlType.Stun,
                        ControlDurationMS = 1800,
                    },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellThreateningStrike,
                        DamageAmount = 217,
                        DamageType = DamageType.Physical,
                    },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellSeismicTremor,
                        DamageAmount = 187,
                        DamageType = DamageType.Physical,
                    },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction {
                    Timestamp = getTimestamp(),
                    Actor = new Actor {
                        IconColor = Color.red,
                        Name = "Avalonian Wizard",
                        Type = ActorType.Mob,
                    },
                    castSpell = new CastSpell {
                        SpellInfo = spellEnergyDischarge,

                        DamageAmount = 386,
                        DamageType = DamageType.Magical,
                        
                        ControlType = CrowdControlType.Root,
                        ControlDurationMS = 940,
                    },
                },
                
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellThreateningStrike,
                        DamageAmount = 217,
                        DamageType = DamageType.Physical,
                    },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellSeismicTremor,
                        DamageAmount = 423,
                        DamageType = DamageType.Physical,
                    },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellThreateningStrike,
                        DamageAmount = 217,
                        DamageType = DamageType.Physical,
                    },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    castSpell = new CastSpell
                    {
                        SpellInfo = spellThreateningStrike,
                        DamageAmount = 217,
                        DamageType = DamageType.Physical,
                    },
                },
                new CombatAction
                {
                    Timestamp = getTimestamp(),
                    Actor = playerMountey,
                    Attack = new Attack
                    {
                        UsedWeaponInfo = weaponEldersGrovekeeper,
                        DamageAmount = 109,
                        DamageType = DamageType.Physical,
                    }
                },
            };
            
            deathData.TimeOfDeath = getTimestamp().AddSeconds(1);
        }
    }
}
