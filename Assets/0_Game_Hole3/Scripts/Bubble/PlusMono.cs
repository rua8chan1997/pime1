using UnityEngine;

public class PlusMono : MonoBehaviour
{
    private RectTransform rectTransform;

    public RectTransform Rect
    {
        get
        {
            rectTransform ??= GetComponent<RectTransform>();
            return rectTransform;
        }
    }
    
}
