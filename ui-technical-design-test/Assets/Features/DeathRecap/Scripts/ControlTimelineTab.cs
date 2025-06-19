using System.Collections.Generic;
using Features.DeathRecap.Scripts.Data.UiModel;
using Features.UI;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

namespace Features.DeathRecap.Scripts
{
    public class ControlTimelineTab : MonoBehaviour
    {
        [SerializeField]
        private Image focusButtonZoomInIcon;

        [SerializeField]
        private Image focusButtonZoomOutIcon;

        [SerializeField]
        private RectTransform scrollViewContent;

        [SerializeField]
        private GridLayoutGroup timelineEntriesLayoutGroup;

        [SerializeField]
        private float timelineContentZoomedInWidth = 70 * (MAX_SECONDS_DISPLAYED + 1);

        [SerializeField]
        private float timelineContentZoomedOutWidth = 70 * (MIN_SECONDS_DISPLAYED + 1) + 1;

        [SerializeField]
        private Repeater timelineEntries;

        [SerializeField]
        private Repeater timelineLabels;

        public const int MAX_SECONDS_DISPLAYED = 180;
        private const int MIN_SECONDS_DISPLAYED = 10;

        private bool zoomedIn = true;
        private Observable<int> timelineWindowInSeconds;
        private float timelineContentWidth;
        private List<DeathRecapUiModel.CrowdControlEvent> crowdControlEvents;

        public void Init(List<DeathRecapUiModel.CrowdControlEvent> crowdControlEvents)
        {
            this.crowdControlEvents = crowdControlEvents;
            this.timelineWindowInSeconds = new Observable<int>();

            this.UpdateZoom();
            this.InitTimeline();
        }

        private void InitTimeline()
        {
            this.timelineEntries.Clear();

            // Logic: Pass it into the first controlTimelineEntry
            // if it returns true, all good
            // otherwise try with next controlTimelineEntry
            // until any return true OR we are creating a new entry
            foreach (var crowdControlEvent in this.crowdControlEvents)
            {
                bool added = false;

                for (int i = 0; this.timelineEntries.TryGetItem(i, out ControlTimelineEntry entry); i++)
                {
                    if (entry.Add(crowdControlEvent))
                    {
                        added = true;
                        break;
                    }
                }

                if (!added)
                {
                    var newEntry = this.timelineEntries.AddItem<ControlTimelineEntry>();
                    newEntry.Init(this.timelineContentZoomedOutWidth, this.timelineContentWidth, this.timelineWindowInSeconds);
                    bool success = newEntry.Add(crowdControlEvent);
                    Assert.IsTrue(success, "Newly created entry should always accept the control event.");
                }
            }
        }

        public void ToggleZoom()
        {
            this.zoomedIn = !this.zoomedIn;

            this.UpdateZoom();
            this.InitTimeline();
        }

        private void UpdateZoom()
        {
            this.timelineLabels.Clear();

            if (this.zoomedIn)
            {
                this.timelineWindowInSeconds.Value = MIN_SECONDS_DISPLAYED;
                this.timelineContentWidth = this.timelineContentZoomedInWidth;
                this.focusButtonZoomInIcon.gameObject.SetActive(false);
                this.focusButtonZoomOutIcon.gameObject.SetActive(true);


                var displayedLabels = MAX_SECONDS_DISPLAYED + 1;
                for (int i = 0; i < displayedLabels; i++)
                {
                    var timelineLabel = this.timelineLabels.AddItem<TimelineLabel>();
                    timelineLabel.Init(i);
                }
            }
            else
            {
                this.timelineWindowInSeconds.Value = MAX_SECONDS_DISPLAYED;
                this.timelineContentWidth = this.timelineContentZoomedOutWidth;
                this.focusButtonZoomInIcon.gameObject.SetActive(true);
                this.focusButtonZoomOutIcon.gameObject.SetActive(false);
                for (int i = 0; i < (MIN_SECONDS_DISPLAYED + 1); i++)
                {
                    var timelineLabel = this.timelineLabels.AddItem<TimelineLabel>();
                    timelineLabel.Init((int)(this.timelineWindowInSeconds.Value * (i / (float)MIN_SECONDS_DISPLAYED)));
                }
            }

            this.scrollViewContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, this.timelineContentWidth);
            this.timelineEntriesLayoutGroup.cellSize = new Vector2(this.timelineContentWidth, this.timelineEntriesLayoutGroup.cellSize.y);
        }
    }
}