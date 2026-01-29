namespace Game.Manager.ItemStorage
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Scripts.Level;

    public class DictionaryItemStorageStrategy : IItemStorageStrategy
    {
        private readonly Dictionary<string, List<ItemData>> _storage = new Dictionary<string, List<ItemData>>();
        private readonly List<ItemData> _dequeueItems = new List<ItemData>();
        private readonly List<ItemData> _peekItems = new List<ItemData>();

        public IItemGetDynamic ItemGetDynamic { get; set; }
        
        public void EnqueueItems(string grillId, List<ItemData> items)
        {
            if (_storage.TryGetValue(grillId, out List<ItemData> list))
            {
                list.AddRange(items);
            }
            else
            {
                _storage.Add(grillId, new List<ItemData>(items));
            }
        }

        public List<ItemData> DequeueItems(string grillId, int count, bool isInit)
        {
            if (!isInit && ItemGetDynamic != null && ItemGetDynamic.CanUseGetItemDynamic())
            {
                return ItemGetDynamic.GetItems(grillId, count, _storage.SelectMany(x => x.Value).ToList(), LogicBoardManager.Instance);
            }
            
            _dequeueItems.Clear();
            if (_storage.TryGetValue(grillId, out var lists))
            {
                for (int i = 0; i < count; i++)
                {
                    if (lists.Count > 0)
                    {
                        _dequeueItems.Add(lists[0]);
                        lists.RemoveAt(0);
                    }
                    else
                    {
                        _dequeueItems.Add(new ItemData()
                        {
                            itemId = -1, mechanicData = new MechanicData()
                            {
                                mechanicType = MechanicType.Normal,
                            }
                        });
                    }
                }
            }
            else
            {
                throw new Exception("No grill found with id: " + grillId);
            }

            return _dequeueItems;
        }

        public List<ItemData> PeekItems(string grillId, int count)
        {
            _peekItems.Clear();
            if (_storage.TryGetValue(grillId, out var lists))
            {
                for (int i = 0; i < count; i++)
                {
                    _peekItems.Add(i < lists.Count ? lists[i] : null);
                }
            }
            else
            {
                throw new Exception("No grill found with id: " + grillId);
            }

            return _peekItems;
        }

        public bool HasItems(string grillId, int count)
        {
            if (_storage.TryGetValue(grillId, out var lists))
            {
                return lists.Count >= count;
            }

            return false;
        }

        public int GetTotalItemsCount() { return _storage.SelectMany(x => x.Value).Count(); }

        public List<(ItemData data, string grillId)> FindAndDequeueItems(int itemId, int count)
        {
            var results = new List<(ItemData, string)>();
            
            foreach (var storage in _storage)
            {
                if (results.Count >= count) break;
                
                string grillId = storage.Key;
                var items = storage.Value;
                
                for (int i = items.Count - 1; i >= 0 && results.Count < count; i--)
                {
                    if (items[i].itemId == itemId)
                    {
                        results.Add((items[i], grillId));
                        items.RemoveAt(i);
                    }
                }
            }
            
            return results;
        }

        public void Clear()
        {
            _storage.Clear();
            _dequeueItems.Clear();
            _peekItems.Clear();
        }
    }
}