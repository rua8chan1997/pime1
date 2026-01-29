namespace Game.Gameplay.Utilities
{
    using DG.Tweening;

    public struct MoveData
    {
        public float delay;
        public Ease  curve;
        public float duration;
        public float scale;
    
        public MoveData(float delay = 0, Ease curve = Ease.OutCubic, float duration = 0.2f, float scale = 1f)
        {
            this.delay = delay;
            this.curve = curve;
            this.duration = duration;
            this.scale = scale;
        }
    }
}