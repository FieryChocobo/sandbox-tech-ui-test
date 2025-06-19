using System;
using Features.DeathRecap.Scripts.Data.Raw;
using Features.DeathRecap.Scripts.Data.UiModel;
using Features.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.DeathRecap.Scripts
{
    public class DamageSourceRow : MonoBehaviour
    {
        [SerializeField]
        private Image background;

        [SerializeField]
        private Image avatar;

        [SerializeField]
        private TMP_Text nameLabel;

        [SerializeField]
        private RectTransform damageBar;

        [SerializeField]
        private TMP_Text damageLabel;

        [SerializeField]
        private RectTransform[] crowdControlBar;

        [SerializeField]
        private TMP_Text crowdControlLabel;

        [SerializeField]
        private float maxBarWidth = 96.0f;

        [SerializeField]
        private float barToTextDistance = 8.0f;

        [SerializeField]
        private PhysicalDamageBox physicalDamageBox;

        [SerializeField]
        private Repeater spellsRepeater;

        public void Init(
            DeathRecapUiModel.ActorBreakdown damageSourceModel,
            decimal highestActorDamage,
            decimal highestActorCrowdControlDurationSeconds,
            bool showBackground)
        {
            this.background.gameObject.SetActive(showBackground);

            this.avatar.color = damageSourceModel.Actor.IconColor;
            this.nameLabel.text = damageSourceModel.Actor.Name;

            this.damageBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                this.maxBarWidth * (float)(damageSourceModel.TotalDamage / highestActorDamage));
            this.damageLabel.text = NumberFormatter.FormatDamage(damageSourceModel.TotalDamage);
            var anchoredPosition = this.damageLabel.rectTransform.anchoredPosition;
            this.damageLabel.rectTransform.anchoredPosition = new Vector2(this.damageBar.offsetMax.x + this.barToTextDistance, anchoredPosition.y);

            var crowdControlStartX = this.crowdControlBar[0].offsetMin.x;
            float xOffset = 0;
            for (int i = 0; i < Enum.GetValues(typeof(CrowdControlType)).Length; i++)
            {
                if ((CrowdControlType)i == CrowdControlType.None) continue;

                float barWidth = 0;
                if (damageSourceModel.CrowdControlPerType.TryGetValue((CrowdControlType)i, out var crowdControlDuration))
                {
                    this.crowdControlBar[i - 1].gameObject.SetActive(true);
                    // TODO wrong, squishes the rect
                    this.crowdControlBar[i - 1].anchoredPosition = new Vector2(crowdControlStartX + xOffset, this.crowdControlBar[i].anchoredPosition.y);
                    barWidth = this.maxBarWidth * (float)(crowdControlDuration / highestActorCrowdControlDurationSeconds);
                    this.crowdControlBar[i - 1].SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, barWidth);
                }
                else
                {
                    this.crowdControlBar[i - 1].gameObject.SetActive(false);
                }

                xOffset += barWidth;
            }

            this.crowdControlLabel.text = String.Format("{0:0.##}s", damageSourceModel.TotalCrowdControlDurationSeconds);
            this.crowdControlLabel.rectTransform.anchoredPosition = new Vector2(
                crowdControlStartX + xOffset + this.barToTextDistance,
                this.crowdControlLabel.rectTransform.anchoredPosition.y);

            this.physicalDamageBox.Init(damageSourceModel.AttackCount, damageSourceModel.AttackDamage);

            this.spellsRepeater.Clear();
            foreach (var spellSummary in damageSourceModel.Spells)
            {
                var spellBox = this.spellsRepeater.AddItem<SpellBox>();
                spellBox.Init(spellSummary);
            }
        }
    }
}