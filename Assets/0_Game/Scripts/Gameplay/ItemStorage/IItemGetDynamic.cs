namespace Game.Manager.ItemStorage
{
    using System.Collections.Generic;
    using Game.Scripts.Level;

    public interface IItemGetDynamic
    {
        bool           CanUseGetItemDynamic();
        List<ItemData> GetItems(string grillId, int count, List<ItemData> remainingItems, LogicBoardManager currentBoard);
    }
}