using UnityEngine;

public static class BubbleInfoLoader
{
    private static BubbleRewardInfo _cachedInfo;

        public static BubbleRewardInfo Info
        {
            get
            {
                if (_cachedInfo == null)
                {
                    _cachedInfo = Resources.Load<BubbleRewardInfo>("Bubble Info/Bubble Info SO");
                    if (_cachedInfo == null)
                        Debug.LogError("[BubbleInfoLoader] Cannot find BubbleRewardInfo in Resources/Bubble/");
                }
                return _cachedInfo;
            }
        }
}
