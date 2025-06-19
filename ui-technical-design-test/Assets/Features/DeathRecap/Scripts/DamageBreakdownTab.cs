using System.Collections.Generic;
using Features.DeathRecap.Scripts.Data.UiModel;
using Features.UI;
using UnityEngine;

namespace Features.DeathRecap.Scripts
{
    public class DamageBreakdownTab : MonoBehaviour
    {
        [SerializeField]
        private Repeater damageSources;

        public void Init(List<DeathRecapUiModel.ActorBreakdown> damageBreakdownModel, decimal highestActorDamage, decimal highestActorCrowdControlDurationSeconds)
        {
            this.damageSources.Clear();

            int rowIndex = 0;
            foreach (var damagePerActor in damageBreakdownModel)
            {
                var damageSourceRow = this.damageSources.AddItem<DamageSourceRow>();
                damageSourceRow.Init(damagePerActor, highestActorDamage, highestActorCrowdControlDurationSeconds, rowIndex % 2 == 1);
                rowIndex++;
            }
        }
    }
}
