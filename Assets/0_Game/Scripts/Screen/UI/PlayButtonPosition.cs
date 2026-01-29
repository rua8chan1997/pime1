using UnityEngine;

public class PlayButtonPosition : MonoBehaviour
{
    [SerializeField] private RectTransform topRect, bottomRect;

    void Start() { SetPosition(); }
    private void SetPosition()
    {
        if (topRect.localPosition.y > bottomRect.localPosition.y)
            this.transform.localPosition = (topRect.localPosition + bottomRect.localPosition) / 2;
        else
            this.transform.localPosition = bottomRect.localPosition;
    }
}