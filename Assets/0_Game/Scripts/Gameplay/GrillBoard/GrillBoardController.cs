namespace Game.Gameplay.GrillBoard
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Falcon.Helpers.EventBus;
    using Events;
    using Mechanic;
    using Item;
    using Utilities;
    using Game.Scripts.Level;
    using UnityEngine;

    public class GrillBoardController : IItemContainer
    {
        private readonly List<ABaseItemController> _items;
        private readonly ABaseGrillMechanic _mechanic;
        private readonly ABaseGrillBoardView _view;
        private readonly GrillData _grillData;

        private bool _isInitialized;
        private Action<ABaseItemController> onItemReceived;
        private Action<ABaseItemController> onItemReleased;
        public Action<int, List<ABaseItemController>> onItemCollected;
        public Action<bool> onGrillBoardEmpty;


        public ABaseGrillBoardView       View         => _view;
        public List<ABaseItemController> Items        => _items;
        public MechanicType              Type         => _grillData.mechanicData.mechanicType;
        public string                    GrillBoardId => _mechanic.GrillBoardId;
        public Transform                 Trans        => _view.transform;

        public List<ABaseItemController> FirstLayerItems => _mechanic is ALayeredGrillMechanic layeredMechanic
            ? layeredMechanic.FirstLayerItems
            : null;
        
        public int ItemsPerLayer => _mechanic is ALayeredGrillMechanic layeredMechanic
            ? layeredMechanic.ItemsPerLayer
            : Items.Count;


        public void Active()
        {
            foreach (var item in _items)
            {
                item?.Active();
            }
        }

        public void Reset()
        {
            GrillBoardRegistry.Instance.Unregister(GrillBoardId);

            onItemReceived = null;
            onItemCollected = null;
            onItemReleased = null;
            _mechanic.onForceCheckCollectItem -= CheckToCollectItem;
            foreach (var item in _items)
            {
                item?.Dispose();
            }

            _items.Clear();
            _mechanic.Reset();

            if (_view && _view.gameObject)
            {
                _view.Reset();
                _view.transform.SetParent(null);

                try
                {
                    GameManagerLucNN.ins.Return(_view.gameObject);
                }
                catch (Exception e)
                {
                    Debug.LogWarning(
                        $"Failed to return grill view to pool: {_view.gameObject.name}. Error: {e.Message}");
                }
            }
        }

        public GrillBoardController(GrillData grillData
            , Transform rootTransform
            , bool isOnRow = true
            , Vector3 position = default)
        {
            _mechanic = GameplayFactory.CreateGrillBoardMechanic(grillData);
            _view = _mechanic.CreateView(rootTransform, isOnRow);
            _view.Container = this;
            _items = new List<ABaseItemController>(new ABaseItemController[_view.MaxSlots]);

            _mechanic.Items = _items;
            _grillData = grillData;

            if (position != default)
            {
                _view.transform.localPosition = position;
            }

            InitializeItems(grillData.listItems);
            _mechanic.onForceCheckCollectItem -= CheckToCollectItem;
            _mechanic.onForceCheckCollectItem += CheckToCollectItem;

            GrillBoardRegistry.Instance.Register(GrillBoardId, this);
        }

        private void InitializeItems(List<ItemData> itemDataList)
        {
            if (itemDataList == null) return;

            _isInitialized = true;
            _mechanic.InitializeItems(itemDataList, this);
            _isInitialized = false;
        }

        public bool ReceiveItem(ABaseItemController item, MoveData data)
            => ReceiveItemInternal(item, moveData: data);

        public bool ReceiveItem(Vector3 targetPosition, ABaseItemController item, MoveData data = default)
            => ReceiveItemInternal(item, targetPosition: targetPosition, moveData: data);

        public bool ReceiveItemAtIndex(ABaseItemController item, int index, MoveData data)
            => ReceiveItemInternal(item, targetIndex: index, moveData: data);

        public bool ReceiveItemAtIndex(ABaseItemController item, int index)
            => ReceiveItemInternal(item, targetIndex: index);

        private bool ReceiveItemInternal(
            ABaseItemController item
            , int? targetIndex = null
            , Vector3? targetPosition = null
            , MoveData? moveData = null)
        {
            if (!_mechanic.CanReceiveItem(item, this)) return false;

            var data = moveData ?? new MoveData(duration: 0);

            if (!targetIndex.HasValue && TryReturnToPreviousSlot(item, data)) return true;

            bool isPlayFx = _mechanic.IsGrillMechanic() && item.PrevContainer != this;

            return HandleSuccessfulReceive(item, onComplete =>
            {
                if (targetIndex.HasValue)
                {
                    return Mathf.Approximately(data.duration, 0)
                        ? _view.ReceiveItemAtIndex(item.ItemViewInstance, targetIndex.Value, onComplete)
                        : _view.ReceiveItemAtIndex(item.ItemViewInstance, targetIndex.Value, data, isPlayFx
                            , onComplete);
                }

                if (targetPosition.HasValue)
                {
                    return _view.ReceiveItem(targetPosition.Value, item.ItemViewInstance, data, isPlayFx, onComplete);
                }

                return Mathf.Approximately(data.duration, 0)
                    ? _view.ReceiveItem(item.ItemViewInstance, onComplete)
                    : _view.ReceiveItem(item.ItemViewInstance, data, isPlayFx, onComplete);
            });
        }

        public void CheckToCollectItem()
        {
            if (CheckCanCollectItem())
            {
                CollectItem();
            }
        }

        public bool ReleaseItem(ABaseItemController item)
        {
            if (!_mechanic.CanReleaseItem(item, this)) return false;
            var (success, index) = _view.Release(item.ItemViewInstance);
            if (success)
            {
                item.PrevSlotIndex = index;
                _items[index] = null;
                onItemReleased?.Invoke(item);
                item.onItemPlaced += OnReleasedItemPlaced;
            }
            
            return success;
        }

        public bool ReleaseItemFromLayer(ABaseItemController item, int layer)
        {
            if (_view is LayeredGrillBoardView layeredGrillBoardView)
            {
                layeredGrillBoardView.ReleaseItemInLayer(item, layer);
                return true;
            }

            return false;
        }
        
        public void ForceUpdateLayerQueue(bool isNow = false)
        {
            if (_mechanic is ALayeredGrillMechanic layeredMechanic)
            {
                layeredMechanic.ForceUpdateLayerQueue(this);

                if (_items.All(x => x == null))
                {
                    layeredMechanic.OnGrillBoardEmpty(this, isNow);
                }
            }
        }
        
        private bool TryReturnToPreviousSlot(ABaseItemController item, MoveData data)
        {
            if (!item.ForceReturnToPrevSlot) return false;
            if (item.PrevContainer != this) return false;
            if (item.PrevSlotIndex == -1) return false;
            if (_items[item.PrevSlotIndex] != null) return false;

            return ReceiveItemAtIndex(item, item.PrevSlotIndex, data);
        }

        private bool HandleSuccessfulReceive(ABaseItemController item
            , Func<Action<int>, (bool success, int index)> receiveFunc)
        {
            var (success, slotIndex) = receiveFunc(_ => FinalizeItemPlacement());

            if (success)
            {
                _items[slotIndex] = item;
                item.OnPlacedInContainer(this);
                item.ForceReturnToPrevSlot = false;
                onItemReceived?.Invoke(item);
                item.PrevContainer = this;
            }

            return success;
        }

        private void FinalizeItemPlacement()
        {
            CheckToCollectItem();

            if (!_isInitialized)
            {
                if (_mechanic is ALayeredGrillMechanic layeredMechanic && layeredMechanic.ShouldNotifyOutOfGrills)
                {
                    GameEvent<ItemPlacedInLayeredGrillSignal>.Emit(
                        GameEventConst.ITEM_PLACED_IN_LAYERED_GRILL);
                }
            }
        }

        private void CollectItem()
        {
            var firstItem = _items.FirstOrDefault(x => x != null);
            if (firstItem == null) return;
            int itemId = firstItem.ItemId;
            var itemsCopy = _items.Where(x => x != null).ToList();

            foreach (var item in _items)
            {
                if (item == null) continue;
                item.onItemCollected?.Invoke();
                item.ItemViewInstance.IsCollected = true;
            }

            onItemCollected?.Invoke(itemId, _items);

            for (int i = 0; i < _items.Count; i++)
            {
                _items[i] = null;
            }

            _view.Clear();

            //AudioManager.Instance.PlaySound(AudioManager.SoundName.Match_Item_Success);
            Debug.Log("Match_Item_Success");

            GameEvent<Match3CollectedSignal>.Emit(
                GameEventConst.MATCH3_COLLECTED,
                new Match3CollectedSignal
                {
                    ItemId = itemId, Items = itemsCopy
                });

            _mechanic.OnGrillBoardEmpty(this, false);
            onGrillBoardEmpty?.Invoke(true);
        }

        private bool CheckCanCollectItem() { return _mechanic.CheckCanCollectItem(this); }

        public bool HasAvailableSlot => _view.HasAvailableSlot();
        public bool IsInteractable => _mechanic.IsInteractable();

        public Dictionary<int, List<ABaseItemController>> GetItemByLayers()
        {
            Dictionary<int, List<ABaseItemController>> itemsByLayers = new Dictionary<int, List<ABaseItemController>>
                { { 0, _items } };
            
            if (_mechanic is ALayeredGrillMechanic && _view is LayeredGrillBoardView layeredView)
            {
                for (int i = 0; i < layeredView.WaitDishCount; i++)
                {
                    var waitDishItems = layeredView.GetWaitDishItemsBySlot(i);
                    itemsByLayers[i + 1] = waitDishItems.Values.ToList();
                }
            }

            return itemsByLayers;
        }

        private void OnReleasedItemPlaced(ABaseItemController item, IItemContainer container)
        {
            item.onItemPlaced -= OnReleasedItemPlaced;
            if (container == this) return;
            if (_items.All(x => x == null))
            {
                _mechanic.OnGrillBoardEmpty(this);
                onGrillBoardEmpty?.Invoke(false);
            }
        }
    }
}