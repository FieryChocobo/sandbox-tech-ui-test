using System.Text;
using Features.DeathRecap.Scripts.Data.Raw;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.DeathRecap.Scripts
{
    public class CombatActionRow : MonoBehaviour
    {
        [SerializeField]
        private Image background;
        [SerializeField]
        private TMP_Text text;

        public void Init(CombatAction combatAction, bool showBackground)
        {
            this.background.gameObject.SetActive(showBackground);

            this.text.text = Stringify(combatAction);
        }

        private string Stringify(CombatAction combatAction)
        {
            // Simplified method, takes a few assumptions
            var stringBuilder = new StringBuilder();
            stringBuilder.Append("[");
            stringBuilder.Append(combatAction.Timestamp.ToString("HH:mm:ss"));
            stringBuilder.Append("] ");
            stringBuilder.Append(combatAction.Actor.Name);
            if (combatAction.Attack != null)
            {
                stringBuilder.Append(" hits you for ");
                stringBuilder.AppendFormat("{0:N0} ", combatAction.Attack.DamageAmount);
                stringBuilder.Append(combatAction.Attack.DamageType);
                stringBuilder.Append(" damage.");
            }
            else if (combatAction.castSpell != null)
            {
                stringBuilder.Append("'s ");
                stringBuilder.Append(combatAction.castSpell.SpellInfo.Name);
                stringBuilder.Append(" hits you for ");
                stringBuilder.AppendFormat("{0:N0} ", combatAction.castSpell.DamageAmount);
                stringBuilder.Append(combatAction.castSpell.DamageType);
                stringBuilder.Append(" damage.");
            }

            return stringBuilder.ToString();
        }
    }
}
