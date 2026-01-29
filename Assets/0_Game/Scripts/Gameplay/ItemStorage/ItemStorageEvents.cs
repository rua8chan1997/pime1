namespace Game.Manager.ItemStorage
{
    public struct LayerBuiltSignal
    {
        public string GrillBoardId;
        public int Layer;
        public int SlotCount;
    }
    
    public struct LayerReleasedSignal
    {
        public string GrillBoardId;
        public int Layer;
    }
    
    public struct ItemsRegisteredSignal
    {
        public string GrillBoardId;
        public int TotalItems;
        public int TotalLayers;
    }
    
    public static class ItemStorageEventConst
    {
        public const string LAYER_BUILT = "ItemStorage.LayerBuilt";
        public const string LAYER_RELEASED = "ItemStorage.LayerReleased";
        public const string ITEMS_REGISTERED = "ItemStorage.ItemsRegistered";
    }
}

