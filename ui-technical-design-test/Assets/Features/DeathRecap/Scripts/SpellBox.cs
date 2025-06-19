using System;
using Features.DeathRecap.Scripts.Data.UiModel;
using Features.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.DeathRecap.Scripts
{
    public class SpellBox : MonoBehaviour
    {
        [SerializeField]
        private Image icon;

        [SerializeField]
        private GameObject countBackground;

        [SerializeField]
        private TMP_Text countLabel;

        [SerializeField]
        private TMP_Text damageLabel;

        public void Init(DeathRecapUiModel.ActorBreakdown.SpellSummary spellSummary)
        {
            this.icon.color = spellSummary.SpellInfo.IconColor;
            if (spellSummary.Casts > 1)
            {
                this.countBackground.SetActive(true);
                this.countLabel.text = String.Format("{0:0}", spellSummary.Casts);
            }
            else
            {
                this.countBackground.SetActive(false);
            }

            this.damageLabel.text = NumberFormatter.FormatDamage(spellSummary.TotalDamage);
        }
    }
}