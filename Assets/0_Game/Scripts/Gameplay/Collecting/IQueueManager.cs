namespace Game.Gameplay.Collecting
{
    using System.Collections.Generic;
    using Game.Gameplay.Item;
    using UnityEngine;
    using UnityEngine.Events;

    public interface IQueueManager
    {
         ISlot GetMatchSlot(int itemId);
         FoodBox MatchBoxOnAnySlot(int itemId);
         void DistributeSlot(ISlot slot, FoodBox foodBox);
         List<T> CurrentSlot<T>() where T : ISlot;
         void Reset();
    }

    public interface ISlot
    {
         ISlotView View { get; }
         void Receive(List<ABaseItemController> items, UnityAction onComplete = null);
         void Receive(FoodBox foodBox);
    }

    public interface ISlotView
    {
         void Receive(List<ABaseItemController> items, UnityAction onComplete = null);
         void Receive(FoodBox foodBox);
         Transform Transform { get; }
         void PlayPopAnimation(System.Action onComplete);
         void PlayPushAnimation(Vector3 startPosition, int siblingIndex, System.Action onComplete);
    }
}