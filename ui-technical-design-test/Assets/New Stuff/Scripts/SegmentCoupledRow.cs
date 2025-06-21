using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SegmentCoupledRow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public PieSegment coupledSegment;
    [SerializeField] private GameObject highlight;
    private ScrollRect _scrollRect;
    private RectTransform _rowRect;

    //TODO: Very unhappy with this way of grabbing the references, but since these are prefabs I can't bind them ahead of time. Would need to store these references somewhere and bind them on Instantiate.
    private void Awake()
    {
        //Like this breaks the moment someone adds one intermediary parent, really not safe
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
            //TODO: This is an expensive call but as far as I can see necessary to make the snapping work. I would look at redoing this code and trying to remove it, though we aren't calling this _that_ frequently
            Canvas.ForceUpdateCanvases();
            //TODO: This method for snapping a ScrollView to a certain item isn't perfect, it technically causes a minor graphical error where the scrollbar jumps up too high and appears shortened if you select the first element in the list.
            //However, this fixes itself immediately if you scroll or move to a different object, so I'm not going to spend more time on it for now.
            Vector2 viewportLocalPosition = _scrollRect.viewport.localPosition;
            Vector2 childLocalPosition = _rowRect.localPosition;
            Vector2 result = new Vector2(
                0,
                0 - (viewportLocalPosition.y + childLocalPosition.y)
            );
            _scrollRect.content.localPosition = result;
        }

        if (coupledSegment != null && bump)
            coupledSegment.Highlight(enable, false);
    }
}