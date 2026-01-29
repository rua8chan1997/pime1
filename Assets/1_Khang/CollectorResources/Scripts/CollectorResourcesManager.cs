using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public abstract class CollectorResourcesManager : MonoBehaviour
{
    [Header("SEQUENTIAL")] 
    [SerializeField] protected List<CollectItemBase> sequentialCollectItemList;
    [SerializeField] protected float delayToPlay = 0.5f;
    [SerializeField] protected float delayIntervalMax = .75f;
    protected Sequence CollectSequential;
    
    public virtual void StartPlaySequentialCollectItems(Dictionary<int, int> collectItemValueDic, Action onComplete)
    {
        CollectSequential?.Kill();
        CollectSequential = DOTween.Sequence();

        if (collectItemValueDic == null || sequentialCollectItemList == null)
        {
            onComplete?.Invoke();
            return;
        }

        Dictionary<int, int> releasedFlyItemValueDic = new Dictionary<int, int>();

        var playAtTime = delayToPlay;
        foreach (var flyItem in sequentialCollectItemList)
        {
            var itemType = flyItem.GetCollectItemType();
            if (flyItem != null && collectItemValueDic.TryGetValue(itemType, out var cacheValue) && cacheValue > 0)
            {
                releasedFlyItemValueDic[itemType] = 0;
                CollectSequential
                    .Insert(playAtTime, flyItem.CollectTween(cacheValue, null, null, (value) =>
                    {
                        releasedFlyItemValueDic[itemType] += value;
                        RemoveCache(itemType, value);
                    }, out var duration)
                    .OnComplete(() =>
                    {
                        int remainingValue = cacheValue - releasedFlyItemValueDic[itemType];
                        releasedFlyItemValueDic[itemType] += remainingValue;
                        RemoveCache(itemType, remainingValue);
                    }))
                    ;
                playAtTime += Mathf.Min(duration, delayIntervalMax);
            }
        }

        CollectSequential
            .OnComplete(() =>
            {
                onComplete?.Invoke();
            })
            .OnKill(() =>
            {
                foreach (var itemCache in collectItemValueDic)
                {
                    if (releasedFlyItemValueDic.TryGetValue(itemCache.Key, out var value))
                        RemoveCache(itemCache.Key, itemCache.Value - value);
                    else
                        RemoveCache(itemCache.Key, itemCache.Value);
                }
            })
            ;
    }

    protected virtual void OnDisable()
    {
        CollectSequential?.Kill();
    }

    protected abstract void AddCache(int itemType, int value);

    protected abstract void RemoveCache(int itemType, int value);
}
