namespace Game.Manager.ItemStorage
{
    using System.Collections.Generic;
    using Game.Scripts.Level;

    public interface IItemStorageStrategy
    {
        void           EnqueueItems(string grillId, List<ItemData> items);
        List<ItemData> DequeueItems(string grillId, int count, bool isInit);
        List<ItemData> PeekItems(string grillId, int count);
        bool           HasItems(string grillId, int count);
        int            GetTotalItemsCount();
        List<(ItemData data, string grillId)> FindAndDequeueItems(int itemId, int count);
        void           Clear();
        
        public IItemGetDynamic ItemGetDynamic { get; set; }
    }
}