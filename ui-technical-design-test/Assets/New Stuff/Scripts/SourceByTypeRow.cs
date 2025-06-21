using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Features.DeathRecap.Scripts.Data.Raw;
using Features.DeathRecap.Scripts.Data.UiModel;
using Features.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SourceByTypeRow : SegmentCoupledRow
{
    [SerializeField] private Image avatar;
    [SerializeField] private TMP_Text name;
    [SerializeField] private RectTransform bar;
    [SerializeField] private TMP_Text label;
    [SerializeField] private GameObject physicalAvatar;
    [SerializeField] private GameObject magicalAvatar;
    [SerializeField] private GameObject healingAvatar;
    [SerializeField] private Repeater sourceColumns;
    [SerializeField] private float maxBarWidth = 96.0f;
    [SerializeField] private float barToTextDistance = 8.0f;

    public void Init(DamageType type, List<DeathRecapUiModel.ExpandedEntry<Actor>> actors, PieSegment coupled,
        decimal highest)
    {
        coupledSegment = coupled;
        var total = actors.Sum(a => a.Total);
        switch (type)
        {
            case DamageType.Physical:
                physicalAvatar.SetActive(true);
                name.text = "Physical";
                break;
            case DamageType.Magical:
                magicalAvatar.SetActive(true);
                name.text = "Magical";
                break;
            case DamageType.Healing:
                healingAvatar.SetActive(true);
                name.text = "Healing";
                break;
        }

        bar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
            this.maxBarWidth * (float)(total / highest));
        label.text = NumberFormatter.FormatDamage(total);
        var anchoredPosition = label.rectTransform.anchoredPosition;
        label.rectTransform.anchoredPosition =
            new Vector2(bar.offsetMax.x + this.barToTextDistance, anchoredPosition.y);

        var highestActorDamage = actors.Max(a => a.Total);
        foreach (var entry in actors)
        {
            var newColumn = sourceColumns.AddItem<SourceColumn>();
            newColumn.Name.text = entry.Key.Name;
            newColumn.Avatar.color = entry.Key.IconColor;
            newColumn.Bar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                this.maxBarWidth * (float)(entry.Total / highestActorDamage));
            newColumn.Label.text = NumberFormatter.FormatDamage(entry.Total);
            anchoredPosition = newColumn.Label.rectTransform.anchoredPosition;
            newColumn.Label.rectTransform.anchoredPosition =
                new Vector2(newColumn.Bar.offsetMax.x + this.barToTextDistance, anchoredPosition.y);
        }
    }

    public void Init(CrowdControlType type, List<DeathRecapUiModel.ExpandedEntry<Actor>> actors, PieSegment coupled,
        decimal highest)
    {
        coupledSegment = coupled;
        var total = actors.Sum(a => a.Total);
        switch (type)
        {
            case CrowdControlType.Other:
                name.text = "Other";
                break;
            case CrowdControlType.Root:
                name.text = "Root";
                break;
            case CrowdControlType.Silence:
                name.text = "Silence";
                break;
            case CrowdControlType.Slow:
                name.text = "Slow";
                break;
            case CrowdControlType.Stun:
                name.text = "Stun";
                break;
        }

        bar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
            this.maxBarWidth * (float)(total / highest));
        label.text = String.Format("{0:0.##}s", total);
        var anchoredPosition = label.rectTransform.anchoredPosition;
        label.rectTransform.anchoredPosition =
            new Vector2(bar.offsetMax.x + this.barToTextDistance, anchoredPosition.y);

        var highestActorDamage = actors.Max(a => a.Total);
        foreach (var entry in actors)
        {
            var newColumn = sourceColumns.AddItem<SourceColumn>();
            newColumn.Name.text = entry.Key.Name;
            newColumn.Avatar.color = entry.Key.IconColor;
            newColumn.Bar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                this.maxBarWidth * (float)(entry.Total / highestActorDamage));
            newColumn.Label.text = String.Format("{0:0.##}s", entry.Total);
            anchoredPosition = newColumn.Label.rectTransform.anchoredPosition;
            newColumn.Label.rectTransform.anchoredPosition =
                new Vector2(newColumn.Bar.offsetMax.x + this.barToTextDistance, anchoredPosition.y);
        }
    }

    public void Init(SpellInfo spell, List<DeathRecapUiModel.ExpandedEntry<Actor>> actors, PieSegment coupled,
        decimal highest)
    {
        coupledSegment = coupled;
        avatar.color = spell.IconColor;
        name.text = spell.Name;
        var total = actors.Sum(a => a.Total);
        bar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
            this.maxBarWidth * (float)(total / highest));
        label.text = NumberFormatter.FormatDamage(total);
        var anchoredPosition = label.rectTransform.anchoredPosition;
        label.rectTransform.anchoredPosition =
            new Vector2(bar.offsetMax.x + this.barToTextDistance, anchoredPosition.y);

        var highestActorDamage = actors.Max(a => a.Total);
        foreach (var entry in actors)
        {
            var newColumn = sourceColumns.AddItem<SourceColumn>();
            newColumn.Name.text = entry.Key.Name;
            newColumn.Avatar.color = entry.Key.IconColor;
            newColumn.Bar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                this.maxBarWidth * (float)(entry.Total / highestActorDamage));
            newColumn.Label.text = NumberFormatter.FormatDamage(entry.Total);
            anchoredPosition = newColumn.Label.rectTransform.anchoredPosition;
            newColumn.Label.rectTransform.anchoredPosition =
                new Vector2(newColumn.Bar.offsetMax.x + this.barToTextDistance, anchoredPosition.y);
        }
    }
    
    public void Init(Actor source, List<DeathRecapUiModel.ExpandedEntry<CrowdControlType>> entries, decimal highest, PieSegment coupled)
    {
        coupledSegment = coupled;
        avatar.color = source.IconColor;
        name.text = source.Name;
        var total = entries.Sum(a => a.Total);
        bar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
            this.maxBarWidth * (float)(total / highest));
        label.text = NumberFormatter.FormatDamage(total);
        var anchoredPosition = label.rectTransform.anchoredPosition;
        label.rectTransform.anchoredPosition =
            new Vector2(bar.offsetMax.x + this.barToTextDistance, anchoredPosition.y);

        var highestActorDamage = entries.Max(a => a.Total);
        foreach (var entry in entries)
        {
            var newColumn = sourceColumns.AddItem<SourceColumn>();
            newColumn.Name.text = entry.Key.ToString();
            newColumn.Bar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                this.maxBarWidth * (float)(entry.Total / highestActorDamage));
            newColumn.Label.text = NumberFormatter.FormatDamage(entry.Total);
            anchoredPosition = newColumn.Label.rectTransform.anchoredPosition;
            newColumn.Label.rectTransform.anchoredPosition =
                new Vector2(newColumn.Bar.offsetMax.x + this.barToTextDistance, anchoredPosition.y);
        }
    }
}