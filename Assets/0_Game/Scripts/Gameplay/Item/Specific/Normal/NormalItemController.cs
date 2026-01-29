namespace Game.Gameplay.Item.Specific.Normal
{
    using Game.Gameplay.Item.Action;
    using Game.Scripts.Level;

    public class NormalItemController : ABaseItemController
    {
        public NormalItemController(ItemData data, ABaseItemMechanic mechanic, BaseItemView view) : base(data, mechanic, view)
        {
            _action = new GrillAction(this);
            _action.StartAction();
        }
    }
}