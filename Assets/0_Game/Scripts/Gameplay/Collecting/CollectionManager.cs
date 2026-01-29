namespace Game.Gameplay.Collecting
{
    using System.Collections.Generic;
    using System.Linq;
    using Falcon.Helpers.EventBus;
    using Game.Events;
    using Game.Gameplay.Item;
    using Game.Gameplay.RequirementQueue;
    using Game.Gameplay.Utilities;
    using Game.Gameplay.WaitingQueue;
    using Game.Manager;
    using UnityEngine;

    public class CollectionManager : SingletonObject<CollectionManager>
    {
        public IQueueManager RequirementQueueManager => LogicBoardManager.Instance.RequirementQueueManager;
        public IQueueManager WaitingQueueManager => LogicBoardManager.Instance.WaitingQueueManager;

        private List<ABaseItemController> _pendingItems = new List<ABaseItemController>();

        public void CollectItem(int itemId, List<ABaseItemController> items)
        {
            var matchSlot = GetMatchRequirementSlot(itemId);
            if (matchSlot != null)
            {
                LogicBoardManager.Instance.RequirementSlotsInstance?.CollectSlotItems(matchSlot as IRequirementSlot, items);
                GameEvent<ItemMatchedSignal>.Emit(GameEventConst.ITEM_MATCHED
                    , new ItemMatchedSignal() { ItemId = itemId, Position = items[0].Container.Trans.position, RequireMatched = true });
            }
            else
            {
                matchSlot = GetMatchWaitingSlot(itemId);
                if (matchSlot != null)
                {
                    int freeSlotsCount = CountFreeWaitingSlots();
                    
                    if (freeSlotsCount == 1)
                    {
                        if (PredictCanAvoidLose())
                        {
                            matchSlot.Receive(items, LogicBoardManager.Instance.RequirementSlotsInstance.CheckMatchSlotOnWaitingAndClaim);
                            GameEvent<ItemMatchedSignal>.Emit(GameEventConst.ITEM_MATCHED
                                , new ItemMatchedSignal() { ItemId = itemId, Position = items[0].Container.Trans.position, RequireMatched = false });
                        }
                        else
                        {
                            Debug.Log("[LOSE] Last waiting slot filled, no requirement will pop to free space");
                            InGameManager.Instance.LevelState = 1;
                            matchSlot.Receive(items, () =>
                            {
                                GameEvent<LoseGameSignal>.Emit(GameEventConst.LOSE_GAME, new LoseGameSignal()
                                {
                                    loseReason = "OUT_OF_WAITING_QUEUE"
                                });
                                GameEvent<ContinueGameSignal>.Register(GameEventConst.CONTINUE_GAME, OnContinueGame, null);
                            });
                            GameEvent<ItemMatchedSignal>.Emit(GameEventConst.ITEM_MATCHED
                                , new ItemMatchedSignal() { ItemId = itemId, Position = items[0].Container.Trans.position, RequireMatched = false });
                        }
                    }
                    else
                    {
                        matchSlot.Receive(items, LogicBoardManager.Instance.RequirementSlotsInstance.CheckMatchSlotOnWaitingAndClaim);
                        GameEvent<ItemMatchedSignal>.Emit(GameEventConst.ITEM_MATCHED
                            , new ItemMatchedSignal() { ItemId = itemId, Position = items[0].Container.Trans.position, RequireMatched = false });
                    }
                }
                else
                {
                    if (PredictCanAvoidLose())
                    {
                        var lastSlot = GetLastAvailableWaitingSlot();
                        if (lastSlot != null)
                        {
                            lastSlot.Receive(items, LogicBoardManager.Instance.RequirementSlotsInstance.CheckMatchSlotOnWaitingAndClaim);
                            GameEvent<ItemMatchedSignal>.Emit(GameEventConst.ITEM_MATCHED
                                , new ItemMatchedSignal() { ItemId = itemId, Position = items[0].Container.Trans.position, RequireMatched = false });
                        }
                        else
                        {
                            Debug.Log("[LOSE] No waiting slot available, predict true but lastSlot is null");
                            InGameManager.Instance.LevelState = 1;
                            foreach (var item in items)
                            {
                                item.Dispose();
                            }
                            GameEvent<LoseGameSignal>.Emit(GameEventConst.LOSE_GAME, new LoseGameSignal()
                            {
                                loseReason = "OUT_OF_WAITING_QUEUE"
                            });
                            GameEvent<ContinueGameSignal>.Register(GameEventConst.CONTINUE_GAME, OnContinueGame, null);
                        }
                    }
                    else
                    {
                        Debug.Log("[LOSE] No waiting slot available, predict false - will lose");
                        InGameManager.Instance.LevelState = 1;
                        _pendingItems.AddRange(items);
                        
                        var lastSlot = GetLastAvailableWaitingSlot();
                        if (lastSlot != null)
                        {
                            lastSlot.Receive(items, () =>
                            {
                                GameEvent<LoseGameSignal>.Emit(GameEventConst.LOSE_GAME, new LoseGameSignal()
                                {
                                    loseReason = "OUT_OF_WAITING_QUEUE"
                                });
                                GameEvent<ContinueGameSignal>.Register(GameEventConst.CONTINUE_GAME, OnContinueGame, null);
                            });
                            GameEvent<ItemMatchedSignal>.Emit(GameEventConst.ITEM_MATCHED
                                , new ItemMatchedSignal() { ItemId = itemId, Position = items[0].Container.Trans.position, RequireMatched = false });
                        }
                        else
                        {
                            foreach (var item in items)
                            {
                                item.Dispose();
                            }
                            GameEvent<LoseGameSignal>.Emit(GameEventConst.LOSE_GAME, new LoseGameSignal()
                            {
                                loseReason = "OUT_OF_WAITING_QUEUE"
                            });
                            GameEvent<ContinueGameSignal>.Register(GameEventConst.CONTINUE_GAME, OnContinueGame, null);
                        }
                    }
                }
            }
        }

        public void Reset()
        {
            foreach (var pendingItem in _pendingItems)
            {
                pendingItem.Dispose();
            }
            _pendingItems.Clear();
        }

        private void OnContinueGame(ContinueGameSignal signal)
        {
            if (signal.loseReasons.Contains("OUT_OF_WAITING_QUEUE"))
            {
                DestroyFoodBoxesAndUpdateProgress(2);
            }

            GameEvent<ContinueGameSignal>.Unregister(GameEventConst.CONTINUE_GAME, OnContinueGame, null);

            InGameManager.Instance.LevelState = 0;
        }

        private void DestroyFoodBoxesAndUpdateProgress(int numberOfBoxes)
        {
            var waitingSlotsManager = WaitingQueueManager as WaitingSlotsManager;
            if (waitingSlotsManager == null) return;

            var requirementSlotsManager = RequirementQueueManager as RequirementSlotsManager;
            if (requirementSlotsManager == null) return;

            var slots = waitingSlotsManager.CurrentSlot<WaitingSlot>();
            var processedCount = 0;

            foreach (var slot in slots)
            {
                if (processedCount >= numberOfBoxes) break;
                if (slot.CurrentFoodBox == null || slot.CurrentFoodBox.Id == -1) continue;

                var foodBox = slot.CurrentFoodBox;
                int itemId = foodBox.Id;
                float delayTime = 0.4f + processedCount * 0.1f;

                requirementSlotsManager.ForceRemoveIdNotShow(itemId);
                requirementSlotsManager.RefreshRequirementProgress();

                DG.Tweening.DOVirtual.DelayedCall(delayTime, () =>
                {
                    if (foodBox == null) return;
                    
                    var offScreenPosition = GetOffScreenPosition(foodBox.transform.position);
                    foodBox.MoveToTarget(offScreenPosition, 0.5f, 0, 0.7f, () =>
                    {
                        FoodBoxSpawnService.Instance.Return(foodBox);
                    });
                    
                    slot.ShowNewFoodBox();
                });

                processedCount++;
            }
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

        private bool PredictCanAvoidLose()
        {
            var requirementSlotsManager = LogicBoardManager.Instance.RequirementSlotsInstance as RequirementSlotsManager;
            if (requirementSlotsManager == null) return false;

            int slotsWillPop = requirementSlotsManager.CurrentSlots
                .Count(x => x != null && (x.IsCollected || x.IsPopping));

            if (slotsWillPop == 0) return false;

            var nextRequirementSlots = requirementSlotsManager.WaitSlots.Take(slotsWillPop).ToList();

            var waitingSlotsManager = WaitingQueueManager as WaitingSlotsManager;
            if (waitingSlotsManager == null) return false;

            var waitingSlots = waitingSlotsManager.CurrentSlot<WaitingSlot>();
            
            foreach (var nextSlot in nextRequirementSlots)
            {
                if (nextSlot == null) continue;
                
                int nextSlotItemId = nextSlot.RequirementSlotData.itemId;
                bool hasMatch = waitingSlots.Any(ws => 
                    ws.CurrentFoodBox != null && 
                    ws.CurrentFoodBox.Id == nextSlotItemId && 
                    ws.CurrentFoodBox.IsReady);

                if (hasMatch)
                {
                    return true;
                }
            }

            return false;
        }

        private ISlot GetLastAvailableWaitingSlot()
        {
            var waitingSlotsManager = WaitingQueueManager as WaitingSlotsManager;
            if (waitingSlotsManager == null) return null;

            var slots = waitingSlotsManager.CurrentSlot<WaitingSlot>();
            
            foreach (var slot in slots)
            {
                if (slot.CanReceive())
                {
                    return slot;
                }
            }

            return null;
        }

        private int CountFreeWaitingSlots()
        {
            var waitingSlotsManager = WaitingQueueManager as WaitingSlotsManager;
            if (waitingSlotsManager == null) return 0;

            var slots = waitingSlotsManager.CurrentSlot<WaitingSlot>();
            return slots.Count(s => s.CanReceive());
        }

        private ISlot GetMatchRequirementSlot(int itemId) { return RequirementQueueManager.GetMatchSlot(itemId); }

        private ISlot GetMatchWaitingSlot(int itemId) { return WaitingQueueManager?.GetMatchSlot(itemId); }
    }
}