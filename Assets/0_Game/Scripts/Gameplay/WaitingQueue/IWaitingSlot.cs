namespace Game.Gameplay.WaitingQueue
{
    using System.Collections.Generic;
    using Game.Gameplay.Collecting;
    using Game.Gameplay.Item;
    using UnityEngine.Events;

    public interface IWaitingSlot : ISlot 
    {
        int SlotId { get; }
    }
    
    public interface IWaitingSlotMechanic
    {
        string MechanicName { get; }
        bool   CanCollectItem(IWaitingSlot requirementSlot);
        void   ReceiveItem(List<ABaseItemController> items, UnityAction onComplete);
        void   Reset();
    }
}