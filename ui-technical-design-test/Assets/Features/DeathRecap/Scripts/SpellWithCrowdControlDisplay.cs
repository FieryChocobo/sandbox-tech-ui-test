using Features.DeathRecap.Scripts.Data.MockData;
using Features.DeathRecap.Scripts.Data.Raw;
using Features.DeathRecap.Scripts.Data.UiModel;
using UnityEngine;
using UnityEngine.UI;

namespace Features.DeathRecap.Scripts
{
    public class SpellWithCrowdControlDisplay : MonoBehaviour
    {
        [SerializeField]
        private Image spellIcon;

        [SerializeField]
        private RectTransform crowdControlBar;

        [SerializeField]
        private Image crowdControlBarImage;

        private RectTransform rectTransform;

        public float RectRight
        {
            get { return this.RectTransform.anchoredPosition.x + this.crowdControlBar.offsetMax.x; }
        }
        
        private RectTransform RectTransform 
        {
            get
            {
                if (this.rectTransform == null)
                {
                    this.rectTransform = this.GetComponent<RectTransform>();
                }

                return this.rectTransform;
            }
        }


        public void Init(DeathRecapUiModel.CrowdControlEvent crowdControlEvent, float xOffset, float barWidth)
        {
            var rectTransform = this.RectTransform;
            rectTransform.anchoredPosition = new Vector2(xOffset, rectTransform.anchoredPosition.y);

            this.spellIcon.color = crowdControlEvent.SpellInfo.IconColor;

            Color crowdControlColor;
            switch (crowdControlEvent.Type)
            {
                case CrowdControlType.Stun:
                    crowdControlColor = MockUtil.FromHex("#F2B83B");
                    break;
                case CrowdControlType.Slow:
                    crowdControlColor = MockUtil.FromHex("#F66D22");
                    break;
                case CrowdControlType.Root:
                    crowdControlColor = MockUtil.FromHex("#F69522");
                    break;
                case CrowdControlType.Silence:
                    crowdControlColor = MockUtil.FromHex("#A07DB7");
                    break;
                default:
                case CrowdControlType.Other:
                    crowdControlColor = MockUtil.FromHex("#999999");
                    break;
            }

            this.crowdControlBarImage.color = crowdControlColor;

            this.crowdControlBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, barWidth);
        }

    }
}