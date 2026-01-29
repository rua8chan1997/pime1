namespace Game.Gameplay.Item.Action
{
    using Game.Gameplay.Base;

    public class ABaseItemAction : ABaseAction
    {
        private readonly ABaseItemController _controller;
        
        public ABaseItemAction(ABaseItemController controller) : base(controller)
        {
            _controller = GetController<ABaseItemController>();
        }
    }
}