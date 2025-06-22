using System;
using System.Collections.Generic;
using Features.DeathRecap.Scripts.Data.Raw;
using Features.DeathRecap.Scripts.Data.UiModel;
using Features.UI;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Features.DeathRecap.Scripts
{
    public class ControlTimelineTab : MonoBehaviour
    {
        [SerializeField] private Image focusButtonZoomInIcon;
        [SerializeField] private Image focusButtonZoomOutIcon;

        [SerializeField] private RectTransform scrollViewContent;
        [SerializeField] private GridLayoutGroup timelineEntriesLayoutGroup;
        [SerializeField] private Repeater timelineEntries;
        [SerializeField] private Repeater timelineLabels;

        [SerializeField] private HealthGraph healthGraph;

        private float timelineContentZoomedInWidth = 70 * (MAX_SECONDS_DISPLAYED + 1);
        private float timelineContentZoomedOutWidth = 70 * (MIN_SECONDS_DISPLAYED + 1) + 1;

        public const int MAX_SECONDS_DISPLAYED = 180;
        private const int MIN_SECONDS_DISPLAYED = 10;

        private bool zoomedIn = true;
        private Observable<int> timelineWindowInSeconds;
        private float timelineContentWidth;

        private List<DeathRecapUiModel.CrowdControlEvent> crowdControlEvents;
        private List<CombatAction> combatActions;
        private decimal highestIndividual;

        public void Init(
            List<DeathRecapUiModel.CrowdControlEvent> crowdControlEvents,
            List<CombatAction> combatActions,
            decimal highestIndividual
        )
        {
            this.crowdControlEvents = crowdControlEvents;
            this.combatActions = combatActions;
            this.highestIndividual = highestIndividual;
            this.timelineWindowInSeconds = new Observable<int>();

            UpdateZoom();
            InitTimeline();
            healthGraph.Init(
                combatActions,
                timelineContentWidth,
                timelineWindowInSeconds.Value,
                highestIndividual
            );
        }

        public void ToggleZoom()
        {
            zoomedIn = !zoomedIn;
            UpdateZoom();
            InitTimeline();
            healthGraph.Init(
                combatActions,
                timelineContentWidth,
                timelineWindowInSeconds.Value,
                highestIndividual
            );
        }

        private void UpdateZoom()
        {
            timelineLabels.Clear();

            if (zoomedIn)
            {
                timelineWindowInSeconds.Value = MIN_SECONDS_DISPLAYED;
                timelineContentWidth = timelineContentZoomedInWidth;
                focusButtonZoomInIcon.gameObject.SetActive(false);
                focusButtonZoomOutIcon.gameObject.SetActive(true);

                int displayedLabels = MAX_SECONDS_DISPLAYED + 1;
                for (int i = 0; i < displayedLabels; i++)
                {
                    var lbl = timelineLabels.AddItem<TimelineLabel>();
                    lbl.Init(i);
                }
            }
            else
            {
                timelineWindowInSeconds.Value = MAX_SECONDS_DISPLAYED;
                timelineContentWidth = timelineContentZoomedOutWidth;
                focusButtonZoomInIcon.gameObject.SetActive(true);
                focusButtonZoomOutIcon.gameObject.SetActive(false);

                for (int i = 0; i < (MIN_SECONDS_DISPLAYED + 1); i++)
                {
                    var lbl = timelineLabels.AddItem<TimelineLabel>();
                    lbl.Init((int)(timelineWindowInSeconds.Value * (i / (float)MIN_SECONDS_DISPLAYED)));
                }
            }

            // apply width to scroll‐view & entries
            scrollViewContent.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Horizontal,
                timelineContentWidth
            );
            timelineEntriesLayoutGroup.cellSize = new Vector2(
                timelineContentWidth,
                timelineEntriesLayoutGroup.cellSize.y
            );
        }

        private void InitTimeline()
        {
            timelineEntries.Clear();

            foreach (var cc in crowdControlEvents)
            {
                bool added = false;
                for (int i = 0; timelineEntries.TryGetItem(i, out ControlTimelineEntry entry); i++)
                {
                    if (entry.Add(cc))
                    {
                        added = true;
                        break;
                    }
                }

                if (!added)
                {
                    var newEntry = timelineEntries.AddItem<ControlTimelineEntry>();
                    newEntry.Init(
                        timelineContentZoomedOutWidth,
                        timelineContentWidth,
                        timelineWindowInSeconds
                    );
                    bool ok = newEntry.Add(cc);
                    Assert.IsTrue(ok, "New entry should always accept the event");
                }
            }
        }
    }
}