namespace Game.Gameplay.Manager
{
    using System.Collections.Generic;
    using Game.Gameplay.Base;
    using Game.Gameplay.Item;
    using Game.Manager;
    
    public class InteractionBlocker : SingletonObject<InteractionBlocker>
    {
        private bool _isBlocked;
        private HashSet<int> _whitelistedItemIds;
        private HashSet<IBlockable> _whitelistedItems;

        public InteractionBlocker()
        {
            _whitelistedItemIds = new HashSet<int>();
            _whitelistedItems = new HashSet<IBlockable>();
        }

        public void BlockAllInteractions()
        {
            _isBlocked = true;
            _whitelistedItemIds.Clear();
            _whitelistedItems.Clear();
        }

        public void BlockInteractionsWithWhitelist(List<int> allowedItemIds)
        {
            _isBlocked = true;
            _whitelistedItemIds.Clear();
            if (allowedItemIds != null)
            {
                foreach (var id in allowedItemIds)
                {
                    _whitelistedItemIds.Add(id);
                }
            }
        }

        public void BlockInteractionsWithWhitelist(List<IBlockable> allowedItems)
        {
            _isBlocked = true;
            _whitelistedItemIds.Clear();
            _whitelistedItems.Clear();
            if (allowedItems != null)
            {
                foreach (var item in allowedItems)
                {
                    if (item != null)
                    {
                        _whitelistedItems.Add(item);
                    }
                }
            }
        }

        public void UnblockAllInteractions()
        {
            _isBlocked = false;
            _whitelistedItemIds.Clear();
            _whitelistedItems.Clear();
        }

        public bool CanInteract(IBlockable item)
        {
            if (item == null) return false;
            
            if (InGameManager.Instance != null && InGameManager.Instance.LevelState != 0)
            {
                return false;
            }
            
            if (!_isBlocked) return true;

            if (item is ABaseItemController itemController)
            {
                if (_whitelistedItemIds.Count > 0)
                {
                    return _whitelistedItemIds.Contains(itemController.ItemId);
                }
            }

            if (_whitelistedItems.Count > 0)
            {
                return _whitelistedItems.Contains(item);
            }

            return false;
        }
    }
}

