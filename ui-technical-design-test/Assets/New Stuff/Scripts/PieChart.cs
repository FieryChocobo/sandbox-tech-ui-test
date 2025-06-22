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
using UnityEngine.Serialization;

public class PieChart : MonoBehaviour, IPointerMoveHandler, IPointerExitHandler
{
    [Header("References")] 
    [FormerlySerializedAs("SegmentSources")] [SerializeField] private Repeater Segments;
    [SerializeField] private RectTransform Rect;
    [SerializeField] private Canvas Canvas;
    [SerializeField] private RectTransform Shade;
    public Transform shade => Shade;
    
    public Observable<float> PointerFraction { get; private set; } = new Observable<float>();
    public Observable<bool> PointerOver { get; private set; } = new Observable<bool>();

    public void Init()
    {
        Segments.Clear();
    }

    public PieSegment GetSegment(PieSegment parent = null)
    {
        if (parent == null)
        {
            return Segments.AddItem<PieSegment>();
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
                PointerOver.Value = false;
            }
            else
            {
                PointerOver.Value = true;
                var pointerVector = localPoint.normalized;
                var pointerAngle = Vector2.SignedAngle(pointerVector, Vector2.up);
                PointerFraction.Value = ((pointerAngle) / 360) + 0.5f;
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        PointerOver.Value = false;
        Shade.transform.SetAsFirstSibling();
    }
}