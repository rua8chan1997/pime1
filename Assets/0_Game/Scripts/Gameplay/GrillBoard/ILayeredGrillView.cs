namespace Game.Gameplay.GrillBoard
{
    using System.Collections.Generic;
    using Game.Gameplay.Item;

    public interface ILayeredGrillView : IGrillAdapter
    {
        int WaitDishCount { get; }
        void InitializeWaitDishes(int count);
        void AddItemToWaitDish(int waitDishIndex, int slot, ABaseItemController itemController);
        Dictionary<int, ABaseItemController> GetTopWaitDishItemsBySlot();
        Dictionary<int, ABaseItemController> GetWaitDishItemsBySlot(int waitDishIndex);
        void RemoveTopWaitDish();
        void RemoveBottomWaitDishes(int count);
        void UpdateActiveStates();
    }
}

