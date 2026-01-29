namespace Game
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "PreBoosterAnimationConfig", menuName = "Game/Booster/PreBooster Animation Config")]
    public class PreBoosterAnimationConfig : ScriptableObject
    {
        public float showDelay = 0.2f;
        public float backgroundFadeDuration = 0.2f;
        public float showDuration = 0.3f;
        public float itemOffsetDelay = 0.1f;
        public float hideCanvasDelay = 0.3f;
    }
}

