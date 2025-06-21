using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Features.DeathRecap.Scripts.Data.Raw;
using Features.DeathRecap.Scripts.Data.UiModel;
using Features.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.PlayerLoop;

public class PieChart : MonoBehaviour, IPointerMoveHandler, IPointerExitHandler
{
    [SerializeField] private Repeater SegmentSources;
    [SerializeField] private RectTransform Rect;
    [SerializeField] private Canvas Canvas;
    
    //I don't love doing this here instead of in the Segment code but the IPointerEnter and Exit interfaces can't handle images with fill amounts well
    //so by doing these calculations here I only do them once and then the Segments can update their visuals by comparing to the pointerFraction
    public RectTransform Shade;
    public float pointerFraction;
    public bool pointerOver;

    public PieSegment GetSegment(PieSegment parent = null)
    {
        if (parent == null)
        {
            return SegmentSources.AddItem<PieSegment>();
        }
        else
        {
            return parent.GetChild();
        }
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        var rt = transform as RectTransform;
        if (rt == null) return;
        var cam = Canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : Canvas.worldCamera;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rt,
                eventData.position,
                cam,
                out Vector2 localPoint))
        {
            if (Vector2.Distance(Vector2.zero, localPoint) > Rect.parent.GetComponent<RectTransform>().sizeDelta.y / 2)
            {
                pointerOver = false;
            }
            else
            {
                pointerOver = true;
                var pointerVector = localPoint.normalized;
                var pointerAngle = Vector2.SignedAngle(pointerVector, Vector2.up);
                pointerFraction = ((pointerAngle) / 360) + 0.5f;
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        pointerOver = false;
        Shade.transform.SetAsFirstSibling();
    }
}