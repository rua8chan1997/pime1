namespace Game.Effect.FloatingEffect
{
    using UnityEngine;

    public struct FloatingEffectSignal
    {
        public const string OpenEffectKey = "OpenFloatingEffect";
        
        public Vector3 position;
        public string  text;
        public Sprite  icon;
    }
}