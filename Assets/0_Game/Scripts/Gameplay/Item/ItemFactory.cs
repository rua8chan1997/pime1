namespace Game.Gameplay.Item
{
    using System.Collections.Generic;
    using Game.Gameplay.Utilities;
    using Game.Scripts.Level;
    using Game.Manager;

    public static class ItemFactory
    {
        private static Dictionary<MechanicType, BaseItemView> cachedItemPrefabs = new Dictionary<MechanicType, BaseItemView>();

        public static ABaseItemController CreateItem(ItemData data) { return CreateFactoryItem(data); }

        private static ABaseItemController CreateFactoryItem(ItemData data)
        {
            var viewInstance = CreateItemView(data);
            if (viewInstance == null)
            {
                return null;
            }
            
            viewInstance.Init();
            var mechanic   = GameplayFactory.CreateItemMechanic(data);
            var controller = GameplayFactory.CreateItemController(data, mechanic, viewInstance);

            LogicBoardManager.Instance.RegisterItem(controller);

            return controller;
        }

        private static BaseItemView CreateItemView(ItemData data)
        {
            if (data?.mechanicData == null)
            {
                return null;
            }

            cachedItemPrefabs.TryGetValue(data.mechanicData.mechanicType, out var view);
            if (view == null)
            {
                var prefab = AssetLoadingManager.GetPrefab($"Items/{data.mechanicData.mechanicType.ToString()}");
                if (prefab == null)
                {
                    return null;
                }
                
                view = prefab.GetComponent<BaseItemView>();
                if (view == null)
                {
                    return null;
                }
                
                cachedItemPrefabs.Add(data.mechanicData.mechanicType, view);
            }

            var viewInstance = GameManagerLucNN.ins.Rent(view.gameObject).GetComponent<BaseItemView>();
            viewInstance.OnDispose();
            viewInstance.gameObject.SetActive(true);
            
            if (viewInstance.SpriteRenderer != null && data.mechanicData.mechanicType != MechanicType.Pestle)
            {
                viewInstance.SpriteRenderer.sprite = AssetLoadingManager.GetSprite(data.itemId);
            }

            return viewInstance;
        }
    }
}