using Falcon.Modules.UI.Reward.Runtime;
using UnityEngine;

public class RewardUI : UIRewardEntryItem
{
    public RectTransform Rect
    {
        get
        {
            if (rectTransform == null)
                rectTransform = GetComponent<RectTransform>();
            return rectTransform;
        }
        set
        {
            if (rectTransform == null)
                rectTransform = GetComponent<RectTransform>();
            rectTransform = value;
        }
    }

    [SerializeField] private RectTransform rectTransform;


}