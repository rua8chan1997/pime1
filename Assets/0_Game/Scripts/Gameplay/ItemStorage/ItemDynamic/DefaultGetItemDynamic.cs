namespace Game.Manager.ItemStorage.ItemDynamic
{
    using System.Collections.Generic;
    using Game.Scripts.Level;

    public class DefaultGetItemDynamic : IItemGetDynamic
    {
        public bool CanUseGetItemDynamic()
        {
            return false;
        }
        public List<ItemData> GetItems(string grillId, int count, List<ItemData> remainingItems, LogicBoardManager currentBoard)
        {
            throw new System.NotImplementedException();
        }
    }
}