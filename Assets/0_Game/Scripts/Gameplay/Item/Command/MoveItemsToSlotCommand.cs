namespace Game.Gameplay.Item.Command
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using DG.Tweening;
    using Game.Gameplay.Item;
    using Game.Gameplay.RequirementQueue;
    using Game.Gameplay.Utilities;
    using Game.Gameplay.WaitingQueue;
    using Spine.Unity;
    using UnityEngine;
    using UnityEngine.Events;

    /// <summary>
    /// Command để di chuyển items lên requirement slot
    /// </summary>
    public class MoveItemsToSlotCommand : ICommand
    {
        private readonly List<ABaseItemController> _items;
        private readonly RequirementSlotView _slotView;
        private readonly Transform _receiveTransform;
        private readonly SkeletonGraphic _uiShipperAnim;
        private readonly string _happyFaceAnimation;
        private readonly Action _onComplete;
        private readonly UnityAction _onCompleteCallback;
        private readonly Action _clearStopAnimationSchedule;
        private readonly Action _onReceiveComplete;
        private readonly System.Action<FoodBox> _setCurrentFoodBox;

        private FoodBox _currentFoodBox;
        private Vector3 _originalFoodBoxPosition;
        private Transform _originalFoodBoxParent;

        public MoveItemsToSlotCommand(
            List<ABaseItemController> items,
            RequirementSlotView slotView,
            Transform receiveTransform,
            SkeletonGraphic uiShipperAnim,
            string happyFaceAnimation,
            Action clearStopAnimationSchedule,
            Action onReceiveComplete,
            System.Action<FoodBox> setCurrentFoodBox,
            UnityAction onComplete = null)
        {
            _items = items?.Where(item => item != null).ToList();
            _slotView = slotView;
            _receiveTransform = receiveTransform;
            _uiShipperAnim = uiShipperAnim;
            _happyFaceAnimation = happyFaceAnimation;
            _clearStopAnimationSchedule = clearStopAnimationSchedule;
            _onReceiveComplete = onReceiveComplete;
            _setCurrentFoodBox = setCurrentFoodBox;
            _onCompleteCallback = onComplete;
        }

        public void Execute()
        {
            if (_items == null || _items.Count == 0) return;
            if (_slotView == null || _receiveTransform == null) return;

            var worldTarget = CalculateItemsCenter(_items);
            _currentFoodBox = FoodBoxSpawnService.Instance.SpawnAtWorldPosition(worldTarget, isAdsSlot: false, duration: 0.5f);
            
            // Set FoodBox vào slotView
            _setCurrentFoodBox?.Invoke(_currentFoodBox);
            
            DOVirtual.DelayedCall(0.2f, () =>
            {
                if (_currentFoodBox == null) return;
                
                _currentFoodBox.ReceiveItems(_items, true, () =>
                {
                    _onCompleteCallback?.Invoke();
                    if (_currentFoodBox == null || _receiveTransform == null) return;
                    
                    // Lưu trữ vị trí và parent gốc để có thể undo
                    _originalFoodBoxPosition = _currentFoodBox.transform.position;
                    _originalFoodBoxParent = _currentFoodBox.transform.parent;
                    
                    _clearStopAnimationSchedule?.Invoke();
                    _currentFoodBox.MoveToTarget(_receiveTransform.position, 0.2f, 0, 0.7f, () =>
                    {
                        if (_uiShipperAnim != null && _uiShipperAnim.AnimationState != null)
                        {
                            _uiShipperAnim.AnimationState.SetAnimation(0, _happyFaceAnimation, true);
                        }
                        
                        _currentFoodBox.transform.SetParent(_receiveTransform);
                        _currentFoodBox.transform.localPosition = Vector3.zero;
                        _onReceiveComplete?.Invoke();
                    });
                });
            });
        }

        public void Undo()
        {
            if (_currentFoodBox == null) return;
            
            DOTween.Kill(_currentFoodBox.transform);
            
            // Khôi phục vị trí và parent gốc
            if (_originalFoodBoxParent != null)
            {
                _currentFoodBox.transform.SetParent(_originalFoodBoxParent);
            }
            
            _currentFoodBox.transform.position = _originalFoodBoxPosition;
            
            // Trả FoodBox về pool nếu cần
            FoodBoxSpawnService.Instance.Return(_currentFoodBox);
            _currentFoodBox = null;
        }

        private Vector3 CalculateItemsCenter(List<ABaseItemController> items)
        {
            Vector3 center = Vector3.zero;
            int validCount = 0;
            
            foreach (var item in items)
            {
                if (item != null && item.ItemViewInstance != null && item.ItemViewInstance.transform != null)
                {
                    center += item.ItemViewInstance.transform.position;
                    validCount++;
                }
            }

            if (validCount > 0)
            {
                center /= validCount;
            }

            return center + Vector3.up * 1.5f;
        }
    }
}

