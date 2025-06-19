using System;

namespace Features.DeathRecap.Scripts.Data.Raw
{
    [Serializable]
    public class Attack
    {
        public ItemInfo UsedWeaponInfo;
        public DamageType DamageType;
        public decimal DamageAmount;
    }
}
