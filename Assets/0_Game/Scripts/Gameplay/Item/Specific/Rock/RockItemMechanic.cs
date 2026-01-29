namespace Game.Gameplay.Item.Specific.Rock
{
    public class RockItemMechanic : ABaseItemMechanic
    {
        public override bool CanInteract()
        {
            return true;
        }

        public override bool CanCollect => false;
    }
}