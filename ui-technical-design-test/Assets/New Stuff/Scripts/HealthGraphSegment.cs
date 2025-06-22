using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HealthGraphSegment : HighlightCoupler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    public RectTransform rect;
    public RectTransform barRect;
    public Image barImage;
    public RectTransform lineRect;
    public GameObject highlight;
    public override void OnHighlight(bool enable, bool activeHighlight)
    {
        highlight.SetActive(enable);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Highlight(true, true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Highlight(false, true);
    }
}
