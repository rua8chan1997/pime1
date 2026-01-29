using Falcon.Helpers.EventBus;
using Game.Events;
 

namespace Game.Manager.ItemStorage
{
    using System.Collections.Generic;
    using System.Linq;
    using MapTool.Core;
    using Scripts.Level;
    using UnityEngine;

    public class QueueItemStorageStrategy : IItemStorageStrategy
    {
        private readonly Dictionary<string, List<ItemData>>    _itemStorages = new Dictionary<string, List<ItemData>>();
        private readonly List<(ItemData data, string grillId)> _queueItems   = new List<(ItemData data, string grillId)>();
        private readonly List<ItemData>                        _dequeueItems = new List<ItemData>();
        private readonly List<ItemData>                        _peekItems    = new List<ItemData>();
        private readonly List<(ItemData data, string grillId)> _findResults  = new List<(ItemData data, string grillId)>();

        public IItemGetDynamic ItemGetDynamic { get; set; }

        private bool _isInit = true;

        public QueueItemStorageStrategy()
        {
            GameEvent<OnLevelLoadedCompleteSignal>.Register(GameEventConst.ON_LEVEL_LOADED_COMPLETE
                , OnCompleteLoadedLevel, null);
        }

        public void EnqueueItems(string grillId, List<ItemData> items)
        {
            if (_isInit || grillId.Contains("False"))
            {
                if (_itemStorages.TryGetValue(grillId, out List<ItemData> list))
                {
                    list.AddRange(items);
                }
                else
                {
                    _itemStorages.Add(grillId, new List<ItemData>(items));
                }
            }
            else
            {
                _queueItems.AddRange(items.Select(x => (x, grillId)));
            }
        }

