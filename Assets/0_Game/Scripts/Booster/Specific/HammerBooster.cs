namespace Game.Gameplay.Booster
{
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;
    using DG.Tweening;
    using GrillBoard;
    using Item;
    using RequirementQueue;
    using Utilities;
    using Game.Manager;
    using Game.Manager.ItemStorage;
    using Game.Scripts.Level;

    public class HammerBooster : ABasePreBooster
    {
        protected override int BoosterIndex => 5;

        public HammerBooster(GameAlgorithm gameAlgorithm, LogicBoardManager logicManager) : base(gameAlgorithm
            , logicManager)
        {
        }

        public override void ApplyBooster()
        {
            var requiredItemIds = GetRequiredItemIds();
            var targetItemId = FindItemIdInStorage(requiredItemIds);

            if (targetItemId == -1)
            {
                EmitFailure();
                return;
            }

            var affectedGrills = new HashSet<GrillBoardController>();
            var grillItemCounts = new Dictionary<GrillBoardController, int>();

            var collectedItems = FindItemsInStorage(targetItemId, 3, affectedGrills, grillItemCounts);

            if (collectedItems.Count < 3)
            {
                EmitFailure();
                return;
            }

            CollectItemsWithFoodBox(targetItemId, collectedItems, affectedGrills, grillItemCounts);
        }

        private HashSet<int> GetRequiredItemIds()
        {
            var requiredItemIds = new HashSet<int>();
            return requiredItemIds;
        }

        private int FindItemIdInStorage(HashSet<int> requiredItemIds)
        {
            var storageItemGroups = new Dictionary<int, int>();

            foreach (var container in _logicManager.GrillsContainers)
            {
                foreach (var grill in container.ListGrill)
                {
                    var grillId = grill.GrillBoardId;
                    var storageItems = ItemStorageService.Instance.PeekItems(grillId, 100);

                    if (storageItems != null)
                    {
                        foreach (var itemData in storageItems)
                        {
                            if (itemData == null) continue;
                            if (itemData.mechanicData.mechanicType != MechanicType.Normal) continue;

                            int itemId = itemData.itemId;
                            if (!requiredItemIds.Contains(itemId))
                            {
                                storageItemGroups.TryAdd(itemId, 0);
                                storageItemGroups[itemId]++;
                            }
                        }
                    }
                }
            }

            foreach (var kvp in storageItemGroups.OrderByDescending(x => x.Value))
            {
                if (kvp.Value >= 3)
                {
                    return kvp.Key;
                }
            }

            return -1;
        }

        private List<ABaseItemController> FindItemsInStorage(int itemId
            , int count
            , HashSet<GrillBoardController> affectedGrills
            , Dictionary<GrillBoardController, int> grillItemCounts)
        {
            var results = new List<ABaseItemController>();
            var storageResults = ItemStorageService.Instance.FindAndDequeueItems(itemId, count);

            foreach (var storageItem in storageResults)
            {
                var data = storageItem.data;
                var grillId = storageItem.grillId;
                var grill = GrillBoardRegistry.Instance.Get(grillId);
                if (grill == null) continue;

                var itemController = ItemFactory.CreateItem(data);
                if (itemController == null) continue;

                VisualizeItemOnGrill(itemController, grill);

                results.Add(itemController);
                affectedGrills.Add(grill);

                grillItemCounts.TryAdd(grill, 0);
                grillItemCounts[grill]++;
            }

            return results;
        }

        private void VisualizeItemOnGrill(ABaseItemController itemController, GrillBoardController grill)
        {
            if (itemController == null || itemController.ItemViewInstance == null) return;
            if (grill.View == null) return;

            var layeredView = grill.View as LayeredGrillBoardView;
            if (layeredView != null && layeredView.WaitDishCount > 1)
            {
                itemController.InitOnWaitDish();
                const int layer2Index = 1;
                int firstSlot = 0;
                layeredView.AddItemToWaitDish(layer2Index, firstSlot, itemController);
                itemController.ItemViewInstance.gameObject.SetActive(true);
            }
            else
            {
                itemController.ItemViewInstance.transform.SetParent(grill.View.transform);
                itemController.ItemViewInstance.transform.localPosition = Vector3.zero;
                itemController.ItemViewInstance.gameObject.SetActive(true);
            }
        }

        private void CollectItemsWithFoodBox(int targetItemId
            , List<ABaseItemController> collectedItems
            , HashSet<GrillBoardController> affectedGrills
            , Dictionary<GrillBoardController, int> grillItemCounts)
        {
            var requirementManager = _logicManager.RequirementQueueManager as RequirementSlotsManager;
            requirementManager?.ForceRemoveIdNotShow(targetItemId);

            var centerPosition = CalculateItemsCenter(collectedItems);
            var foodBox = FoodBoxSpawnService.Instance.SpawnAtWorldPosition(centerPosition, isAdsSlot: false
                , duration: 0.5f);

            if (foodBox == null)
            {
                foreach (var item in collectedItems)
                {
                    item.Dispose();
                }

                UpdateAffectedGrills(affectedGrills, grillItemCounts);
                return;
            }

            DOVirtual.DelayedCall(0.2f, () =>
            {
                if (foodBox == null) return;

                foodBox.ReceiveItems(collectedItems, false, () =>
                {
                    if (foodBox == null) return;

                    var offScreenPosition = GetOffScreenPosition(centerPosition);
                    foodBox.MoveToTarget(offScreenPosition, 0.5f, 0, 0.7f, () =>
                    {
                        FoodBoxSpawnService.Instance.Return(foodBox);
                        UpdateRequirementProgress();
                        UpdateAffectedGrills(affectedGrills, grillItemCounts);
                        EmitSuccess();
                    });
                });
            });
        }

        private Vector3 CalculateItemsCenter(List<ABaseItemController> items)
        {
            Vector3 center = Vector3.zero;
            int validCount = 0;
            foreach (var item in items)
            {
                if (item != null && item.ItemViewInstance != null && item.ItemViewInstance.transform != null)
                {
                    center += item.ItemViewInstance.transform.position;
                    validCount++;
                }
            }

            if (validCount > 0)
            {
                center /= validCount;
            }

            return center + Vector3.up * 1.5f;
        }

        private Vector3 GetOffScreenPosition(Vector3 currentPosition)
        {
            if (Camera.main != null)
            {
                var viewportPos = Camera.main.WorldToViewportPoint(currentPosition);
                viewportPos.x = -0.2f;
                return Camera.main.ViewportToWorldPoint(viewportPos);
            }

            return currentPosition + Vector3.left * 10f;
        }

        private void UpdateAffectedGrills(HashSet<GrillBoardController> affectedGrills
            , Dictionary<GrillBoardController, int> grillItemCounts)
        {
            foreach (var grill in affectedGrills)
            {
                if (grill == null) continue;

                if (grillItemCounts.TryGetValue(grill, out int dequeuedCount) && dequeuedCount > 0)
                {
                    if (grill.View is LayeredGrillBoardView layeredView)
                    {
                        int itemsPerLayer = grill.ItemsPerLayer;
                        int waitDishesToRemove = Mathf.FloorToInt(dequeuedCount / (float)itemsPerLayer);

                        if (waitDishesToRemove > 0)
                        {
                            layeredView.RemoveBottomWaitDishes(waitDishesToRemove);
                        }
                    }
                }
            }
        }

        private void UpdateRequirementProgress()
        {
            var requirementSlotsManager = _logicManager.RequirementSlotsInstance;
            if (requirementSlotsManager != null)
            {
                requirementSlotsManager.RefreshRequirementProgress();
            }
        }

        public override void ActiveBooster() { }

        public override void DeActiveBooster() { }

        public override void ReleaseBooster() { }
    }
}