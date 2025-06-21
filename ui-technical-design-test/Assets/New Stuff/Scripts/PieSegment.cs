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
    private readonly List<GameObject> _childSegments = new List<GameObject>();
    private SegmentCoupledRow _coupledRow;

    public PieSegment GetChild()
    {
        var child = SegmentSources.AddItem<PieSegment>();
        _childSegments.Add(child.gameObject);
        child.gameObject.SetActive(false);
        return child;
    }

    private void Update()
    {
        if (_parentPie == null) return;
        if (!_parentPie.pointerOver)
        {
            if (!_hovered) return;
            _hovered = false;
            OnHoverExit();
            return;
        }

        var isOver = _parentPie.pointerFraction > _startingFraction &&
                     _parentPie.pointerFraction < _startingFraction + _fillFraction;
        if (isOver && !_hovered)
        {
            _hovered = true;
            OnHoverEnter();
        }
        else if (!isOver && _hovered)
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
            //Relying on the childIndex to do sorting is a bit messy in the inspector at runtime but avoids extra drawcalls by using nested canvases
            _parentPie.Shade.transform.SetAsLastSibling();
            transform.SetAsLastSibling();
        } else
        {
            //This is a little ugly, but basically we have to remember to move the shade away if we are unselecting this segment specifically because we stopped hovering over its connected list entry
            //Otherwise this is done in the PieChart
            if (!bump) _parentPie.Shade.transform.SetAsFirstSibling();
        }
        
        foreach (var child in _childSegments)
        {
            child.SetActive(enable);
        }

        if (!bump || _coupledRow == null) return;
        _coupledRow.Highlight(enable, false);
    }

    public void Init(Color color, float startingFraction, float fillFraction,
        PieChart chart, PieSegment parentSegment, SegmentCoupledRow coupledRow)
    {
        _parentPie = chart;
        _startingFraction = startingFraction;
        _fillFraction = fillFraction;
        _coupledRow = coupledRow;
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