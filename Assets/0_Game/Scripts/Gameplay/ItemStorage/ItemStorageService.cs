namespace Game.Manager.ItemStorage
{
    using System.Collections.Generic;
    using System.Text;
    using Scripts.Level;
    
    public class ItemStorageService : SingletonObject<ItemStorageService>
    {
        private IItemStorageStrategy _strategy;
        private StringBuilder  _stringBuilder = new StringBuilder();
        public void InitializeWithStrategy(IItemStorageStrategy strategy, IItemGetDynamic dynamic)
        {
            _strategy = strategy; 
            _strategy.ItemGetDynamic = dynamic;
        }

        public void SetStrategy(IItemStorageStrategy strategy)
        {
            _strategy?.Clear();
            _strategy = strategy;
        }
        public void EnqueueItems(string grillId, List<ItemData> items) { _strategy.EnqueueItems(grillId, items); }

        public List<ItemData> DequeueItems(string grillId, int count, bool isInit)
        {
            var    list  = _strategy.DequeueItems(grillId, count, isInit);
            foreach (var item in list)
            {
                _stringBuilder.Append(item.itemId + ",");
            }
            return list;
        }

        public List<ItemData> PeekItems(string grillId, int count) { return _strategy.PeekItems(grillId, count); }

        public bool HasItems(string grillId, int count) { return _strategy.HasItems(grillId, count); }
        
        public List<(ItemData data, string grillId)> FindAndDequeueItems(int itemId, int count) 
        { 
            return _strategy.FindAndDequeueItems(itemId, count); 
        }

        public void Reset()
        {
            _strategy?.Clear();
            _stringBuilder.Clear();
        }

        public StringBuilder StringBuilder => _stringBuilder;
    }
}