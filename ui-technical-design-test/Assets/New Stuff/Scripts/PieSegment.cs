using System;
using System.Collections.Generic;
using Features.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PieSegment : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private Image Visual;

    [SerializeField] private RectTransform Rect;
    [SerializeField] private RectTransform EndLineRoot;
    [SerializeField] private Repeater SegmentSources;

    [Header("Values")] [SerializeField] [Tooltip("How much the segment should shrink if it is a child")]
    private int hoverInset;

    private float _startingFraction;
    private float _fillFraction;
    private bool _hovered;
    private PieChart _parentPie;
    private Transform _shade;
    private readonly List<GameObject> _childSegments = new List<GameObject>();
    private SegmentCoupledRow _coupledRow;

    public PieSegment GetChild()
    {
        var child = SegmentSources.AddItem<PieSegment>();
        _childSegments.Add(child.gameObject);
        child.gameObject.SetActive(false);
        return child;
    }

    public void SetRow(SegmentCoupledRow row)
    {
        _coupledRow = row;
    }

    public void InitSubscriptions(PieChart parentPie)
    {
        _parentPie = parentPie;

        _parentPie.PointerFraction.Subscribe(this, OnPointerFractionChanged);
        _parentPie.PointerOver.Subscribe(this, OnPointerOverChanged);
    }

    private void OnPointerOverChanged(bool isOver)
    {
        if (!isOver && _hovered)
        {
            _hovered = false;
            OnHoverExit();
        }
        else
        {
            UpdateHover(_parentPie.PointerFraction, isOver);
        }
    }

    private void OnPointerFractionChanged(float newFraction)
    {
        UpdateHover(newFraction, _parentPie.PointerOver);
    }

    private void UpdateHover(float fraction, bool isOver)
    {
        if (!isOver)
            return;

        var isHoverNow = fraction > _startingFraction &&
                         fraction < _startingFraction + _fillFraction;

        if (isHoverNow && !_hovered)
        {
            _hovered = true;
            OnHoverEnter();
        }
        else if (!isHoverNow && _hovered)
        {
            _hovered = false;
            OnHoverExit();
        }
    }

    protected virtual void OnHoverEnter()
    {
        Highlight(true, true);
    }

    protected virtual void OnHoverExit()
    {
        Highlight(false, true);
    }

    public void Highlight(bool enable, bool bump)
    {
        if (_childSegments.Count == 0) return;
        if (enable)
        {
            //Relying on the childIndex to do sorting is a bit messy in the inspector at runtime but avoids extra drawcalls by using nested canvases to override sorting layers
            //TODO: Also super not a fan of each of the Segments separately controlling this, I really should make the PieChart sort stuff and have the Segments simply "say" when they want to be above the Shade
            _shade.transform.SetAsLastSibling();
            transform.SetAsLastSibling();
        } else
        {
            //TODO: This is quite ugly, but basically we have to remember to move the shade away if we are unselecting this segment specifically because we stopped hovering over its connected list entry
            //Otherwise this is done in the PieChart
            if (!bump) _shade.transform.SetAsFirstSibling();
        }
        
        foreach (var child in _childSegments)
        {
            child.SetActive(enable);
        }

        if (!bump || _coupledRow == null) return;
        _coupledRow.Highlight(enable, false);
    }

    public void Init(Color color, float startingFraction, float fillFraction,
        PieChart chart, PieSegment parentSegment)
    {
        _parentPie = chart;
        InitSubscriptions(_parentPie);
        _startingFraction = startingFraction;
        _fillFraction = fillFraction;
        _shade = chart.shade;
        Visual.fillAmount = fillFraction;
        Visual.color = color;
        Rect.localEulerAngles = new Vector3(0, 0, -360 * startingFraction);
        EndLineRoot.localEulerAngles = new Vector3(0, 0, -360 * fillFraction);
        if (parentSegment)
        {
            Canvas.ForceUpdateCanvases();
            var newSize = Rect.parent.GetComponent<RectTransform>().rect.x - hoverInset;
            Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, newSize);
            Rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, newSize);
        }
    }
}