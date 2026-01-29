namespace Game.Gameplay.RequirementQueue
{
    using System;
    using System.Collections.Generic;
    using Game.Gameplay.Collecting;
    using Game.Gameplay.Item;
    using Game.Gameplay.Utilities;
    using Game.Scripts.Level;
    using UnityEngine;
    using UnityEngine.Events;

    public class RequirementSlot : IRequirementSlot
    {
        public int SlotId { get; }
        public bool IsCollected { get; set; }
        public bool IsPopping { get; set; }
        public RequirementSlotData RequirementSlotData { get; set; }
        public MechanicData MechanicData { get; set; }
        public event Action<IRequirementSlot> OnRequirementReceived;
        public event Action<RequirementSlotData> OnRequirementCleared;
        public ISlotView View => _mechanic.View;

        private IRequirementSlotMechanic _mechanic;

        public RequirementSlot(int slotId, RequirementSlotData data, Transform parent)
        {
            SlotId = slotId;
            RequirementSlotData = data;
            MechanicData = data.mechanicData;
            _mechanic = GameplayFactory.CreateRequirementSlotMechanic(data, parent, OnReceiveComplete);
        }

        public bool CanReceive(FoodBox foodBox)
        {
            return foodBox != null && !IsCollected && foodBox.Id == RequirementSlotData.itemId &&
                   _mechanic.CanCollectItem(this, RequirementSlotData);
        }

        public void Receive(FoodBox foodBox)
        {
            if (IsCollected || !CanReceive(foodBox)) return;
            IsCollected = true;
            IsPopping = true;
            _mechanic.CollectItem(this, RequirementSlotData);
            View.Receive(foodBox);
        }

        public void Receive(List<ABaseItemController> items, UnityAction onComplete = null)
        {
            if (IsCollected || items == null || items.Count == 0) return;
            IsCollected = true;
            IsPopping = true;
            _mechanic.CollectItem(this, RequirementSlotData);
            View.Receive(items, onComplete);
        }
        
        public void Reset()
        {
            OnRequirementReceived = null;
            OnRequirementCleared  = null;
            IsCollected           = false;
            IsPopping             = false;
            _mechanic.Reset();
        }

        private void OnReceiveComplete()
        {
            OnRequirementReceived?.Invoke(this);
        }

        public void PlayPopAnimation(Action onComplete, bool isLastSlot = false)
        {
            View.PlayPopAnimation(() =>
            {
                IsPopping = false;
                onComplete?.Invoke();
            });
        }

        public void PlayPushAnimation(Vector3 startPosition, int siblingIndex, Action onComplete)
        {
            View.PlayPushAnimation(startPosition, siblingIndex, onComplete);
        }
    }
}