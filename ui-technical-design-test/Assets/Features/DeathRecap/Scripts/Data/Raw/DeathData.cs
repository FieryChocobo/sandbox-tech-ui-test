using System;
using System.Collections.Generic;

namespace Features.DeathRecap.Scripts.Data.Raw
{
    [Serializable]
    public class DeathData
    {
        public DateTime TimeOfDeath;
        public List<CombatAction> CombatActions;

        public decimal TotalDamage
        {
            get
            {
                decimal sum = 0;
                for (int i = 0; i < CombatActions.Count; i++)
                {
                    sum += CombatActions[i].TotalDamage;
                }
                return sum;
            }
        }

        public int TotalCrowdControlDuration
        {
            get
            {
                int totalDuration = 0;
                for (int i = 0; i < CombatActions.Count; i++)
                {
                    var cc = CombatActions[i].castSpell;
                    if (cc != null && cc.ControlType != CrowdControlType.None)
                    {
                        totalDuration += cc.ControlDurationMS;
                    }
                }
                return totalDuration;
            }
        }
    }
}
