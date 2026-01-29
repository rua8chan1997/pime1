namespace Game.Gameplay.Item
{
    using Falcon.Helpers.EventBus;
    using Game.Events;
    using Game.Gameplay.Base;
    using Game.Gameplay.Item.Action;
    using Game.Gameplay.Manager;
    using Game.Scripts.Level;
    using Game.Manager;
    using UnityEngine;
    using UnityEngine.EventSystems;

    public class ABaseItemController : ABaseController, IBlockable
    {
        private readonly ItemData _data;

        private BaseItemView _itemViewInstance;

        public  ItemData                                           Data                  => _data;
        public  int                                                ItemId                => _data.itemId;
        public  BaseItemView                                       ItemViewInstance      => _itemViewInstance;
        public  ABaseItemMechanic                                  Mechanic              { get; }
        public  IItemContainer                                     Container             { get; set; }
        public  IItemContainer                                     PrevContainer         { get; set; }
        public  int                                                PrevSlotIndex         { get; set; } = -1;
        public  bool                                               ForceReturnToPrevSlot { get; set; }
        public  System.Action<ABaseItemController, IItemContainer> onItemPlaced;
        public  System.Action                                      onItemCollected;
        private bool                                               _isActive;
        public  bool                                               IsActive  { get => _isActive; set => _isActive = value; }
        public  bool                                               IsBlocked { get;              set; }

        public virtual void Active() { }

        public virtual void Dispose()
        {
            onItemPlaced    = null;
            onItemCollected = null;

            Reset();
            LogicBoardManager.Instance.UnregisterItem(this);
        }

        private void Reset()
        {
            _action?.StopAction();
            _action = null;
            Mechanic.Reset();
            if (ItemViewInstance && ItemViewInstance.gameObject)
            {
                ItemViewInstance.OnDispose();
                ItemViewInstance.PrepareForPooling();
                ItemViewInstance.transform.SetParent(null);
                ItemViewInstance.transform.localPosition = Vector3.zero;

                try
                {
                    GameManagerLucNN.ins.Return(ItemViewInstance.gameObject);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"Failed to return item to pool: {ItemViewInstance.gameObject.name}. Error: {e.Message}");
                }
            }

            Container             = null;
            PrevContainer         = null;
            PrevSlotIndex         = -1;
            ForceReturnToPrevSlot = false;
            _isActive             = false;
        }

        public virtual void OnPlacedInContainer(IItemContainer container)
        {
            Container = container;
            onItemPlaced?.Invoke(this, container);
            if (Container != PrevContainer && PrevContainer != null)
            {
                GameEvent<ItemPlacedSignal>.Emit(GameEventConst.ITEM_PLACED, new ItemPlacedSignal() { ItemId = _data.itemId });
            }
        }

        protected ABaseItemController(ItemData data, ABaseItemMechanic mechanic, BaseItemView view)
        {
            _data                            =  data;
            Mechanic                         =  mechanic;
            _itemViewInstance                =  view;
            _itemViewInstance.onBeginDrag    += OnBeginDrag;
            _itemViewInstance.onDrag         += OnDrag;
            _itemViewInstance.onEndDrag      += OnEndDrag;
            _itemViewInstance.onTriggerEnter += OnTriggerEnter2D;
            _itemViewInstance.onTriggerExit  += OnTriggerExit2D;
            _itemViewInstance.onPointerDown  += OnPointerDown;
        }

        public void HintShake() { _itemViewInstance.HintShake(); }

        public void InitOnWaitDish()
        {
            _action = new WaitInDishAction(this);
            _action.StartAction();
        }

        public bool CanCollect => Mechanic.CanCollect;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsActive) return;
            if (_action is ITrigger2D isTrigger)
            {
                isTrigger.OnTriggerEnter2D(other);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsActive) return;
            if (_action is ITrigger2D isTrigger)
            {
                isTrigger.OnTriggerExit2D(other);
            }
        }

        private void OnPointerDown(PointerEventData eventData)
        {
            if (!IsActive) return;
            if (!Mechanic.CanInteract()) return;
            if (!InteractionBlocker.Instance.CanInteract(this)) return;
            SelectedItemManager.Instance.HandleItemBeginDrag(this);
            SelectedItemManager.Instance.NotifyItemPointerDown();
        }

        private void OnBeginDrag(PointerEventData eventData)
        {
            if (!IsActive) return;
            if (!Mechanic.CanInteract()) return;
            if (!InteractionBlocker.Instance.CanInteract(this)) return;
            SelectedItemManager.Instance.HandleItemBeginDrag(this);
            if (_action is IItemBeginDrag beginDrag)
            {
                beginDrag.OnBeginDrag(eventData);
            }
        }

        private void OnDrag(PointerEventData eventData)
        {
            if (!IsActive) return;
            if (!Mechanic.CanInteract()) return;
            if (!InteractionBlocker.Instance.CanInteract(this)) return;
            if (_action is IItemDrag drag)
            {
                drag.OnDrag(eventData);
            }
        }

        private void OnEndDrag(PointerEventData eventData)
        {
            if (!IsActive) return;
            if (!Mechanic.CanInteract()) return;
            if (!InteractionBlocker.Instance.CanInteract(this)) return;
            if (_action is IItemEndDrag endDrag)
            {
                endDrag.OnEndDrag(eventData);
            }

            SelectedItemManager.Instance.HandleItemEndDrag(this);
        }
    }
}