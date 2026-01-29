namespace Game.Gameplay.WaitingQueue
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using DG.Tweening;
    using Game.Gameplay.Collecting;
    using Game.Gameplay.Item;
    using Game.Gameplay.Utilities;
    using UnityEngine;
    using UnityEngine.Events;

    public class WaitingSlotView : MonoBehaviour, ISlotView
    {
        [SerializeField] private Transform _dishPosition;

        public Transform Transform      => transform;
        public FoodBox   CurrentFoodBox => _boxInstance;

        protected FoodBox   _boxInstance;
        private   Tween     _delayCall;
        private   Coroutine _spawnRoutine;

        public virtual void OnInit(bool isAdsSlot = false)
        {
            ReturnCurrentBox();
            StartSpawnCoroutine(isAdsSlot: isAdsSlot);
        }

        public virtual void Reset()
        {
            ReturnCurrentBox();
            _delayCall?.Kill();
            if (_spawnRoutine != null)
            {
                StopCoroutine(_spawnRoutine);
            }
        }

        public void Receive(List<ABaseItemController> items, UnityAction onComplete = null)
        {
            if (items == null) return;

            _boxInstance.ReceiveItems(items, false, onComplete);
        }

        public void Receive(FoodBox foodBox) { throw new NotImplementedException("WaitingSlotView should not receive FoodBox"); }

        public void PlayPopAnimation(Action onComplete) { }

        public void PlayPushAnimation(Vector3 startPosition, int siblingIndex, Action onComplete) { }

        public void ShowNewBox(bool isAdsSlot = false, float duration = 0f, float delay = 0f, Action onComplete = null)
        {
            _delayCall?.Kill();
            _delayCall = DOVirtual.DelayedCall(delay, () =>
            {
                var targetPosition = _dishPosition != null ? _dishPosition.position : Transform.position;
                _boxInstance = FoodBoxSpawnService.Instance.SpawnAtWorldPosition(targetPosition, isAdsSlot: isAdsSlot, duration: duration, delay: delay, onComplete: onComplete);
                OnBoxAssigned();
            });
        }

        protected virtual void OnBoxAssigned() { }

        private void ReturnCurrentBox()
        {
            if (_boxInstance == null) return;
            FoodBoxSpawnService.Instance.Return(_boxInstance);
            _boxInstance = null;
        }

        private void StartSpawnCoroutine(bool isAdsSlot = false, Action onComplete = null)
        {
            if (_spawnRoutine != null)
            {
                StopCoroutine(_spawnRoutine);
            }

            _spawnRoutine = StartCoroutine(SpawnBoxAfterLayout(isAdsSlot, onComplete));
        }

        private IEnumerator SpawnBoxAfterLayout(bool isAdsSlot = false, Action onComplete = null)
        {
            yield return new WaitForEndOfFrame();
            Canvas.ForceUpdateCanvases();
            ShowNewBox(isAdsSlot: isAdsSlot, onComplete: onComplete);
        }

        private void OnDisable()
        {
            if (_spawnRoutine != null)
            {
                StopCoroutine(_spawnRoutine);
                _spawnRoutine = null;
            }
        }
    }
}