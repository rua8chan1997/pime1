namespace Game.Gameplay.Item.Specific.Frozen
{
    public class FrozenItemMechanic : ABaseItemMechanic
    {
        private bool _isMelted;
        
        public override bool CanInteract()
        {
            return _isMelted;
        }

        public override bool CanCollect => _isMelted;

        public void Melt()
        {
            _isMelted = true;
        }

        public override void Reset()
        {
            base.Reset();
            _isMelted = false;
        }
    }
}