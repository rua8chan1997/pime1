using System;
using System.Collections.Generic;
using DG.Tweening;
 
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

public abstract class CollectItemBase : MonoBehaviour
{
    [SerializeField] protected CanvasGroup collectItemPrefab;
    [SerializeField] protected Transform collectItemParent;
    [Space(10)]
    [SerializeField] protected Transform startItemTransform;
    [SerializeField] protected Transform desItemTransform;
    [Space(10)]
    [SerializeField] protected Animator amountAnimator;
    [SerializeField] protected TextMeshProUGUI amountTmp;
    [Space(10)]
    [SerializeField] protected CollectType collectType;
    [SerializeField] protected int maxDisplay = 15;
    [SerializeField] protected float spawnInterval = 0.05f;
    [SerializeField] protected float spawnDuration = 0.2f;
    [SerializeField] protected float idleDuration = 0.1f;
    [SerializeField] protected float flyDuration = 0.75f;
    [Space(10)]
    [SerializeField] protected Vector2 randomSpawnRangeMin;
    [SerializeField] protected Vector2 randomSpawnRangeMax;
    [SerializeField] protected Vector2 offset;
    [SerializeField] protected AnimationCurve flyAnimCurve;
    [SerializeField] protected Vector2 A = new Vector2(0, 0.5f);
    [SerializeField] protected Vector2 B = new Vector2(-0.1f, 0f);
    [Space(10)] 
    [SerializeField] protected UnityEvent onItemArrivedEvent;
    [SerializeField] protected UnityEvent onAllItemArrivedEvent;
    [Space(10)] 
    [SerializeField] protected string amountToastFormat = "+{VALUE}";
    [Space(10)] 
    [SerializeField] protected float fadeOutDistance = 120f; // ~ 2x icon size
    
    //protected Transform _startTransCache, _desTransCache;
    protected List<GameObject> _itemList = new List<GameObject>();
        
    public abstract int GetCollectItemType();
    private void ClearAll()
    {
        if (_itemList != null)
        {
            for (int i = 0; i < _itemList.Count; i++)
            {
                if (_itemList[i] != null)
                {
                    Destroy(_itemList[i].gameObject);
                }
            }
        }
        _itemList = new List<GameObject>();
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <param name="startTransform"></param>
    /// <param name="desTransform"></param>
    /// <param name="onItemArrived">Action call sau khi mỗi item bay đến đich, value đại diện cho mỗi item được làm tròn int</param>
    /// <returns></returns>
     
    public virtual Tween CollectTween(int value, Transform startTransform, Transform desTransform, Action<int> onItemArrived, out float duration)
    {
        Sequence seq = DOTween.Sequence();
        int displayAmount = Mathf.Min(value, maxDisplay);
        int valueIncreasePerItem = value / displayAmount;
        collectItemPrefab.gameObject.SetActive(false);
        _itemList = new List<GameObject>();
        for (int i = 0; i < displayAmount; i++)
        {
            var item = Instantiate(collectItemPrefab, collectItemParent);
            item.transform.position = (startTransform?? this.startItemTransform).position;
            _itemList.Add(item.gameObject);
            
            seq
                .InsertCallback(spawnInterval * i, () => item.gameObject.SetActive(true))
                .Insert(spawnInterval * i, AppearAndMoveToDes(item, desTransform?? this.desItemTransform, () =>
                { 
                    onItemArrived?.Invoke(valueIncreasePerItem);
                    onItemArrivedEvent?.Invoke();
                }))
                ;
        }

        seq
            .InsertCallback(_itemList.Count * spawnInterval + spawnDuration + idleDuration + flyDuration, () =>
            {
                onAllItemArrivedEvent?.Invoke();
                if (amountTmp != null)
                {
                    amountTmp.text = amountToastFormat.Contains("{VALUE}")? amountToastFormat.Replace("{VALUE}", value.ToString()) :$"+{value}";
                }
                if (amountAnimator != null)
                {
                    amountAnimator.transform.position = (desTransform??this.desItemTransform).position;
                    amountAnimator.Play("Show", 0, 0);
                }
            })
            .SetUpdate(true);
        
        seq.OnKill(ClearAll);
        duration = seq.Duration();
        return seq;
    }

    protected virtual Tween AppearAndMoveToDes(CanvasGroup item, Transform desTransform, Action onItemArrived)
    {
        Sequence seq = DOTween.Sequence();

        item.transform.localPosition += (Vector3)offset;
        item.alpha = 1f;
        //item.transform.localScale = Vector3.zero;

        Vector3 randomOffset = new Vector3(
            Random.Range(randomSpawnRangeMin.x, randomSpawnRangeMax.x),
            Random.Range(randomSpawnRangeMin.y, randomSpawnRangeMax.y),
            0f
        );
        // Spawn animation
        seq.Insert(0, item.transform.DOLocalMove(randomOffset, spawnDuration).SetRelative(true));
        // Idle delay
        seq.AppendInterval(idleDuration);
        // Fly animation 
        float elapsed = 0f;
        seq.Append(
            DOTween.To(() => elapsed, x => elapsed = x, 1f, flyDuration)
            .SetEase(flyAnimCurve)
            .OnUpdate(() =>
            {
                if (item == null || desTransform == null) return;

                Vector3 startPos = item.transform.localPosition;
                Vector3 endPos = item.transform.parent.InverseTransformPoint(desTransform.position);
                Vector3 newPos = startPos;

                switch (collectType)
                {
                    case CollectType.Linear:
                        newPos = Vector3.Lerp(startPos, endPos, elapsed);
                        break;

                    case CollectType.Jump:
                        float jumpHeight = 100f;
                        float yOffset = Mathf.Sin(Mathf.PI * elapsed) * jumpHeight;
                        newPos = Vector3.Lerp(startPos, endPos, elapsed) + Vector3.up * yOffset;
                        break;

                    case CollectType.CubicBezier:
                        Vector3 dir = endPos - startPos;
                        Vector3 control1 = startPos + new Vector3(dir.x * A.x, dir.y * A.y, 0);
                        Vector3 control2 = endPos + new Vector3(dir.x * B.x, dir.y * B.y, 0);
                        newPos = BezierCubic(startPos, control1, control2, endPos, elapsed);
                        break;
                }

                item.transform.localPosition = newPos;
                
                // -------- FADE OUT NEAR DEST --------
                float dist = Vector3.Distance(newPos, endPos);

                if (dist < fadeOutDistance)
                {
                    float t = Mathf.InverseLerp(0, fadeOutDistance, dist); // 0 = tới nơi, 1 = bắt đầu fade
                    item.alpha = t;
                }
                else
                {
                    item.alpha = 1f;
                }
            })
            .OnComplete(() =>
            {
                onItemArrived?.Invoke();
                if (item != null) Destroy(item.gameObject);
            })
        )
        //.Join(item.transform.DOScale(Vector3.zero, flyDuration).SetEase(flyAnimCurve))
        ;

        return seq;
    }

    private Vector3 BezierCubic(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;
        float uuu = uu * u;
        float ttt = tt * t;

        return uuu * p0
               + 3 * uu * t * p1
               + 3 * u * tt * p2
               + ttt * p3;
    }
    public enum CollectType
    {
        Linear,
        CubicBezier,
        Jump,
    }
}
