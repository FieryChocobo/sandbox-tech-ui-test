using Features.DeathRecap.Scripts.Data.UiModel;
using Features.UI;
using UnityEngine;

namespace Features.DeathRecap.Scripts
{
    public class ControlTimelineEntry : MonoBehaviour
    {
        [SerializeField]
        private RectTransform rect;
        
        [SerializeField]
        private Repeater spellsRepeater;

        private float timelineContentWidth;
        private float timelineViewportWidth;
        private Observable<int> timelineWindowInSeconds;
        private SpellWithCrowdControlDisplay latestSpellDisplay = null;

        public void Init(float timelineViewportWidth, float timelineContentWidth, Observable<int> timelineWindowInSeconds)
        {
            this.timelineContentWidth = timelineContentWidth;
            this.timelineViewportWidth = timelineViewportWidth;
            this.timelineWindowInSeconds = timelineWindowInSeconds;
            
            this.spellsRepeater.Clear();
        }

        /// <returns>true, if the event has been added without overlap.
        /// If false is returned, the event has not been added.</returns>
        public bool Add(DeathRecapUiModel.CrowdControlEvent crowdControlEvent)
        {
            var spellDisplayXOffset = this.CalculateSpellDisplayLeft(crowdControlEvent.StartMS);
            if (this.latestSpellDisplay == null || 
                this.latestSpellDisplay.RectRight < spellDisplayXOffset)
            {
                var spellDisplay = spellsRepeater.AddItem<SpellWithCrowdControlDisplay>();
                float crowdControlBarWidth = CalculateAbsoluteWidthInTimeline(crowdControlEvent.DurationMS);
                spellDisplay.Init(crowdControlEvent, spellDisplayXOffset, crowdControlBarWidth);
                this.latestSpellDisplay = spellDisplay;

                return true;
            }

            return false;
        }

        private float CalculateSpellDisplayLeft(int startMS)
        {
            // StartMS = the amount of milliseconds before the death that this CC happened
            
            // examples:
            //  Start = -5,000ms, width = 900, timelineWindow = 10s --> 450
            //  Start = -4,000ms, width = 900, timelineWindow = 10s --> 360
            //  Start = -160,000ms, width = 770, timelineWindow = 180s --> 360
            float seconds = -startMS / 1000f;
            seconds += (int)(0.1 * this.timelineWindowInSeconds); // add visually time to respect the first timeline vertical bar were the death is shown
            float normalizedPosition = seconds / ControlTimelineTab.MAX_SECONDS_DISPLAYED;
            return this.timelineContentWidth * (1 - normalizedPosition);
        }

        private float CalculateAbsoluteWidthInTimeline(int milliseconds)
        {
            float seconds = milliseconds / 1000f;
            float normalizedPosition = seconds / timelineWindowInSeconds;
            return this.timelineViewportWidth * normalizedPosition;
        }
    }
}