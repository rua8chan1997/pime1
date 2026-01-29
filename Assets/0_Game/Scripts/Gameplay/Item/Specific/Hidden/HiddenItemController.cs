namespace Game.Gameplay.Item.Specific.Hidden
{
    using Game.Gameplay.Item.Specific.Normal;
    using Game.Scripts.Level;

    public class HiddenItemController : NormalItemController
    {
        private HiddenItemView _view;
        private HiddenItemMechanic _hiddenItemMechanic;
        
        public HiddenItemController(ItemData data, ABaseItemMechanic mechanic, BaseItemView view) : base(data, mechanic, view)
        {
            _hiddenItemMechanic = Mechanic as HiddenItemMechanic;
            _view = ItemViewInstance as HiddenItemView;
        }

        public override void OnPlacedInContainer(IItemContainer container)
        {
            base.OnPlacedInContainer(container);
            _hiddenItemMechanic.Show();
            _view.Show();
        }
    }
}