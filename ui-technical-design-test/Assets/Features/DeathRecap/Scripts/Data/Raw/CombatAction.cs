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

        //As mentioned in DamageType I've cheated a little here and just set that Healing is stored like damage with a unique damage type because it makes it easier to parse the data.
        //But realistically this probably isn't how this data would be stored.
        public decimal TotalDamage
        {
            get
            {
                decimal totalDamage = 0;
                if (this.castSpell != null)
                {
                    if (this.castSpell.DamageType != DamageType.Healing) totalDamage += this.castSpell.DamageAmount;
                }
                if (this.Attack != null)
                {
                    //Attacks that heal? Sure, why not. Unlikely to ever really happen, but it's better to support the edgecase
                    if (this.Attack.DamageType != DamageType.Healing) totalDamage += this.Attack.DamageAmount;
                }
                return totalDamage;
            }
        }
        
        public decimal TotalHealing
        {
            get
            {
                decimal totalHealing = 0;
                if (this.castSpell != null)
                {
                    if (this.castSpell.DamageType == DamageType.Healing) totalHealing += this.castSpell.DamageAmount;
                }
                if (this.Attack != null)
                {
                    //Attacks that heal? Sure, why not. Unlikely to ever really happen, but it's better to support the edgecase
                    if (this.Attack.DamageType == DamageType.Healing) totalHealing += this.Attack.DamageAmount;
                }
                return totalHealing;
            }
        }
    }
}
