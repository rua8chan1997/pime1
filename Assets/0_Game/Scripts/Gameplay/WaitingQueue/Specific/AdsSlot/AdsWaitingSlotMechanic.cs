using System.Collections.Generic;
using Game.Gameplay.Item;
using Game.Gameplay.Utilities;
using Game.Scripts.Level;
using UnityEngine;

namespace Game.Gameplay.WaitingQueue{
    using UnityEngine.Events;

    public class AdsWaitingSlotMechanic : WaitingSlotMechanic{

        private readonly AdsWaitingSlotView _view;

        public AdsWaitingSlotMechanic(SlotData slotData, Transform parent) : base(slotData, parent)
        {
            _view = View as AdsWaitingSlotView;
            if (_view != null) _view.OnWatchAdsClickAction += OnWatchAdsClick;
        }

        private bool _isOpened;
        private bool _isProcessing;

        private void OnWatchAdsClick(){
            if (_isProcessing || _isOpened) return;
            _isProcessing = true;
            _isOpened = true;
            _view.OpenAfterWatchAds();
        }

        public override bool CanCollectItem(IWaitingSlot waitingSlot)
        {
            if (!_isOpened) return false;
            return base.CanCollectItem(waitingSlot);
        }

        public override void ReceiveItem(List<ABaseItemController> items, UnityAction onComplete = null)
        {
            if (!_isOpened) return;
            base.ReceiveItem(items, onComplete);
        }

        public override void Reset()
        {
            base.Reset();
            _isOpened = false;
            _isProcessing = false;
            _view.Reset();
        }

        protected override WaitingSlotView CreateView(SlotData slotData, Transform parent)
        {
            var view = GameManagerLucNN.ins.Rent(AssetLoadingManager.GetPrefab("WaitingSlot/AdsSlot"), parent).GetComponent<AdsWaitingSlotView>();
            view.OnInit(isAdsSlot: true);
            return view;
        }
    }
}