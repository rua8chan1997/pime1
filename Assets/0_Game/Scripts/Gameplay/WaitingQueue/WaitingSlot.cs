namespace Game.Gameplay.WaitingQueue
{
    using System.Collections.Generic;
    using Game.Gameplay.Collecting;
    using Game.Gameplay.Item;
    using Game.Gameplay.Utilities;
    using Game.Scripts.Level;
    using UnityEngine;
    using UnityEngine.Events;

    public class WaitingSlot : IWaitingSlot
    {
        private readonly int _slotId;
        private readonly WaitingSlotMechanic _mechanic;
        private readonly SlotData _slotData;

        public ISlotView View => _mechanic.View;
        public int SlotId => _slotId;
        public FoodBox CurrentFoodBox => _mechanic.CurrentFoodBox;

        public WaitingSlot(SlotData slotData, Transform parent)
        {
            _slotData = slotData;
            _mechanic = GameplayFactory.CreateWaitingSlotMechanic(slotData, parent);
            _slotId = slotData.slotId;
        }

        public bool CanReceive()
        {
            return _mechanic.CanCollectItem(this);
        }

        public void Receive(FoodBox foodBox)
        {
            throw new System.NotImplementedException("WaitingSlotMechanic should not receive FoodBox");
        }

        public void Receive(List<ABaseItemController> items, UnityAction onComplete = null)
        {
            _mechanic.ReceiveItem(items, onComplete);
        }

        public void ShowNewFoodBox(System.Action onComplete = null)
        {
            _mechanic.ClearItem(onComplete);
        }

        public void Reset()
        {
            _mechanic.Reset();
        }
    }
}