namespace Game.Gameplay.WaitingQueue
{
    using System;

    using System.Collections.Generic;
    using System.Linq;
    using Game.Gameplay.Booster;

    using Game.Gameplay.Collecting;
    using Game.Scripts.Level;
    using UnityEngine;

    public class WaitingSlotsManager : IQueueManager
    {
        private List<WaitingSlot> _currentSlots;
        private IQueueManager _requirementManager;

        public WaitingSlotsManager(SlotList slotListData, IQueueManager requirementManager, Transform parent)
        {
            _currentSlots = new List<WaitingSlot>();
            _requirementManager = requirementManager;
            Initialize(slotListData, parent);
        }

        public void Reset()
        {
            foreach (var slot in _currentSlots)
            {
                slot.Reset();
            }

            FridgeAnimController.Instance.Reset();
            _currentSlots.Clear();
        }

        private void Initialize(SlotList slotListData, Transform parent)
        {

            Debug.Log("slot");
            int showedSlotCount = slotListData.showedSlots;
            for (int i = 0; i < showedSlotCount; i++)
            {
                int slotIndex = i > slotListData.listSlots.Count ? slotListData.listSlots.Count - 1 : i;

                if(slotListData.listSlots.Count <= 0) continue;

                var slotData = slotListData.listSlots[slotIndex];
                var newSlot = new WaitingSlot(slotData, parent);
                _currentSlots.Add(newSlot);
            }
        }

        public ISlot GetMatchSlot(int itemId)
        {
            return _currentSlots.Find(x => x.CanReceive());
        }

        public FoodBox MatchBoxOnAnySlot(int itemId)
        {
            var fridgeMatch = (FridgeAnimController.Instance as IFridgeStorage)?.ReleaseStoredFoodBox(itemId);
            if (fridgeMatch != null)
            {
                return fridgeMatch;
            }

            var currentSlotIndex = _currentSlots.FindIndex(x => x.CurrentFoodBox != null && x.CurrentFoodBox.Id == itemId && x.CurrentFoodBox.IsReady);
            if (currentSlotIndex == -1)
            {
                return null;
            }

            var currentFoodBox = _currentSlots[currentSlotIndex]?.CurrentFoodBox;
            _currentSlots[currentSlotIndex].ShowNewFoodBox();
            return currentFoodBox;
        }

        public void DistributeSlot(ISlot slot, FoodBox foodBox)
        {
            if (slot is WaitingSlot waitingSlot)
            {
                waitingSlot.Receive(foodBox);

                var matchingRequirementSlot = _requirementManager?.GetMatchSlot(foodBox.Id);
                if (matchingRequirementSlot != null)
                {
                    _requirementManager.DistributeSlot(matchingRequirementSlot, foodBox);
                }
            }
        }

        public List<T> CurrentSlot<T>() where T : ISlot
        {
            return _currentSlots.Cast<T>().ToList();
        }

        public bool StoreAllDishesInFridge()
        {
            int index = 0;
            foreach (var slot in _currentSlots)
            {
                
                if (FridgeAnimController.Instance.FoodBoxes.Contains(slot.CurrentFoodBox))
                {
                    continue;
                }
                if (slot.CurrentFoodBox != null && slot.CurrentFoodBox.Id != -1 && slot.CurrentFoodBox.IsReady)
                {
                    var foodBox = slot.CurrentFoodBox;
                    FridgeAnimController.Instance.ReceiveFoodBox(foodBox, 0.2f + 0.1f * index++, () =>
                    {
                        slot.ShowNewFoodBox();
                    });
                }
            }

            return index > 0;
        }

        public void StoreDishesInFridge(int numberOfDishes, Action onComplete = null)
        {
            int index          = 0;
            int completedCount = 0;
            int tmp            = 0;
            foreach (var currentSlot in _currentSlots)
            {
                if (currentSlot != null && currentSlot.CurrentFoodBox.Id != -1)
                {
                    tmp += 1;
                }
            }
            int count = Mathf.Min(numberOfDishes, tmp);
            if (count <= 0)
            {
                onComplete?.Invoke();
                return;
            }
            foreach (var slot in _currentSlots)
            {
                if (slot.CurrentFoodBox != null && slot.CurrentFoodBox.Id != -1)
                {
                    var foodBox = slot.CurrentFoodBox;
                    int currentIndex = index++;
                    FridgeAnimController.Instance.ReceiveFoodBox(foodBox, 0.2f + 0.1f * currentIndex, () =>
                    {
                        slot.ShowNewFoodBox(() =>
                        {
                            completedCount++;
                            if (completedCount >= count)
                            {
                                onComplete?.Invoke();
                            }
                        });
                    });
                    if (index >= count) break;
                }
            }
        }
    }

    public interface IFridgeStorage
    {
        FoodBox ReleaseStoredFoodBox(int itemId);
    }
}