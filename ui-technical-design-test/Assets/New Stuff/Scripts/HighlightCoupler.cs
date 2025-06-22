using UnityEngine;

public abstract class HighlightCoupler : MonoBehaviour
{
    public HighlightCoupler coupled;

    public abstract void OnHighlight(bool enable, bool activeHighlight);
    
    public void Highlight(bool enable, bool bump)
    {
        OnHighlight(enable, bump);
        if (bump && coupled != null) coupled.Highlight(enable, false);
    }
}