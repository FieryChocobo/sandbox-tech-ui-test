using System;
using Features.UI;
using TMPro;
using UnityEngine;

namespace Features.DeathRecap.Scripts
{
    public class PhysicalDamageBox : MonoBehaviour
    {
        [SerializeField]
        private GameObject countBackground;

        [SerializeField]
        private TMP_Text countLabel;

        [SerializeField]
        private TMP_Text damageLabel;

        public void Init(int attackCount, decimal attackDamage)
        {
            if (attackCount > 0)
            {
                this.countBackground.SetActive(true);
                this.countLabel.text = String.Format("{0:0}", attackCount);
            }
            else
            {
                this.countBackground.SetActive(false);
            }

            this.damageLabel.text = NumberFormatter.FormatDamage(attackDamage);
        }
    }
}