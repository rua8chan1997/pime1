namespace Game.Manager.ItemStorage
{
    using System;
    using Game.Manager.ItemStorage.ItemDynamic;

    public static class ItemStorageFactory
    {
        public static IItemStorageStrategy CreateStrategy(int version)
        {
            switch (version)
            {
                case 0:
                    return new DictionaryItemStorageStrategy();

                case 1:
                    return new QueueItemStorageStrategy();

                default:
                    throw new Exception("Item Storage Strategy not support version " + version);
            }
        }

        public static IItemGetDynamic CreateItemGetDynamic(int version)
        {
            switch (version)
            {
                case 0:
                    return new DefaultGetItemDynamic();

                case 3:
                    return new GetDynamicItemVersion3();

                default:
                    throw new Exception("Get Item Dynamic not support version " + version);
            }
        }
    }
}