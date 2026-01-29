using UnityEngine;

public class HoldOnItemBase : MonoBehaviour
{
    public            RectTransform rectTransform;
    public virtual string        LoseReason { get; set; }
    public virtual bool CanHold()
    {
        return true;
    }

#if UNITY_EDITOR
    private void Reset()
    {
        this.rectTransform = GetComponent<RectTransform>(); 
    }
#endif
}
