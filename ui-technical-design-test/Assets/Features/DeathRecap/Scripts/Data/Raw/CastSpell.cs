using System;
using System.Text;

namespace Features.DeathRecap.Scripts.Data.Raw
{
    [Serializable]
    public class CastSpell
    {
        public SpellInfo SpellInfo;
        
        public DamageType DamageType;
        public decimal DamageAmount;
        
        public CrowdControlType ControlType;
        public int ControlDurationMS;

        public decimal HealAmount;
    }
}
