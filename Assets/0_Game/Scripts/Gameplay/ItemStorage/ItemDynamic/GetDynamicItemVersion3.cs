namespace Game.Manager.ItemStorage.ItemDynamic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Game.Gameplay.WaitingQueue;
    using Game.Manager;
    using Game.Scripts.Level;
    using UnityEngine;

    [Serializable]
    public class TestDynamicItemData
    {
        public bool testActive = false;
        public int  caseToGet  = 0;
    }

    public class GetDynamicItemVersion3 : IItemGetDynamic
    {
        private readonly DynamicVersion3TrackingData _trackingData;

        private int _countTarget = 0;
        private int _caseToGet;

        private readonly Dictionary<int, StrategyGetItemStatistic> _statistics = new Dictionary<int, StrategyGetItemStatistic>()
        {
            { 1, new StrategyGetItemStatistic() { truePositiveRate  = 0.7f, falsePositiveRate  = 0.3f, trueNegativeRate  = 0f, falseNegativeRate    = 0f } },
            { 2, new StrategyGetItemStatistic() { truePositiveRate  = 0.4f, falsePositiveRate  = 0.3f, trueNegativeRate  = 0.2f, falseNegativeRate  = 0.1f } },
            { 3, new StrategyGetItemStatistic() { truePositiveRate  = 0.2f, falsePositiveRate  = 0.2f, trueNegativeRate  = 0.2f, falseNegativeRate  = 0.4f } },
            { 4, new StrategyGetItemStatistic() { truePositiveRate  = 0.2f, falsePositiveRate  = 0.2f, trueNegativeRate  = 0.3f, falseNegativeRate  = 0.3f } },
            { 5, new StrategyGetItemStatistic() { truePositiveRate  = 0.35f, falsePositiveRate = 0.35f, trueNegativeRate = 0.15f, falseNegativeRate = 0.15f } },
            { 6, new StrategyGetItemStatistic() { truePositiveRate  = 0.15f, falsePositiveRate = 0.15f, trueNegativeRate = 0.3f, falseNegativeRate  = 0.4f } },
            { 7, new StrategyGetItemStatistic() { truePositiveRate  = 0.15f, falsePositiveRate = 0.2f, trueNegativeRate  = 0.35f, falseNegativeRate = 0.3f } },
            { 8, new StrategyGetItemStatistic() { truePositiveRate  = 0.35f, falsePositiveRate = 0.35f, trueNegativeRate = 0.15f, falseNegativeRate = 0.15f } },
            { 9, new StrategyGetItemStatistic() { truePositiveRate  = 0.1f, falsePositiveRate  = 0.1f, trueNegativeRate  = 0.35f, falseNegativeRate = 0.45f } },
            { 10, new StrategyGetItemStatistic() { truePositiveRate = 0.15f, falsePositiveRate = 0.1f, trueNegativeRate  = 0.35f, falseNegativeRate = 0.4f } },
            { 11, new StrategyGetItemStatistic() { truePositiveRate = 0.6f, falsePositiveRate  = 0.4f, trueNegativeRate  = 0f, falseNegativeRate    = 0f } }
        };

        public GetDynamicItemVersion3()
        {
            _trackingData = new DynamicVersion3TrackingData()
            {
                levelType             = InGameManager.Instance.LevelType,
                lastLevelUsedBooster  = 0,
                last2LevelUsedBooster = 0
            };
        }

        public bool CanUseGetItemDynamic()
        {
            string debugString = $"Level Type: {_trackingData.levelType}";
            _caseToGet  =  CheckCase();
            _caseToGet  =  CheckCaseTarget(_caseToGet) ? 11 : _caseToGet;
            if (DataVisualizeManager.Instance.testDynamicItemData.testActive)
            {
                _caseToGet = DataVisualizeManager.Instance.testDynamicItemData.caseToGet - 1;
            }
            debugString += $" Case {_caseToGet + 1}";
            var result = CheckSatisfyCase(_caseToGet);
            debugString += result ? " Active: True" : " Active: False";
            Debug.Log(debugString);
            return result;
        }

        public List<ItemData> GetItems(string grillId, int count, List<ItemData> remainingItems, LogicBoardManager currentBoard)
        {
            if (remainingItems == null || remainingItems.Count == 0 || count <= 0)
            {
                return new List<ItemData>();
            }

            if (_trackingData == null)
            {
                return new List<ItemData>();
            }

            if (!_statistics.TryGetValue(_caseToGet, out var statistic))
            {
                return new List<ItemData>();
            }

            var boardItemsByItemId = new Dictionary<int, int>();
            foreach (var container in currentBoard.GrillsContainers)
            {
                foreach (var grillBoard in container.ListGrill)
                {
                    var itemsByLayers = grillBoard.GetItemByLayers();

                    if (itemsByLayers.TryGetValue(0, out var layer0Items))
                    {
                        foreach (var item in layer0Items)
                        {
                            if (item != null && item.ItemViewInstance != null && item.ItemViewInstance.gameObject.activeSelf)
                            {
                                boardItemsByItemId.TryAdd(item.ItemId, 0);
                                boardItemsByItemId[item.ItemId]++;
                            }
                        }
                    }

                    if (itemsByLayers.TryGetValue(1, out var layer1Items))
                    {
                        foreach (var item in layer1Items)
                        {
                            if (item != null && item.ItemViewInstance != null && item.ItemViewInstance.gameObject.activeSelf)
                            {
                                boardItemsByItemId.TryAdd(item.ItemId, 0);
                                boardItemsByItemId[item.ItemId]++;
                            }
                        }
                    }
                }
            }

            var truePositiveItems  = new List<ItemData>();
            var falsePositiveItems = new List<ItemData>();
            var trueNegativeItems  = new List<ItemData>();
            var falseNegativeItems = new List<ItemData>();

            var selectedItems = new List<ItemData>();
            var selectedItemIdCounts = new Dictionary<int, int>();

            int truePositiveCount  = Mathf.RoundToInt(count * statistic.truePositiveRate);
            int falsePositiveCount = Mathf.RoundToInt(count * statistic.falsePositiveRate);
            int trueNegativeCount  = Mathf.RoundToInt(count * statistic.trueNegativeRate);
            int falseNegativeCount = Mathf.RoundToInt(count * statistic.falseNegativeRate);

            int totalSelected = truePositiveCount + falsePositiveCount + trueNegativeCount + falseNegativeCount;
            if (totalSelected != count)
            {
                int diff = count - totalSelected;
                if (diff > 0)
                {
                    falseNegativeCount += diff;
                }
                else
                {
                    truePositiveCount += diff;
                }
            }

            Debug.Log($"Đúng Require Đủ Match {truePositiveCount} / " +
                      $"Đúng Require Không Match {falsePositiveCount} /" +
                      $"Sai Require Đủ Match {trueNegativeCount} / " +
                      $"Sai Require Không Match {falseNegativeCount}");
            string slotInfo = "";


            if (AddItemsFromList(selectedItems, truePositiveItems, truePositiveCount, selectedItemIdCounts))
            {
                slotInfo += "Đúng require, đủ match";
            }

            if (AddItemsFromList(selectedItems, falsePositiveItems, falsePositiveCount, selectedItemIdCounts))
            {
                slotInfo += "/Đúng require, Không match";
            }

            if (AddItemsFromList(selectedItems, trueNegativeItems, trueNegativeCount, selectedItemIdCounts))
            {
                slotInfo += "/Sai require, đủ match";
            }

            if (AddItemsFromList(selectedItems, falseNegativeItems, falseNegativeCount, selectedItemIdCounts))
            {
                slotInfo += "/Sai require, không match";
            }
            
            int remainingCount = count - selectedItems.Count;
            
            if (remainingCount > 0)
            {
                Debug.Log($"Có {selectedItems.Count} được chọn theo dynamic tại {slotInfo} , phải thêm {remainingCount} items mặc định nữa.");
                
                var allRemaining = new List<ItemData>();
                allRemaining.AddRange(truePositiveItems);
                allRemaining.AddRange(falsePositiveItems);
                allRemaining.AddRange(trueNegativeItems);
                allRemaining.AddRange(falseNegativeItems);

                foreach (var item in allRemaining)
                {
                    if (remainingCount <= 0) break;
                    if (item == null || item.itemId == -1) continue;
                    
                    int currentCount = selectedItemIdCounts.GetValueOrDefault(item.itemId, 0);
                    if (currentCount < 2)
                    {
                        selectedItems.Add(item);
                        selectedItemIdCounts[item.itemId] = currentCount + 1;
                        remainingCount--;
                    }
                }
            }

            return selectedItems;
        }

        private bool AddItemsFromList(List<ItemData> targetList, List<ItemData> sourceList, int count, Dictionary<int, int> itemIdCounts)
        {
            int added = 0;
            if (count <= 0)
            {
                return false;
            }
            foreach (var item in sourceList)
            {
                if (item == null || item.itemId == -1) continue;
                
                int currentCount = itemIdCounts.GetValueOrDefault(item.itemId, 0);
                if (currentCount < 2)
                {
                    targetList.Add(item);
                    itemIdCounts[item.itemId] = currentCount + 1;
                    added++;
                }
                if (added >= count) return true;
            }

            return false;
        }


        private int CheckCase()
        {
            int caseToGet = 0;
            switch (_trackingData.levelType)
            {
                case LevelType.Easy:
                    caseToGet = 1;
                    break;
                case LevelType.Normal:
                    if (_trackingData.lastLevelUsedBooster > 3 || _trackingData.last2LevelUsedBooster > 4)
                    {
                        caseToGet = 2;
                    }
                    else if (_trackingData.last2LevelUsedBooster <= 0)
                    {
                        caseToGet = 3;
                    }
                    else
                    {
                        caseToGet = 4;
                    }

                    break;
                case LevelType.Hard:
                    if (_trackingData.lastLevelUsedBooster > 3 || _trackingData.last2LevelUsedBooster > 4)
                    {
                        caseToGet = 5;
                    }
                    else if (_trackingData.last2LevelUsedBooster <= 0)
                    {
                        caseToGet = 6;
                    }
                    else
                    {
                        caseToGet = 7;
                    }

                    break;
                case LevelType.SuperHard:
                    if (_trackingData.lastLevelUsedBooster > 3 || _trackingData.last2LevelUsedBooster > 4)
                    {
                        caseToGet = 8;
                    }
                    else if (_trackingData.last2LevelUsedBooster <= 0)
                    {
                        caseToGet = 9;
                    }
                    else
                    {
                        caseToGet = 10;
                    }

                    break;
            }

            return caseToGet;
        }

        private bool CheckCaseTarget(int caseToGet)
        {
            return false;
        }

        private bool CheckSatisfyCase(int caseToGet)
        {
            switch (caseToGet)
            {
                case 1:
                    return LogicBoardManager.Instance
                        .WaitingQueueManager
                        .CurrentSlot<WaitingSlot>()
                        .Count(x => x.CurrentFoodBox.Id == -1) >= 3;

                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                case 8:
                case 9:
                case 10:
                    return LogicBoardManager.Instance.RequirementSlotsInstance.WaitSlots.Count
                           < InGameManager.Instance.TotalRequirementCount * 0.8f;

                case 11:
                    return LogicBoardManager.Instance.RequirementSlotsInstance.WaitSlots.Count
                           < InGameManager.Instance.TotalRequirementCount * 0.8f
                        && LogicBoardManager.Instance
                            .WaitingQueueManager
                            .CurrentSlot<WaitingSlot>()
                            .Count(x => x.CurrentFoodBox.Id == -1) <= 2;

                default:
                    return false;
            }
        }
    }

    public class DynamicVersion3TrackingData
    {
        public LevelType levelType;
        public int       lastLevelUsedBooster;
        public int       last2LevelUsedBooster;
    }

    public class StrategyGetItemStatistic
    {
        public float truePositiveRate;
        public float falsePositiveRate;
        public float trueNegativeRate;
        public float falseNegativeRate;
    }
}