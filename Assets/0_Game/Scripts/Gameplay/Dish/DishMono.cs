// namespace Game.Gameplay.Dish
// {
//     using System;
//     using System.Collections.Generic;
//     using DG.Tweening;
//     using Game.Gameplay.Item;
//     using Game.Gameplay.Utilities;
//     using UnityEngine;
//     using uPools;

//     public class DishMono : MonoBehaviour
//     {
//         [SerializeField] private List<Transform> _pivots;
//         [SerializeField] private SpriteRenderer _spriteRenderer;

//         private List<BaseItemView> _items;
//         private Sequence _receiveSeq;

//         public void AnimReceiveItems(List<BaseItemView> items, Action onComplete = null)
//         {
//             if (items == null || items.Count == 0) return;
//             if (_pivots == null || _pivots.Count < items.Count)
//             {
//                 Debug.LogError($"DishMono: Not enough pivots! Need {items.Count}, have {_pivots?.Count ?? 0}");
//                 return;
//             }

//             _spriteRenderer.color = new Color(1, 1, 1, 0);
//             this.transform.localScale = Vector3.one * 1.3f;
//             _items = items;
//             _receiveSeq?.Kill();
//             _receiveSeq = DOTween.Sequence();

//             int layerIndex = 0;
//             foreach (var item in items)
//             {
//                 if (item == null) continue;

//                 item.OnCollected();

//                 var targetPos = item.PivotPosition;
//                 targetPos.y += 0.2f;
//                 layerIndex++;
//                 _receiveSeq.Insert(0, item.transform.DOMove(targetPos, 0.2f));
//                 var index = layerIndex;
//                 _receiveSeq.Insert(0, item.transform.DOScale(1.2f, 0.2f).OnComplete(() => { item.SpriteRenderer.SetLayer(LayerHelper.COLLECTED_ITEM_LAYER, orderInLayer: index); }));
//             }

//             if (items.Count > 0 && items[0] != null)
//             {
//                 var centerPos = items[0].PivotPosition;
//                 if (items.Count > 1)
//                 {
//                     var sum = Vector3.zero;
//                     int validItems = 0;
//                     foreach (var item in items)
//                     {
//                         if (item != null)
//                         {
//                             sum += item.PivotPosition;
//                             validItems++;
//                         }
//                     }

//                     if (validItems > 0)
//                         centerPos = sum / validItems;
//                 }

//                 centerPos.y += 1.5f;
//                 this.transform.localPosition = centerPos;
//                 _receiveSeq.Insert(0.1f, _spriteRenderer.DOFade(1, 0.1f));
//                 _receiveSeq.Insert(0.1f, this.transform.DOScale(1, 0.2f).OnComplete(() =>
//                 {
//                     for (int i = 0; i < items.Count; i++)
//                     {
//                         var item = items[i];
//                         item.transform.SetParent(_pivots[i]);
//                     }
//                 }));
//             }

//             for (int i = 0; i < items.Count && i < _pivots.Count; i++)
//             {
//                 var item = items[i];
//                 if (item == null || _pivots[i] == null) continue;
//                 float delay = 0.4f + 0.05f * i;
//                 _receiveSeq.Insert(delay, item.transform.DOLocalMove(Vector3.zero, 0.2f));
//                 _receiveSeq.Insert(delay, item.transform.DOLocalRotate(new Vector3(0, 0, -30), 0.2f));
//                 _receiveSeq.Insert(delay, item.transform.DOScale(1f, 0.2f));
//             }

//             _receiveSeq.AppendCallback(() => onComplete?.Invoke());
//         }

//         public void MoveDishToSlot(Vector3 targetPos, float duration, float targetScale = 1, Action onComplete = null)
//         {
//             if (_receiveSeq != null && _receiveSeq.IsActive() && _receiveSeq.IsPlaying())
//             {
//                 _receiveSeq.OnComplete(() =>
//                 {
//                     _spriteRenderer.SetLayer(LayerHelper.COLLECTED_ITEM_LAYER);
//                     this.transform.DOScale(targetScale, duration);
//                     this.transform.DOJump(targetPos, 2, 1, duration).OnComplete(() => onComplete?.Invoke());
//                 });
//             }
//             else
//             {
//                 this.transform.DOScale(targetScale, duration).OnComplete(() => _spriteRenderer.SetLayer(LayerHelper.COLLECTED_ITEM_LAYER));
//                 this.transform.DOMove(targetPos, duration).OnComplete(() => onComplete?.Invoke());
//             }
//         }

//         public void ReleaseItems()
//         {
//             foreach (var item in _items)
//             {
//                 if (item != null)
//                 {
//                     item.transform.SetParent(null);
//                     item.transform.localScale = Vector3.one;
//                     SharedGameObjectPool.Return(item.gameObject);
//                 }
//             }
//             _items.Clear();
//         }

//         private Sequence _seq;

//         public void FadeToDispose(float duration, Action onComplete = null){
//             _seq?.Kill();
//             _seq = DOTween.Sequence();
//             _seq.Insert(0, _spriteRenderer.DOFade(0, duration));
//             foreach (var item in _items)
//             {
//                 if (item != null)
//                 {
//                     _seq.Insert(0, item.SpriteRenderer.DOFade(0, duration));
//                 }
//             }
//             _seq.OnComplete(() => onComplete?.Invoke());
//         }

//         private void OnEnable()
//         {
//             Reset();
//         }

//         public void Reset()
//         {
//             _receiveSeq?.Kill();
//             transform.DOKill();
//             transform.localScale = Vector3.one;
//             _spriteRenderer.SetLayer(LayerHelper.ITEM_LAYER);
//         }
//     }
// }