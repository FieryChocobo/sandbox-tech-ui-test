using System;
using System.Collections.Generic;
using System.Linq;
using Features.DeathRecap.Scripts.Data.Raw;
using Features.UI;
using UnityEngine;

public class HealthGraph : MonoBehaviour
{
    [Header("References")] 
    [SerializeField] private Repeater GraphSegments;
    [SerializeField] private Repeater ActionRows;
    [SerializeField] private RectTransform graphRect;

    [Header("Values")] 
    [SerializeField] private Color DamageColor;
    [SerializeField] private Color HealingColor;

    public void Init(
        List<CombatAction> combatActions,
        float timelineWidthPx,
        int timelineWindowSeconds,
        decimal highestIndividual
    )
    {
        var maxHpDelta = 0f;
        var runningTotal = 0f;
        //Damage moves the total up, healing moves it down. We hold whatever the highest number found was just in case the player was healed over the starting health (i.e. didn't start at 100%)
        foreach (var action in combatActions)
        {
            runningTotal += (float)(action.TotalDamage - action.TotalHealing);
            if (runningTotal > maxHpDelta) maxHpDelta = runningTotal;
        }

        var hpToPixel = (maxHpDelta > 0f)
            ? graphRect.rect.height / maxHpDelta
            : 1f;

        var lastY = 0f;
        var lastX = 0f;

        for (var i = 1; i < combatActions.Count; i++)
        {
            var action = combatActions[^(i + 1)];

            var segment = GraphSegments.TryGetItem(i - 1, out HealthGraphSegment existingSegment)
                ? existingSegment
                : GraphSegments.AddItem<HealthGraphSegment>();

            var row = ActionRows.TryGetItem(i - 1, out CombatActionRow existingRow)
                ? existingRow
                : ActionRows.AddItem<CombatActionRow>();

            row.Init(action, highestIndividual, segment.GetComponent<HighlightCoupler>());
            segment.coupled = row.GetComponent<HighlightCoupler>();

            var rawHpChange = (float)(action.TotalDamage - action.TotalHealing);
            var hpChangePx = rawHpChange * hpToPixel;
            var newY = lastY + hpChangePx;
            segment.rect.anchoredPosition = new Vector2(lastX, newY);

            if (i < combatActions.Count - 1)
            {
                var prevAction = combatActions[^(i + 2)];
                var deltaSecs = Math.Abs((action.Timestamp - prevAction.Timestamp).TotalSeconds);
                var widthPx = Mathf.Clamp01((float)(deltaSecs / timelineWindowSeconds)) * timelineWidthPx;
                segment.lineRect.sizeDelta = new Vector2(widthPx, segment.lineRect.sizeDelta.y);
                lastX -= widthPx;
            }

            segment.barRect.sizeDelta = new Vector2(
                segment.barRect.sizeDelta.x,
                Mathf.Abs(hpChangePx)
            );
            segment.barImage.color = rawHpChange < 0f ? HealingColor : DamageColor;
            segment.barRect.localEulerAngles = new Vector3(
                0, 0,
                rawHpChange < 0f ? 180f : 0f
            );

            lastY = newY;
        }
    }
}