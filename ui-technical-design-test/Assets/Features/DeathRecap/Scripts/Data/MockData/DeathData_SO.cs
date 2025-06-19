using Features.DeathRecap.Scripts.Data.Raw;
using UnityEngine;

namespace Features.DeathRecap.Scripts.Data.MockData
{
    public abstract class DeathData_SO : ScriptableObject
    {
        public DeathData deathData = new DeathData();

        protected virtual void OnEnable()
        {
            this.FillMockData(this.deathData);
        }

        protected abstract void FillMockData(DeathData deathData);
    }
}