        public List<ItemData> DequeueItems(string grillId, int count, bool isInit)
        {
            if (!isInit && grillId.Contains("True") && ItemGetDynamic != null && ItemGetDynamic.CanUseGetItemDynamic())
            {
                var items = ItemGetDynamic.GetItems(grillId, count, _queueItems.Select(x => x.data).ToList(), LogicBoardManager.Instance);
                _queueItems.RemoveAll(x => items.Contains(x.data));
                return items;
            }

            _dequeueItems.Clear();

            if (_isInit || grillId.Contains("False"))
            {
                if (_itemStorages.TryGetValue(grillId, out var lists))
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
                    for (int i = 0; i < count; i++)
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
                return _dequeueItems;
            }

            Dictionary<int, int> itemIdCounts = new Dictionary<int, int>();
            int queueAddedCount = 0;
            int queueIndex = 0;
            
            while (queueAddedCount < count && queueIndex < _queueItems.Count)
            {
                var item = _queueItems[queueIndex].data;
                if (item != null && item.itemId != -1)
                {
                    int currentCount = itemIdCounts.GetValueOrDefault(item.itemId, 0);
                    if (currentCount < 2)
                    {
                        _dequeueItems.Add(item);
                        itemIdCounts[item.itemId] = currentCount + 1;
                        _queueItems.RemoveAt(queueIndex);
                        queueAddedCount++;
                        continue;
                    }
                }
                queueIndex++;
            }
            
            while (queueAddedCount < count)
            {
                if (_queueItems.Count > 0)
                {
                    _dequeueItems.Add(_queueItems[0].data);
                    _queueItems.RemoveAt(0);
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
                queueAddedCount++;
            }
            
            return _dequeueItems;
        }

        public List<ItemData> PeekItems(string grillId, int count)
        {
            _peekItems.Clear();

            if (grillId.Contains("False"))
            {
                if (_itemStorages.TryGetValue(grillId, out var lists))
                {
                    for (int i = 0; i < count; i++)
                    {
                        _peekItems.Add(i < lists.Count ? lists[i] : null);
                    }
                }
                else
                {
                    for (int i = 0; i < count; i++)
                    {
                        _peekItems.Add(null);
                    }
                }

                return _peekItems;
            }

            //if (_queueItems.IsNullOrEmpty())
            //{
            //    if (_itemStorages.TryGetValue(grillId, out var lists))
            //    {
            //        for (int i = 0; i < count; i++)
            //        {
            //            _peekItems.Add(i < lists.Count ? lists[i] : null);
            //        }
            //    }
            //    else
            //    {
            //        for (int i = 0; i < count; i++)
            //        {
            //            _peekItems.Add(null);
            //        }
            //    }

            //    return _peekItems;
            //}

            for (int i = 0; i < count; i++)
            {
                _peekItems.Add(_queueItems.Count > i ? _queueItems[i].data : null);
            }

            return _peekItems;
        }

        public bool HasItems(string grillId, int count)
        {
            if (grillId.Contains("False"))
            {
                if (_itemStorages.TryGetValue(grillId, out var tmp1S))
                {
                    return tmp1S.Count >= count;
                }

                return false;
            }

            if (_queueItems.Count >= count)
            {
                return true;
            }

            if (_itemStorages.TryGetValue(grillId, out var tmpS))
            {
                return _queueItems.Count + tmpS.Count >= count;
            }

            return false;
        }
        public int GetTotalItemsCount() { return _queueItems.Count; }

        public void Clear()
        {
            _queueItems.Clear();
            _dequeueItems.Clear();
            _peekItems.Clear();
            _itemStorages.Clear();
            GameEvent<OnLevelLoadedCompleteSignal>.Unregister(GameEventConst.ON_LEVEL_LOADED_COMPLETE
                , OnCompleteLoadedLevel, null);
        }

        private void OnCompleteLoadedLevel(OnLevelLoadedCompleteSignal signal)
        {
            GameEvent<OnLevelLoadedCompleteSignal>.Unregister(GameEventConst.ON_LEVEL_LOADED_COMPLETE
                , OnCompleteLoadedLevel, null);
            while (_itemStorages.Count(x => x.Key.Contains("True")) > 0)
            {
                foreach (var storage in _itemStorages)
                {
                    string grillId      = storage.Key;
                    if (!grillId.Contains("True")) continue;
                    
                    int    itemPerLayer = MechanicLayerHelper.GetMaxItemsPerLayer(LogicBoardManager.Instance.FindGrillBoard(grillId).Type);
                    for (int i = 0; i < itemPerLayer && storage.Value.Count > 0; i++)
                    {
                        if (storage.Value[0].itemId != -1)
                        {
                            _queueItems.Add((storage.Value[0], grillId));
                        }

                        storage.Value.RemoveAt(0);
                    }
                }

                for (int i = _itemStorages.Count - 1; i >= 0; i--)
                {
                    var itemStorage = _itemStorages.ElementAt(i);
                    if (itemStorage.Value.Count == 0)
                    {
                        _itemStorages.Remove(itemStorage.Key);
                    }
                }
            }

            foreach (var itemStorage in _itemStorages)
            {
                itemStorage.Value.RemoveAll(x => x.itemId == -1);
            }
            
            int totalItemCount = _queueItems.Count + _itemStorages.Sum(x => x.Value.Count);
            Debug.Log($"Total item count: {totalItemCount}");
            
            _isInit = false;
        }

        public List<(ItemData data, string grillId)> FindAndDequeueItems(int itemId, int count)
        {
            _findResults.Clear();

            for (int i = _queueItems.Count - 1; i >= 0 && _findResults.Count < count; i--)
            {
                var item = _queueItems[i];
                if (item.data.itemId == itemId)
                {
                    _findResults.Add(item);
                    _queueItems.RemoveAt(i);
                }
            }

            if (_findResults.Count < count)
            {
                foreach (var listItem in _itemStorages)
                {
                    for (int i = listItem.Value.Count - 1; i >= 0; i--)
                    {
                        var item = listItem.Value[i];
                        if (item.itemId == itemId)
                        {
                            _findResults.Add((item, listItem.Key));
                            listItem.Value.RemoveAt(i);
                            if (_findResults.Count >= count) break;
                        }
                    }
                    if (_findResults.Count >= count) break;
                }
            }

            return _findResults;
        }
    }
}