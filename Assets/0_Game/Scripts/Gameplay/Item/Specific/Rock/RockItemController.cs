namespace Game.Gameplay.Item.Specific.Rock
{
    using Game.Gameplay.Item.Action;
    using Game.Scripts.Level;

    public class RockItemController : ABaseItemController
    {
        public RockItemController(ItemData data, ABaseItemMechanic mechanic, BaseItemView view) : base(data, mechanic, view)
        {
            _action = new GrillAction(this);
        }
    }
}