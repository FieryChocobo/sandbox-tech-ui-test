using System;
using System.Collections.Generic;
using System.Linq;
using Features.DeathRecap.Scripts.Data.Raw;
using Features.DeathRecap.Scripts.Data.UiModel;
using Features.UI;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

namespace Features.DeathRecap.Scripts
{
    public class DamageBreakdownTab : MonoBehaviour
    {
        [Serializable]
        private class ChartContainer
        {
            public GameObject Root;
            public PieChart PieChart;
            public Repeater Table;
        }

        [Header("References")] [SerializeField]
        private ChartContainer DmgSourceByType;

        [SerializeField] private ChartContainer DmgTypeBySource;
        [SerializeField] private ChartContainer DmgSkillBySource;
        [SerializeField] private ChartContainer CCSourceByType;
        [SerializeField] private ChartContainer CCTypeBySource;
        [SerializeField] private ChartContainer CCSkillBySource;

        private GameObject _lastActive;

        [SerializeField] private TMP_Dropdown groupDropdown;
        [SerializeField] private TMP_Dropdown typeDropdown;

        //I assume these colors would be stored somewhere else normally but since they aren't set anywhere in this demo I am assigning them here
        [Header("Values")]
        [SerializeField]
        [Tooltip("The color that should be used for different damage types. 0 = Physical, 1 = Magical, 2 = Healing")]
        private Color[] damageColors;

        [SerializeField]
        [Tooltip(
            "The color that should be used for different effect types. 0 = Silence, 1 = Slow, 2 = Root, 3 = Stun, 4 = Other")]
        private Color[] effectColors;

        public void Init(DeathRecapUiModel data)
        {
            InitChart(
                data.DamageByType,
                DmgSourceByType,
                key => key switch
                {
                    DamageType.Physical => damageColors[0],
                    DamageType.Healing => damageColors[2],
                    DamageType.Magical => damageColors[1],
                    _ => damageColors[0]
                },
                actor => actor.IconColor,
                (entry, segment, singleHighest) =>
                {
                    var row = DmgSourceByType.Table.AddItem<SourceByTypeRow>();
                    row.Init(entry.Key, entry.ExpandedEntries, segment, singleHighest);
                    segment.SetRow(row.GetComponent<HighlightCoupledRow>());
                }
            );
            if (_lastActive != null) _lastActive.SetActive(false);
            _lastActive = DmgSourceByType.Root;
            DmgSourceByType.Root.SetActive(true);

            InitChart(
                data.DamageBySource,
                DmgTypeBySource,
                actor => actor.IconColor,
                key => key switch
                {
                    DamageType.Physical => damageColors[0],
                    DamageType.Healing => damageColors[2],
                    DamageType.Magical => damageColors[1],
                    _ => damageColors[0]
                },
                //This is currently the only chart that uses this rowtype; this specific one always shows all 3 damage types even if the value is 0 which makes it a bit easier to compare at a glance
                //Though admittedly it's a pretty flimsy justification and probably this should be changed but that's why this is a prototype
                (entry, segment, singleHighest) =>
                {
                    var row = DmgTypeBySource.Table.AddItem<DamageTypeBySourceRow>();
                    row.Init(entry, data.HighestActorTotalDamage, data.HighestActorTotalHealing, segment);
                    segment.SetRow(row.GetComponent<HighlightCoupledRow>());
                }
            );
            DmgTypeBySource.Root.SetActive(false);

            InitChart(
                data.DamageBySkill,
                DmgSkillBySource,
                skill => skill.IconColor,
                actor => actor.IconColor,
                (entry, segment, singleHighest) =>
                {
                    var row = DmgSkillBySource.Table.AddItem<SourceByTypeRow>();
                    row.Init(entry.Key, entry.ExpandedEntries, segment, singleHighest);
                    segment.SetRow(row.GetComponent<HighlightCoupledRow>());
                }
            );
            DmgSkillBySource.Root.SetActive(false);

            InitChart(
                data.CCByType,
                CCSourceByType,
                key => key switch
                {
                    CrowdControlType.Silence => effectColors[0],
                    CrowdControlType.Slow => effectColors[1],
                    CrowdControlType.Root => effectColors[2],
                    CrowdControlType.Stun => effectColors[3],
                    CrowdControlType.Other => effectColors[4],
                    _ => effectColors[0]
                },
                key => key.IconColor,
                (entry, segment, singleHighest) =>
                {
                    var row = CCSourceByType.Table.AddItem<SourceByTypeRow>();
                    row.Init(entry.Key, entry.ExpandedEntries, segment, singleHighest);
                    segment.SetRow(row.GetComponent<HighlightCoupledRow>());
                }
            );
            CCSourceByType.Root.SetActive(false);

            InitChart(
                data.CCBySource,
                CCTypeBySource,
                key => key.IconColor,
                key => key switch
                {
                    CrowdControlType.Silence => effectColors[0],
                    CrowdControlType.Slow => effectColors[1],
                    CrowdControlType.Root => effectColors[2],
                    CrowdControlType.Stun => effectColors[3],
                    CrowdControlType.Other => effectColors[4],
                    _ => effectColors[0]
                },
                (entry, segment, singleHighest) =>
                {
                    var row = CCTypeBySource.Table.AddItem<SourceByTypeRow>();
                    row.Init(entry.Key, entry.ExpandedEntries, singleHighest, segment);
                    segment.SetRow(row.GetComponent<HighlightCoupledRow>());
                }
            );
            CCTypeBySource.Root.SetActive(false);

            InitChart(
                data.CCBySkill,
                CCSkillBySource,
                skill => skill.IconColor,
                key => key.IconColor,
                (entry, segment, singleHighest) =>
                {
                    var row = CCSkillBySource.Table.AddItem<SourceByTypeRow>();
                    row.Init(entry.Key, entry.ExpandedEntries, segment, singleHighest);
                    segment.SetRow(row.GetComponent<HighlightCoupledRow>());
                }
            );
            CCSkillBySource.Root.SetActive(false);
        }

