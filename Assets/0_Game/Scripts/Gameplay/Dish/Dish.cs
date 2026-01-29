// namespace Game.Gameplay.Dish
// {
//     using System;
//     using System.Collections.Generic;
//     using Falcon.Helpers.EventBus;
//     using Game.Events;
//     using Game.Gameplay.Item;
//     using Game.Gameplay.WaitingQueue;

//     using UnityEngine;
//     using uPools;

//     public class Dish
//     {
//         private readonly int _id;
//         private DishMono _instance;
//         public Dish(int mealId, DishMono dish)
//         {
//             _id = mealId;
//             _instance = dish;
//         }

//         public int Id => _id;
//         public Transform Transform => _instance != null ? _instance.transform : FoodBoxInstance.transform;
//         public FoodBox FoodBoxInstance { get; set; }

//         public void WrapItem(List<ABaseItemController> items)
//         {
//             List<BaseItemView> listView = new();
//             foreach (var item in items)
//             {
//                 listView.Add(item.ItemViewInstance);
//                 item.ItemViewInstance.transform.SetParent(null);
//             }

//             _instance.AnimReceiveItems(listView, () => { GameEvent<ItemMatchedSignal>.Emit(GameEventConst.ITEM_MATCHED, new ItemMatchedSignal() { ItemId = _id, Position = _instance.transform.position }); });

//             foreach (var item in items)
//             {
//                 item.Dispose();
//             }
//         }

//         public void MovePath(Vector3 targetPos, float duration, float targetScale = 1, Action onComplete = null)
//         {
//             if (_instance != null)
//             {
//                 _instance.MoveDishToSlot(targetPos, duration, targetScale, onComplete);
//             }
//             else
//             {
//                 FoodBoxInstance.MoveToTarget(targetPos, duration, targetScale, () => onComplete?.Invoke());
//             }
//         }

//         public void FadeToDispose(float duration)
//         {
//             _instance.FadeToDispose(duration, PreDispose);
//         }

//         public void PreDispose()
//         {
//             if (_instance == null) return;
//             _instance.ReleaseItems();
//             _instance.transform.SetParent(null);
//             _instance.transform.localScale = Vector3.one;
//             SharedGameObjectPool.Return(_instance.gameObject);
//             _instance = null;
//         }

//         public void Dispose()
//         {
//             if (_instance != null)
//             {
//                 _instance.ReleaseItems();
//                 _instance.transform.SetParent(null);
//                 _instance.transform.localScale = Vector3.one;
//                 SharedGameObjectPool.Return(_instance.gameObject);
//             }
//             if (FoodBoxInstance != null)
//             {
//                 Debug.Log("Dispose FoodBoxInstance");
//                 FoodBoxInstance.transform.SetParent(null);
//                 SharedGameObjectPool.Return(FoodBoxInstance.gameObject);
//             }
//             FoodBoxInstance = null;
//             _instance = null;
//         }
//     }
// }