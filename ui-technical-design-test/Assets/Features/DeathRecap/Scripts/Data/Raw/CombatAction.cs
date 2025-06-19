using System;
using UnityEngine.Serialization;

namespace Features.DeathRecap.Scripts.Data.Raw
{
    [Serializable]
    public class CombatAction
    {
        public DateTime Timestamp;
        public Actor Actor;
        public Attack Attack;
        public CastSpell castSpell;

        public decimal TotalDamage
        {
            get
            {
                decimal totalDamage = 0;
                if (this.castSpell != null)
                {
                    totalDamage += this.castSpell.DamageAmount;
                }
                if (this.Attack != null)
                {
                    totalDamage += this.Attack.DamageAmount;
                }
                return totalDamage;
            }
        }
    }
}
