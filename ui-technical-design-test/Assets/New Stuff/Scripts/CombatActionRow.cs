using System.Collections;
using System.Collections.Generic;
using Features.DeathRecap.Scripts.Data.Raw;
using Features.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombatActionRow : MonoBehaviour
{
    [Header("References")] 
    [SerializeField] private TMP_Text actorName;
    [SerializeField] private Image actorIcon;
    [SerializeField] private TMP_Text actionName;
    [SerializeField] private Image actionIcon;
    [SerializeField] private TMP_Text timeStamp;
    [SerializeField] private RectTransform bar;
    [SerializeField] private TMP_Text label;
    [Header("Values")] 
    [SerializeField] private float maxBarWidth = 96.0f;
    [SerializeField] private float barToTextDistance = 8.0f;

    public void Init(CombatAction action, decimal highestIndividual, HighlightCoupler couple)
    {
        if (couple != null)
        {
            GetComponent<HighlightCoupledRow>().coupled = couple;
        }

        actorName.text = action.Actor.Name;
        actorIcon.color = action.Actor.IconColor;

        var type = DamageType.Physical;
        if (action.Attack != null)
        {
            actionName.text = "Attack";
            actionIcon.color = Color.red;
            type = action.Attack.DamageType;
        }

        if (action.castSpell != null)
        {
            actionName.text = action.castSpell.SpellInfo.Name;
            actionIcon.color = action.castSpell.SpellInfo.IconColor;
            type = action.castSpell.DamageType;
        }

        var total = type == DamageType.Healing
            ? action.TotalHealing
            : action.TotalDamage;

        bar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, this.maxBarWidth * (float)(total / highestIndividual));
        bar.GetComponent<Image>().color = type == DamageType.Healing ? Color.green : Color.red;
        label.text = NumberFormatter.FormatDamage(total);
        var anchoredPosition = label.rectTransform.anchoredPosition;
        label.rectTransform.anchoredPosition =
            new Vector2(bar.offsetMax.x + this.barToTextDistance, anchoredPosition.y);

        timeStamp.text = action.Timestamp.ToString("HH:mm:ss");
    }
}