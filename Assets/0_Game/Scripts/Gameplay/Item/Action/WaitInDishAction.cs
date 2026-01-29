namespace Game.Gameplay.Item.Action
{
    public class WaitInDishAction : ABaseItemAction
    {
        private ABaseItemController _controller;
        
        public WaitInDishAction(ABaseItemController controller) : base(controller)
        {
            _controller = controller;
        }

        public override void StartAction()
        {
            base.StartAction();
            _controller.onItemPlaced += OnItemPlaced;
            _controller.IsActive = false;
        }

        public override void StopAction()
        {
            base.StopAction();
            _controller.onItemPlaced -= OnItemPlaced;
        }

        private void OnItemPlaced(ABaseItemController item, IItemContainer container)
        {
            item.ChangeAction(new GrillAction(_controller, true));
        }
    }
}