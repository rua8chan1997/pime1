using System;
using System.Collections.Generic;
using Game.Gameplay.Item;
using Game.Gameplay.Utilities;
using Game.Scripts.Level;
using UnityEngine;

namespace Game.Gameplay.WaitingQueue
{
    using UnityEngine.Events;

    public class WaitingSlotMechanic : IWaitingSlotMechanic
    {
        public string MechanicName => "WaitingSlotMechanic";
        private readonly SlotData _slotData;
        private readonly WaitingSlotView _view;

        private List<ABaseItemController> _items;
        private bool _isTransferring;
        public FoodBox CurrentFoodBox => _view.CurrentFoodBox;
        public WaitingSlotView View => _view;

        public WaitingSlotMechanic(SlotData slotData, Transform parent)
        {
            _slotData = slotData;
            _view = CreateView(slotData, parent);
        }

        public virtual bool CanCollectItem(IWaitingSlot waitingSlot)
        {
            return !_isTransferring && _items == null;
        }

        public virtual void ReceiveItem(List<ABaseItemController> items, UnityAction onComplete = null)
        {
            _items = items;
            _view.Receive(items, onComplete);
        }

        protected virtual WaitingSlotView CreateView(SlotData slotData, Transform parent)
        {
            var view = GameManagerLucNN.ins.Rent(AssetLoadingManager.GetPrefab("WaitingSlot/WaitingSlotView"), parent).GetComponent<WaitingSlotView>();
            view.OnInit();
            return view;
        }

        public virtual void ShowNewBox(bool isAdsSlot = false, float duration = 0f, float delay = 0f, Action onComplete = null)
        {
            _view.ShowNewBox(isAdsSlot: isAdsSlot, duration: duration, delay: delay, onComplete: onComplete);
        }

        public virtual void ClearItem(Action onComplete = null)
        {
            _items = null;
            _isTransferring = true;
            ShowNewBox(isAdsSlot: false, duration: 0.2f, delay: 0.2f, onComplete: () =>
            {
                _isTransferring = false;
                onComplete?.Invoke();
            });
        }

        public virtual void Reset()
        {
            _isTransferring = false;
            _view.Reset();
            _items = null;
            
            if (_view != null && _view.gameObject)
            {
                _view.Transform.SetParent(null);
                try
                {
                    GameManagerLucNN.ins.Return(_view.gameObject);
                }
                catch (System.Exception e)
                {
                    UnityEngine.Debug.LogWarning($"Failed to return waiting slot view to pool: {_view.gameObject.name}. Error: {e.Message}");
                }
            }
        }
    }
}