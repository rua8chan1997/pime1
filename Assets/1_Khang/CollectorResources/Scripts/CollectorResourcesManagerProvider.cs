public class CollectorResourcesManagerProvider : CollectorResourcesManager
{
    protected override void AddCache(int itemType, int value)
    {
    }

    protected override void RemoveCache(int itemType, int value)
    {
    }
    public int GetCacheValue(int itemType)
    {
     
                return 0;
    }
    public enum CollectItemType
    {
        Coin = 0,
        Star = 1,
    }
}
