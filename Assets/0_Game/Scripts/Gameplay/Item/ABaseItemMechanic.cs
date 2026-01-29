namespace Game.Gameplay.Item
{
    public abstract class ABaseItemMechanic
    {
        public abstract bool CanInteract();
        public virtual  bool CanCollect { get; set; } = true;
        public virtual  void Reset()    { }
    }
}