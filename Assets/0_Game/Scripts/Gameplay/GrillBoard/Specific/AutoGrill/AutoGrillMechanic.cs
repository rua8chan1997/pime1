namespace Game.Gameplay.GrillBoard.Mechanic
{
    using System.Collections.Generic;
    using System.Linq;
    using Falcon.Helpers.EventBus;
    using Game.Events;
    using Game.Gameplay.Item;
    using Game.Gameplay.Utilities;
    using Game.Scripts.Level;
    using UnityEngine;

    public class AutoGrillMechanic : ALayeredGrillMechanic
    {
        private static AutoGrillView cachedGrillPrefab;
        private const int DefaultItemsPerLayer = 3;

        private AutoGrillView _viewInstance;
        private bool _isLidClose;

        public AutoGrillMechanic(GrillData data) : base(data, DefaultItemsPerLayer) { }

        public override void Reset()
        {
            base.Reset();
            _isLidClose = false;
            if (_viewInstance != null)
            {
                GameEvent<ItemPlacedSignal>.Unregister(GameEventConst.ITEM_PLACED, OnPlacedItem, _viewInstance);
            }
            _viewInstance = null;
        }

        public override ABaseGrillBoardView CreateView(Transform rootTransform, bool isOnRow)
        {
            if (cachedGrillPrefab == null)
            {
                cachedGrillPrefab = Resources.Load<AutoGrillView>("GrillBoards/AutoGrill");
            }

            if (cachedGrillPrefab == null)
            {
                return null;
            }

            _viewInstance = GameManagerLucNN.ins.Rent(cachedGrillPrefab.gameObject, rootTransform).GetComponent<AutoGrillView>();
            _viewInstance.name = $"AutoGrill_{_data.position.x}_{_data.position.y}";
            _viewInstance.transform.localPosition = Vector3.zero;
            SetLayeredView(_viewInstance);
            return _viewInstance;
        }

        public override void InitializeItems(List<ItemData> itemDataList, GrillBoardController controller)
        {
            base.InitializeItems(itemDataList, controller);
            _isLidClose = _data.mechanicData.requirement == 1;
            _viewInstance.Init(_isLidClose);

            foreach (var item in Items)
            {
                if (item != null)
                {
                    item.IsActive = !_isLidClose;
                }
            }

            GameEvent<ItemPlacedSignal>.Register(GameEventConst.ITEM_PLACED, OnPlacedItem, _viewInstance);
        }

        

        public override bool CanReceiveItem(ABaseItemController item, GrillBoardController controller)
        {
            if (_isLidClose) return false;
            return controller.HasAvailableSlot;
        }

        public override bool CanReleaseItem(ABaseItemController item, GrillBoardController controller)
        {
            if (_isLidClose) return false;
            return base.CanReleaseItem(item, controller);
        }

        public override bool CheckCanCollectItem(GrillBoardController controller)
        {
            if (_isLidClose) return false;
            if (controller.Items.Any(x => x == null)) return false;
            if (controller.Items.Any(x => !x.CanCollect)) return false;
            return controller.Items[0].ItemId == controller.Items[1].ItemId && controller.Items[1].ItemId == controller.Items[2].ItemId;
        }

        private void OnPlacedItem(ItemPlacedSignal signal)
        {
            _isLidClose = !_isLidClose;
            if (_isLidClose)
            {
                _viewInstance.Hide();
                foreach (var item in Items)
                {
                    if (item != null)
                    {
                        item.IsActive = false;
                    }
                }
            }
            else
            {
                _viewInstance.Show();
                foreach (var item in Items)
                {
                    if (item != null)
                    {
                        item.IsActive = true;
                    }
                }
                onForceCheckCollectItem?.Invoke();
            }
        }

        public override bool IsInteractable() => !_isLidClose;
    }
}