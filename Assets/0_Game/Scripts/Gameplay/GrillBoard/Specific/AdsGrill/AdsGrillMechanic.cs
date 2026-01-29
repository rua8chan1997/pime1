namespace Game.Gameplay.GrillBoard
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Game.Gameplay.GrillBoard.Mechanic;
    using Game.Gameplay.Item;
    using Game.Scripts.Level;
    using UnityEngine;

    public class AdsGrillMechanic : ABaseGrillMechanic
    {
        private static AdsGrillBoardView cachedGrillPrefab;

        private AdsGrillBoardView _viewInstance;
        private bool              _isWatchedAds;

        public AdsGrillMechanic(GrillData data) : base(data) { }

        public override void Reset()
        {
            _isWatchedAds = false;
            if(_viewInstance)
                _viewInstance.onWatchAdsSuccess -= OnWatchAdsSuccess;
        }

        public override ABaseGrillBoardView CreateView(Transform rootTransform, bool isOnRow)
        {
            if (cachedGrillPrefab == null)
            {
                cachedGrillPrefab = Resources.Load<AdsGrillBoardView>("GrillBoards/AdsGrill");
            }

            if (cachedGrillPrefab == null)
            {
                return null;
            }

            _viewInstance                         =  GameManagerLucNN.ins.Rent(cachedGrillPrefab.gameObject, rootTransform).GetComponent<AdsGrillBoardView>();
            _viewInstance.name                    =  $"AdsGrillMechanic{_data.position.x}_{_data.position.y}";
            _viewInstance.transform.localPosition = Vector3.zero;
            _viewInstance.onWatchAdsSuccess       -= OnWatchAdsSuccess;
            _viewInstance.onWatchAdsSuccess       += OnWatchAdsSuccess;
            return _viewInstance;
        }

        public override void InitializeItems(List<ItemData> itemDataList, GrillBoardController controller)
        {
            if (itemDataList.Count > 0)
            {
                throw new Exception("Ads Grill can not have any items");
            }
        }

        public override bool CanReceiveItem(ABaseItemController item, GrillBoardController controller)
        {
            if (!_isWatchedAds)
            {
                return false;
            }
            return controller.HasAvailableSlot;
        }

        public override bool CheckCanCollectItem(GrillBoardController controller)
        {
            if (!_isWatchedAds) return false;
            if (controller.Items.Any(x => x == null)) return false;
            if (controller.Items.Any(x => !x.CanCollect)) return false;
            return controller.Items[0].ItemId == controller.Items[1].ItemId && controller.Items[1].ItemId == controller.Items[2].ItemId;
        }

        public override void OnGrillBoardEmpty(GrillBoardController controller, bool isNow = true) { }

        private void OnWatchAdsSuccess()
        {
            _isWatchedAds = true;
            if (_viewInstance != null)
            {
                _viewInstance.onWatchAdsSuccess -= OnWatchAdsSuccess;
                _viewInstance.OnAdsWatchSuccess();
            }
        }
    }
}