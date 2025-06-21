using System;
using System.Collections.Generic;
using System.Linq;
using Features.DeathRecap.Scripts.Data.Raw;
using Features.DeathRecap.Scripts.Data.UiModel;
using Features.UI;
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

        [SerializeField] private Dropdown groupDropdown;
        [SerializeField] private Dropdown typeDropdown;

        //I assume these colors would be stored somewhere else normally but since they aren't set anywhere in this demo I am assigning them here
        [SerializeField] [Tooltip("The color that should be used for physical damage")]
        private Color physicalColor;

        [SerializeField] [Tooltip("The color that should be used for magical damage")]
        private Color magicalColor;

        [SerializeField] [Tooltip("The color that should be used for healing")]
        private Color healingColor;

        public void Init(DeathRecapUiModel data)
        {
            var totalDamage = data.DamageByType.Sum(d => d.Total);
            //Init the SourceByTypeChart
            var startingFraction = 0f;
            foreach (var damageEntry in data.DamageByType)
            {
                var segment = SourceByTypePieChart.GetSegment();
                var fillFraction = (float)damageEntry.Total / (float)totalDamage;
                Color damageColor;
                switch (damageEntry.Key)
                {
                    case DamageType.Physical:
                    default:
                        damageColor = physicalColor;
                        break;
                    case DamageType.Healing:
                        damageColor = healingColor;
                        break;
                    case DamageType.Magical:
                        damageColor = magicalColor;
                        break;
                }
                segment.Init(damageColor, startingFraction, fillFraction, SourceByTypePieChart, null, null);
                var childStartingFraction = 0f;
                foreach (var expandedEntry in damageEntry.ExpandedEntries)
                {
                    var childSegment = SourceByTypePieChart.GetSegment(segment);
                    var childFillFraction = (float)expandedEntry.Total / (float)totalDamage;
                    childSegment.Init(expandedEntry.Key.IconColor,
                        childStartingFraction, childFillFraction, SourceByTypePieChart, segment, null);
                    childStartingFraction += childFillFraction;
                }
                startingFraction += fillFraction;
            }
            
            //Init the DamageBySourceChart
            totalDamage = data.DamageBySource.Sum(d => d.Total);
            startingFraction = 0f;
            foreach (var damageEntry in data.DamageBySource)
            {
                var segment = TypeBySourcePieChart.GetSegment();
                var row = TypeBySourceTable.AddItem<TypeBySourceRow>();
                var fillFraction = (float)damageEntry.Total / (float)totalDamage;
                row.Init(damageEntry, data.HighestActorTotalDamage, data.HighestActorTotalHealing, segment);
                segment.Init(damageEntry.Key.IconColor,
                    startingFraction, fillFraction, TypeBySourcePieChart, null, row);
                var childStartingFraction = 0f;
                foreach (var expandedEntry in damageEntry.ExpandedEntries)
                {
                    var childSegment = TypeBySourcePieChart.GetSegment(segment);
                    var childFillFraction = (float)expandedEntry.Total / (float)totalDamage;
                    Color childColor;
                    switch (expandedEntry.Key)
                    {
                        case DamageType.Physical:
                        default:
                            childColor = physicalColor;
                            break;
                        case DamageType.Healing:
                            childColor = healingColor;
                            break;
                        case DamageType.Magical:
                            childColor = magicalColor;
                            break;
                    }
                    childSegment.Init(childColor,
                        childStartingFraction, childFillFraction, TypeBySourcePieChart, segment, null);
                    childStartingFraction += childFillFraction;
                }
                startingFraction += fillFraction;
            }
            TypeBySourceRoot.SetActive(false);
            
            //Init the SkillBySourceChart
            startingFraction = 0f;
            foreach (var damageEntry in data.DamageBySkill)
            {
                var segment = SkillBySourcePieChart.GetSegment();
                var fillFraction = (float)damageEntry.Total / (float)totalDamage;
                segment.Init(damageEntry.Key.IconColor,
                    startingFraction, fillFraction, SkillBySourcePieChart, null, null);
                var childStartingFraction = 0f;
                foreach (var expandedEntry in damageEntry.ExpandedEntries)
                {
                    var childSegment = SkillBySourcePieChart.GetSegment(segment);
                    var childFillFraction = (float)expandedEntry.Total / (float)totalDamage;
                    childSegment.Init(expandedEntry.Key.IconColor,
                        childStartingFraction, childFillFraction, SkillBySourcePieChart, segment, null);
                    childStartingFraction += childFillFraction;
                }
                startingFraction += fillFraction;
            }
            SkillBySourceRoot.SetActive(false);
        }
    }
}