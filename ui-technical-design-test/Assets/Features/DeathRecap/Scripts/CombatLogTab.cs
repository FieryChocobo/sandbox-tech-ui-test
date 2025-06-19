using System.Collections.Generic;
using Features.DeathRecap.Scripts.Data.Raw;
using Features.UI;
using UnityEngine;

namespace Features.DeathRecap.Scripts
{
    public class CombatLogTab : MonoBehaviour
    {
        [SerializeField]
        private Repeater combatActions;

        public void Init(List<CombatAction> combatActionsModel)
        {
            this.combatActions.Clear();

            int rowIndex = 0;
            foreach (var combatAction in combatActionsModel)
            {
                var combatActionRow = this.combatActions.AddItem<CombatActionRow>();
                combatActionRow.Init(combatAction, rowIndex % 2 == 1);
                rowIndex++;
            }
        }
    }
}
