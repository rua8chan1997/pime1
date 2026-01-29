namespace Game.Gameplay.Booster
{
    using System.Linq;
    using Game.Gameplay.Collecting;
    using Game.Gameplay.RequirementQueue;
    using Game.Manager;
    using Game.Manager.ItemStorage;
    using System.Collections.Generic;

    public class ShovelBooster : ABaseInGameBooster
    {
        public ShovelBooster(GameAlgorithm gameAlgorithm, LogicBoardManager logicManager) : base(gameAlgorithm
            , logicManager)
        {
        }

        public override void ApplyBooster()
        {
            var currentSlots = LogicBoardManager.Instance.RequirementQueueManager
                .CurrentSlot<RequirementSlot>();
            var availableSlot = currentSlots.FirstOrDefault(s => s != null && !s.IsPopping && s.RequirementSlotData != null && s.RequirementSlotData.itemId > -1);

            if (availableSlot == null)
            {
                EmitFailure();
                return;
            }

            int targetItemId    = availableSlot.RequirementSlotData.itemId;
            var collectedItems  = new List<Item.ABaseItemController>();
            var affectedGrills  = new HashSet<GrillBoard.GrillBoardController>();
            var grillItemCounts = new Dictionary<GrillBoard.GrillBoardController, int>();

            collectedItems.AddRange(FindItemsInBoard(targetItemId, 3, affectedGrills));

            if (collectedItems.Count < 3)
            {
                int needed           = 3 - collectedItems.Count;
                var itemsFromStorage = FindItemsInStorage(targetItemId, needed, affectedGrills, grillItemCounts);
                collectedItems.AddRange(itemsFromStorage);
            }

            if (collectedItems.Count < 3)
            {
                EmitFailure();
                return;
            }

            CollectionManager.Instance.CollectItem(targetItemId, collectedItems);

            UpdateAffectedGrills(affectedGrills, grillItemCounts);

            EmitSuccess();
        }

        protected override int BoosterIndex => 1;

        private List<Item.ABaseItemController> FindItemsInBoard(int itemId
            , int maxCount
            , HashSet<GrillBoard.GrillBoardController> affectedGrills)
        {
            var results     = new List<Item.ABaseItemController>();
            var activeItems = _logicManager.ActiveItems;
            if (activeItems != null)
            {
                foreach (var item in activeItems)
                {
                    if (results.Count >= maxCount) break;
                    if (item != null && item.ItemId == itemId && item.CanCollect && item.ItemViewInstance != null)
                    {
                        results.Add(item);
                        if (item.Container is GrillBoard.GrillBoardController grill)
                        {
                            affectedGrills.Add(grill);
                        }
                    }
                }
            }

            foreach (var item in results)
            {
                item.ItemViewInstance?.gameObject.SetActive(true);
                if (!(item.Container?.ReleaseItem(item) ?? false))
                {
                    TryReleaseItemFromLayer(item);
                }

                _logicManager.UnregisterItem(item);
            }

            return results;
        }

        private List<Item.ABaseItemController> FindItemsInStorage(int itemId
            , int count
            , HashSet<GrillBoard.GrillBoardController> affectedGrills
            , Dictionary<GrillBoard.GrillBoardController, int> grillItemCounts)
        {
            var results        = new List<Item.ABaseItemController>();
            var storageResults = ItemStorageService.Instance.FindAndDequeueItems(itemId, count);

            foreach (var storageItem in storageResults)
            {
                var data    = storageItem.data;
                var grillId = storageItem.grillId;
                var grill   = GrillBoard.GrillBoardRegistry.Instance.Get(grillId);
                if (grill == null) continue;

                var itemController = Item.ItemFactory.CreateItem(data);
                if (itemController == null) continue;

                VisualizeItemOnGrill(itemController, grill);

                results.Add(itemController);
                affectedGrills.Add(grill);

                grillItemCounts.TryAdd(grill, 0);

                grillItemCounts[grill]++;
            }

            return results;
        }

        private void VisualizeItemOnGrill(Item.ABaseItemController itemController
            , GrillBoard.GrillBoardController grill)
        {
            if (itemController == null || itemController.ItemViewInstance == null) return;
            if (grill.View == null) return;

            if (grill.View is GrillBoard.LayeredGrillBoardView layeredView && layeredView.WaitDishCount > 1)
            {
                itemController.InitOnWaitDish();
                const int layer2Index = 1;
                int       firstSlot   = 0;
                layeredView.AddItemToWaitDish(layer2Index, firstSlot, itemController);
                itemController.ItemViewInstance.gameObject.SetActive(true);
            }
            else
            {
                itemController.ItemViewInstance.transform.SetParent(grill.View.transform);
                itemController.ItemViewInstance.transform.localPosition = UnityEngine.Vector3.zero;
                itemController.ItemViewInstance.gameObject.SetActive(true);
            }
        }

        private void TryReleaseItemFromLayer(Item.ABaseItemController item)
        {
            if (item == null)
            {
                return;
            }

            if (!(item.Container is GrillBoard.GrillBoardController))
            {
                return;
            }

            GrillBoard.GrillBoardController grill =
            (GrillBoard.GrillBoardController)item.Container;

            var itemsByLayers = grill.GetItemByLayers();
            foreach (var kvp in itemsByLayers)
            {
                int layer        = kvp.Key;
                var itemsInLayer = kvp.Value;

                if (itemsInLayer != null && itemsInLayer.Contains(item))
                {
                    if (layer > 0)
                    {
                        grill.ReleaseItemFromLayer(item, layer);
                    }

                    break;
                }
            }
        }

        private void UpdateAffectedGrills(
            HashSet<GrillBoard.GrillBoardController> affectedGrills
            , Dictionary<GrillBoard.GrillBoardController, int> grillItemCounts)
        {
            foreach (var grill in affectedGrills)
            {
                if (grill == null) continue;

                if (grill.View is GrillBoard.ILayeredGrillView layeredView && layeredView.WaitDishCount > 0)
                {
                    grill.ForceUpdateLayerQueue();
                }
            }
        }

        public override void ActiveBooster()   { }
        public override void DeActiveBooster() { }
        public override void ReleaseBooster()  { }
    }
}