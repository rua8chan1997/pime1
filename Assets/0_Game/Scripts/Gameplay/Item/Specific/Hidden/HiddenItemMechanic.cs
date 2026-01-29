namespace Game.Gameplay.Item.Specific.Hidden
{
    public sealed class HiddenItemMechanic : NormalItemMechanic
    {
        private bool _isShowed;

        public override bool CanInteract() { return _isShowed; }

        public void Show()
        {
            _isShowed  = true;
            CanCollect = true;
        }

        public override void Reset()
        {
            base.Reset();
            _isShowed  = false;
            CanCollect = false;
        }

        public override bool CanCollect { get; set; } = false;
    }
}