using System;
using DG.Tweening;
using UnityEngine;

public class CollectItemProvider : CollectItemBase
{
    [Header("temCustom")]
    [SerializeField] private CollectorResourcesManagerProvider.CollectItemType itemType;
    [SerializeField] private int playDesFxInterval = 3;
        
    [SerializeField] private DesFx desFxPrefab;
    [Header("AUDIO")]
    [SerializeField] private SoundPool soundPool;
    [SerializeField] private AudioClip explodeSound;
    public override int GetCollectItemType()
    {
        return (int)itemType;
    }
    public override Tween CollectTween(int value, Transform startTransform, Transform desTransform, Action<int> onItemArrived, out float duration)
    {
        int playDesFxIntervalCount = 0;
        onItemArrived += (value) =>
        {
            var playDesFx = playDesFxInterval <= 0 || playDesFxIntervalCount++ % playDesFxInterval == 0;
            if (playDesFx) PlayFx((desTransform??this.desItemTransform).position);
            var poppingObject = (desTransform??this.desItemTransform).GetComponent<PoppingObject>();
            if (poppingObject) poppingObject.PlayPopping();
            if (soundPool != null) soundPool.PlaySound(explodeSound, 0.1f);
        };
        return base.CollectTween(value, startTransform, desTransform, onItemArrived, out duration);
    }
    void PlayFx(Vector3 position)
    {
        var fx = Instantiate(desFxPrefab, collectItemParent);
        fx.transform.position = position;
        fx.gameObject.SetActive(true);
        fx.Play();
    }
}
