using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SegmentCoupledRow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public PieSegment coupledSegment;
    [SerializeField] private GameObject highlight;

    // Cache your own RectTransform
    private ScrollRect _scrollRect;
    private RectTransform _rowRect;

    private void Awake()
    {
        _scrollRect = transform.parent.parent.parent.GetComponent<ScrollRect>();
        _rowRect = GetComponent<RectTransform>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Highlight(true, true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Highlight(false, true);
    }

    public void Highlight(bool enable, bool bump)
    {
        highlight.SetActive(enable);

        if (!bump && enable)
        {
            Canvas.ForceUpdateCanvases();
            Vector2 viewportLocalPosition = _scrollRect.viewport.localPosition;
            Vector2 childLocalPosition = _rowRect.localPosition;
            Vector2 result = new Vector2(
                0,
                0 - (viewportLocalPosition.y + childLocalPosition.y)
            );
            _scrollRect.content.localPosition = result;
            //This isn't perfect, it technically causes a minor graphical error where the scrollbar jumps up too high and appears shortened if you select the first element in the list.
            //However, this fixes itself immediately if you scroll or move to a different object, so I'm not going to spend more time on it for now.
        }

        if (coupledSegment != null && bump)
            coupledSegment.Highlight(enable, false);
    }
}