namespace Game.Gameplay.RequirementQueue.Specific
{
    using System;
    using Game.Gameplay.Utilities;
    using Game.Scripts.Level;
    using UnityEngine;

    public class AdsRequirementSlotMechanic : RequirementSlotMechanic
    {
        private readonly AdsRequirementSlotView _view;
        private readonly Action _onReceiveComplete;
        private bool _isOpened;

        public AdsRequirementSlotMechanic(RequirementSlotData slotData, Transform parent, Action onReceiveComplete) : base(slotData, parent, onReceiveComplete)
        {
            _onReceiveComplete = onReceiveComplete;
            _view = View as AdsRequirementSlotView;
            if (_view != null)
            {
                _view.OnWatchAdsClickAction += OnWatchAdsClick;
            }
        }

        private void OnWatchAdsClick()
        {
            if(_isOpened) return;
            _isOpened = true;
            _view.OpenAfterWatchAds();
            _onReceiveComplete?.Invoke();
        }

        public override bool CanCollectItem(IRequirementSlot requirementSlot, RequirementSlotData data)
        {
            return false;
        }

        public override void Reset()
        {
            base.Reset();
            _isOpened = false;
        }

        protected override RequirementSlotView CreateView(RequirementSlotData slotData, Transform parent)
        {
            var view = GameManagerLucNN.ins.Rent(AssetLoadingManager.GetPrefab("RequirementSlot/AdsRequirementSlot"), parent).GetComponent<AdsRequirementSlotView>();
            view.Init(slotData);
            return view;
        }
    }
}
