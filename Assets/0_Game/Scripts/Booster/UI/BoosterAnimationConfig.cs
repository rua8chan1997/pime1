namespace Game
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "BoosterAnimationConfig", menuName = "Game/Booster/Animation Config")]
    public class BoosterAnimationConfig : ScriptableObject
    {
        [Header("Show Animation")]
        public float showDuration = 0.3f;

        [Header("Use Animation")]
        public float useDuration = 0.9f;
        public float blinkFxDelay = 0.88f;
        public float scaleValue   = 1.5f;

        [Header("Hide Animation")]
        public float hideDuration = 0.3f;
    }
}

