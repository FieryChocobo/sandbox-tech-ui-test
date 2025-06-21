using System;
using System.Collections.Generic;
using System.Linq;
using Features.DeathRecap.Scripts.Data.Raw;
using Features.DeathRecap.Scripts.Data.UiModel;
using Features.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Features.DeathRecap.Scripts
{
    public class DamageBreakdownTab : MonoBehaviour
    {
        [SerializeField] private GameObject SourceByTypeRoot;
        [SerializeField] private PieChart SourceByTypePieChart;
        [SerializeField] private Repeater SourceByTypeTable;
        [SerializeField] private GameObject TypeBySourceRoot;
        [SerializeField] private PieChart TypeBySourcePieChart;
        [SerializeField] private Repeater TypeBySourceTable;
        [SerializeField] private GameObject SkillBySourceRoot;
        [SerializeField] private PieChart SkillBySourcePieChart;
        [SerializeField] private Repeater SkillBySourceTable;

        private GameObject _lastActive;

        [SerializeField] private TMP_Dropdown groupDropdown;
        [SerializeField] private TMP_Dropdown typeDropdown;

        //I assume these colors would be stored somewhere else normally but since they aren't set anywhere in this demo I am assigning them here
        [SerializeField] [Tooltip("The color that should be used for physical damage")]
        private Color physicalColor;

        [SerializeField] [Tooltip("The color that should be used for magical damage")]
        private Color magicalColor;

        [SerializeField] [Tooltip("The color that should be used for healing")]
        private Color healingColor;

        public void Init(DeathRecapUiModel data)
        {
            InitChart(
                data.DamageByType,
                SourceByTypePieChart,
                key => key switch
                {
                    DamageType.Physical => physicalColor,
                    DamageType.Healing => healingColor,
                    DamageType.Magical => magicalColor,
                    _ => physicalColor
                },
                actor => actor.IconColor,
                (entry, segment, singleHighest) =>
                {
                    var row = SourceByTypeTable.AddItem<SourceByTypeRow>();
                    row.Init(entry.Key, entry.ExpandedEntries, segment, singleHighest);
                    segment.SetRow(row);
                }
            );
            _lastActive = SourceByTypeRoot;

            InitChart(
                data.DamageBySource,
                TypeBySourcePieChart,
                actor => actor.IconColor,
                key => key switch
                {
                    DamageType.Physical => physicalColor,
                    DamageType.Healing => healingColor,
                    DamageType.Magical => magicalColor,
                    _ => physicalColor
                },
                (entry, segment, singleHighest) =>
                {
                    var row = TypeBySourceTable.AddItem<TypeBySourceRow>();
                    row.Init(entry, data.HighestActorTotalDamage, data.HighestActorTotalHealing, segment);
                    segment.SetRow(row);
                }
            );
            TypeBySourceRoot.SetActive(false);

            InitChart(
                data.DamageBySkill,
                SkillBySourcePieChart,
                skill => skill.IconColor,
                actor => actor.IconColor,
                (entry, segment, singleHighest) =>
                {
                    var row = SkillBySourceTable.AddItem<SourceByTypeRow>();
                    row.Init(entry.Key, entry.ExpandedEntries, segment, singleHighest);
                    segment.SetRow(row);
                }
            );
            SkillBySourceRoot.SetActive(false);
        }

        // We have to use some more abstract lambdas here because each chart needs different colors and table row setups.
        // Still, this avoids repeating code, if we want to change how PieCharts are generated, we now only need to do it in one place.
        private void InitChart<TParent, TChild>(
            List<DeathRecapUiModel.DamageEntry<TParent, TChild>> entries,
            PieChart chart,
            //A Lambda that returns the color for the parent
            Func<TParent, Color> parentColorFunc,
            //A Lambda that returns the color for the child
            Func<TChild, Color> childColorFunc,
            // Optional lambda to create and initialize the table row associated with a segment
            Action<DeathRecapUiModel.DamageEntry<TParent, TChild>, PieSegment, decimal> setupRow = null)
        {
            var total = entries.Sum(e => e.Total);
            var startingFraction = 0f;
            var maxTotal = entries.Max(e => e.Total);

            foreach (var entry in entries)
            {
                var parentSegment = chart.GetSegment();
                var fillFraction = (float)entry.Total / (float)total;
                var parentColor = parentColorFunc(entry.Key);

                setupRow?.Invoke(entry, parentSegment, maxTotal);

                parentSegment.Init(parentColor, startingFraction, fillFraction, chart, null);

                var childStart = 0f;
                foreach (var child in entry.ExpandedEntries)
                {
                    var childSegment = chart.GetSegment(parentSegment);
                    var childFill = (float)child.Total / (float)total;
                    var childColor = childColorFunc(child.Key);

                    childSegment.Init(childColor, childStart, childFill, chart, parentSegment);
                    childStart += childFill;
                }

                startingFraction += fillFraction;
            }
        }

        public void SwapCharts()
        {
            _lastActive.SetActive(false);
            switch (typeDropdown.value)
            {
                case 0:
                    switch (groupDropdown.value)
                    {
                        case 0:
                            _lastActive = SourceByTypeRoot;
                            SourceByTypeRoot.SetActive(true);
                            break;
                        case 1:
                            _lastActive = TypeBySourceRoot;
                            TypeBySourceRoot.SetActive(true);
                            break;
                        case 2:
                            _lastActive = SkillBySourceRoot;
                            SkillBySourceRoot.SetActive(true);
                            break;
                    }

                    break;
            }
        }
    }
}