        // We have to use some more abstract lambdas here because each chart needs different colors and table row setups.
        // Still, this avoids repeating code, if we want to change how PieCharts are generated, we now only need to do it in one place.
        private void InitChart<TParent, TChild>(
            List<DeathRecapUiModel.BreakdownEntry<TParent, TChild>> entries,
            ChartContainer chart,
            //A Lambda that returns the color for the parent
            Func<TParent, Color> parentColorFunc,
            //A Lambda that returns the color for the child
            Func<TChild, Color> childColorFunc,
            // Optional lambda to create and initialize the table row associated with a segment
            Action<DeathRecapUiModel.BreakdownEntry<TParent, TChild>, PieSegment, decimal> setupRow = null)
        {
            chart.PieChart.Init();
            chart.Table.Clear();

            var total = entries.Sum(e => e.Total);
            var startingFraction = 0f;
            var maxTotal = entries.Max(e => e.Total);

            foreach (var entry in entries)
            {
                var parentSegment = chart.PieChart.GetSegment();
                var fillFraction = (float)entry.Total / (float)total;
                var parentColor = parentColorFunc(entry.Key);

                setupRow?.Invoke(entry, parentSegment, maxTotal);

                parentSegment.Init(parentColor, startingFraction, fillFraction, chart.PieChart);

                var childStart = 0f;
                foreach (var child in entry.ExpandedEntries)
                {
                    var childSegment = chart.PieChart.GetSegment(parentSegment);
                    var childFill = (float)child.Total / (float)total;
                    var childColor = childColorFunc(child.Key);

                    childSegment.Init(childColor, childStart, childFill, chart.PieChart);
                    childStart += childFill;
                }

                startingFraction += fillFraction;
            }
        }

        //TODO: Hardcoding this is a bit ugly, ideally we would want to make this easily expandable / adjustable from editor.
        public void SwapCharts()
        {
            _lastActive.SetActive(false);
            switch (typeDropdown.value)
            {
                case 0:
                    switch (groupDropdown.value)
                    {
                        case 0:
                            _lastActive = DmgSourceByType.Root;
                            DmgSourceByType.Root.SetActive(true);
                            break;
                        case 1:
                            _lastActive = DmgTypeBySource.Root;
                            DmgTypeBySource.Root.SetActive(true);
                            break;
                        case 2:
                            _lastActive = DmgSkillBySource.Root;
                            DmgSkillBySource.Root.SetActive(true);
                            break;
                    }

                    break;
                case 1:
                    switch (groupDropdown.value)
                    {
                        case 0:
                            _lastActive = CCSourceByType.Root;
                            CCSourceByType.Root.SetActive(true);
                            break;
                        case 1:
                            _lastActive = CCTypeBySource.Root;
                            CCTypeBySource.Root.SetActive(true);
                            break;
                        case 2:
                            _lastActive = CCSkillBySource.Root;
                            CCSkillBySource.Root.SetActive(true);
                            break;
                    }

                    break;
            }
        }
    }
}