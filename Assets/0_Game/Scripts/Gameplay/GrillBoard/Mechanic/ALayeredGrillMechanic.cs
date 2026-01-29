namespace Game.Gameplay.GrillBoard.Mechanic
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using DG.Tweening;
    using Item;
    using Utilities;
    using Game.Manager;
    using Game.Scripts.Level;
    using UnityEngine;

    public abstract class ALayeredGrillMechanic : ABaseGrillMechanic
    {
        private ILayeredGrillView _layeredView;
        private Queue<string>     _dictionary   = new Queue<string>();
        private StringBuilder     stringBuilder = new StringBuilder();

        protected ALayeredGrillMechanic(GrillData data, int itemsPerLayer) : base(data) { ItemsPerLayer = Mathf.Max(1, itemsPerLayer); }

        public List<ABaseItemController> FirstLayerItems
        {
            get
            {
                if (_layeredView == null || _layeredView.WaitDishCount == 0) return null;
                var topWaitDishItems = _layeredView.GetTopWaitDishItemsBySlot();
                return topWaitDishItems.Values.Where(x => x != null).ToList();
            }
        }

        public virtual int ItemsPerLayer { get; }

        public virtual bool ShouldNotifyOutOfGrills => true;

        protected void SetLayeredView(ILayeredGrillView layeredView) { _layeredView = layeredView; }

        public override void InitializeItems(List<ItemData> itemDataList, GrillBoardController controller) { InitializeLayeredItems(itemDataList, controller); }

        protected virtual void InitializeLayeredItems(List<ItemData> itemDataList, GrillBoardController controller)
        {
            if (itemDataList == null || controller == null) return;
            if (_layeredView == null) return;

            _itemStorage.EnqueueItems(_grillBoardId, itemDataList);

            int itemsAfterLayer0 = itemDataList.Count - ItemsPerLayer;
            int totalWaitDishes = itemsAfterLayer0 > 0
                ? Mathf.CeilToInt((float)itemsAfterLayer0 / ItemsPerLayer)
                : 0;

            BuildDictionary(itemDataList, totalWaitDishes);

            if (totalWaitDishes > 0)
            {
                _layeredView.InitializeWaitDishes(totalWaitDishes);
            }

            var layer0Data = _itemStorage.DequeueItems(_grillBoardId, ItemsPerLayer, true);
            for (int slot = 0; slot < layer0Data.Count; slot++)
            {
                var itemData = layer0Data[slot];
                if (itemData.itemId == -1) continue;

                var itemController = ItemFactory.CreateItem(itemData);
                if (itemController == null) continue;

                itemController.ItemViewInstance.SpriteRenderer.SetLayer(LayerHelper.ITEM_LAYER, slot);
                controller.ReceiveItemAtIndex(itemController, slot, new MoveData(duration: 0));
            }

            if (totalWaitDishes > 0)
            {
                FillWaitDish(controller, 0, true, true);
            }

            _layeredView.UpdateActiveStates();
        }

        public override void OnGrillBoardEmpty(GrillBoardController controller, bool isNow = true) { TryReleaseTopWaitDish(controller, isNow); }

        public void ForceUpdateLayerQueue(GrillBoardController controller)
        {
            var topWaitDishItems = _layeredView.GetTopWaitDishItemsBySlot();
            bool isTopWaitDishEmpty = topWaitDishItems == null ||
                                      topWaitDishItems.Count == 0 ||
                                      topWaitDishItems.Values.All(item => item == null);

            if (isTopWaitDishEmpty)
            {
                int remainingWaitDishes = _layeredView.WaitDishCount - 1;
                _layeredView.RemoveTopWaitDish();

                if (remainingWaitDishes > 0)
                {
                    FillWaitDish(controller, 0, false, false);
                }
            }
        }

        protected virtual bool CanReleaseLayerQueue(GrillBoardController controller) => true;

        protected virtual void OnWaitDishReleased(List<ABaseItemController> items, GrillBoardController controller) { }

        private void FillWaitDish(GrillBoardController controller, int waitDishIndex, bool isActiveItem, bool isInit)
        {
            if (_layeredView == null || waitDishIndex >= _layeredView.WaitDishCount) return;
            string dictionaryValue = _dictionary.Dequeue();
            int    count           = dictionaryValue.Count(x => x == '1');
            var waitDishData = _itemStorage.DequeueItems(_grillBoardId, isInit ? ItemsPerLayer : count, isInit);

            int waitDishDataIndex = 0;
            for (int slot = 0; slot < ItemsPerLayer; slot++)
            {
                if (!isInit && dictionaryValue[slot] == '0')
                {
                    continue;
                }

                if (waitDishDataIndex >= waitDishData.Count) break;

                var itemData = waitDishData[waitDishDataIndex];
                waitDishDataIndex++;

                if (itemData.itemId == -1) continue;

                var previewItem = ItemFactory.CreateItem(itemData);
                if (previewItem == null) continue;

                previewItem.ItemViewInstance.gameObject.SetActive(isActiveItem);
                previewItem.InitOnWaitDish();
                previewItem.Container = controller;
                _layeredView.AddItemToWaitDish(waitDishIndex, slot, previewItem);
            }
        }

        private void TryReleaseTopWaitDish(GrillBoardController controller, bool isNow)
        {
            if (!CanReleaseLayerQueue(controller)) return;
            if (_layeredView == null || _layeredView.WaitDishCount == 0) return;

            var itemsBySlot = _layeredView.GetTopWaitDishItemsBySlot();
            var movedItems  = new List<ABaseItemController>();

            for (int i = 0; i < ItemsPerLayer; i++)
            {
                if (itemsBySlot.TryGetValue(i, out var item) && item != null)
                {
                    movedItems.Add(item);
                }
            }

            int remainingWaitDishes = _layeredView.WaitDishCount - 1;
            _layeredView.RemoveTopWaitDish();

            if (movedItems.Count > 0)
            {
                MoveItemsToGrill(controller, itemsBySlot, isNow);
                OnWaitDishReleased(movedItems, controller);
            }

            if (remainingWaitDishes > 0)
            {
                FillWaitDish(controller, 0, false, false);
            }
        }

        private void MoveItemsToGrill(GrillBoardController controller, Dictionary<int, ABaseItemController> itemsBySlot, bool isNow)
        {
            if (controller == null) return;

            for (int i = 0; i < ItemsPerLayer; i++)
            {
                if (!itemsBySlot.TryGetValue(i, out var item)) continue;
                if (item == null || item.ItemViewInstance == null) continue;
                if (!LogicBoardManager.Instance.CheckItemActive(item)) continue;

                item.Active();
                item.ItemViewInstance.gameObject.SetActive(true);

                controller.ReceiveItemAtIndex(item, i, new MoveData(
                    delay: isNow ? i * 0.1f : GetReceiveDelay(i),
                    curve: Ease.OutBack,
                    duration: 0.3f
                ));
            }
        }

        private void BuildDictionary(List<ItemData> itemDataList, int totalWaitDish)
        {
            _dictionary.Clear();
            for (int i = 0; i < totalWaitDish; i++)
            {
                stringBuilder.Clear();
                for (int j = 0; j < ItemsPerLayer; j++)
                {
                    int index = (i + 1) * ItemsPerLayer + j;
                    if (index < itemDataList.Count)
                    {
                        stringBuilder.Append(itemDataList[index].itemId == -1 ? "0" : "1");
                    }
                    else
                    {
                        stringBuilder.Append("0");
                    }
                }

                _dictionary.Enqueue(stringBuilder.ToString());
            }
        }
    }
}