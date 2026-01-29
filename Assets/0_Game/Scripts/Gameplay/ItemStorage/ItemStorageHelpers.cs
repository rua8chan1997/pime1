namespace Game.Manager.ItemStorage
{
    using System.Collections.Generic;
    using Game.Gameplay.Item;
    using Game.Scripts.Level;

    public struct ItemLocation
    {
        public string GrillBoardId;
        public int Layer;
        public int Slot;
        public ItemData ItemData;
        public ABaseItemController Controller;
    }

    public struct ItemMatch
    {
        public int ItemId;
        public List<ItemLocation> Locations;
    }
}

