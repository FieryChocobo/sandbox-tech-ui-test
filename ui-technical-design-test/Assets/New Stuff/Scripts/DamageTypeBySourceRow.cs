using System.Collections;
using System.Collections.Generic;
using Features.DeathRecap.Scripts.Data.Raw;
using Features.DeathRecap.Scripts.Data.UiModel;
using Features.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DamageTypeBySourceRow : MonoBehaviour
{
    [SerializeField] private Image avatar;
    [SerializeField] private TMP_Text nameLabel;
    [SerializeField] private float maxBarWidth = 96.0f;
    [SerializeField] private float barToTextDistance = 8.0f;
    [SerializeField] private RectTransform totalBar;
    [SerializeField] private TMP_Text totalLabel;
    [SerializeField] private RectTransform physicalBar;
    [SerializeField] private TMP_Text physicalLabel;
    [SerializeField] private RectTransform magicalBar;
    [SerializeField] private TMP_Text magicalLabel;
    [SerializeField] private RectTransform healingBar;
    [SerializeField] private TMP_Text healingLabel;

    public void Init(DeathRecapUiModel.BreakdownEntry<Actor, DamageType> data, decimal highestActorDamage,
        decimal highestActorHealing, PieSegment coupled)
    {
        if (coupled != null)
        {
            GetComponent<HighlightCoupledRow>().coupled = coupled;
        }
        avatar.color = data.Key.IconColor;
        nameLabel.text = data.Key.Name;
        totalBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
            this.maxBarWidth * (float)(data.Total / highestActorDamage));
        this.totalLabel.text = NumberFormatter.FormatDamage(data.Total);
        var anchoredPosition = this.totalLabel.rectTransform.anchoredPosition;
        this.totalLabel.rectTransform.anchoredPosition =
            new Vector2(this.totalBar.offsetMax.x + this.barToTextDistance, anchoredPosition.y);
        
        foreach (var entry in data.ExpandedEntries)
        {
            switch (entry.Key)
            {
                case DamageType.Physical:
                    physicalBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                        this.maxBarWidth * (float)(entry.Total / highestActorDamage));
                    this.physicalLabel.text = NumberFormatter.FormatDamage(entry.Total);
                    anchoredPosition = this.physicalLabel.rectTransform.anchoredPosition;
                    this.physicalLabel.rectTransform.anchoredPosition =
                        new Vector2(this.physicalBar.offsetMax.x + this.barToTextDistance, anchoredPosition.y);
                    break;
                case DamageType.Magical:
                    magicalBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                        this.maxBarWidth * (float)(entry.Total / highestActorDamage));
                    this.magicalLabel.text = NumberFormatter.FormatDamage(entry.Total);
                    anchoredPosition = this.magicalLabel.rectTransform.anchoredPosition;
                    this.magicalLabel.rectTransform.anchoredPosition =
                        new Vector2(this.magicalBar.offsetMax.x + this.barToTextDistance, anchoredPosition.y);
                    break;
                case DamageType.Healing:
                    healingBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                        this.maxBarWidth * (float)(entry.Total / highestActorHealing));
                    this.healingLabel.text = NumberFormatter.FormatDamage(entry.Total);
                    anchoredPosition = this.healingLabel.rectTransform.anchoredPosition;
                    this.healingLabel.rectTransform.anchoredPosition =
                        new Vector2(this.healingBar.offsetMax.x + this.barToTextDistance, anchoredPosition.y);
                    break;
            }
        }
    }
}