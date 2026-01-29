namespace Game.Gameplay.Booster
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using DG.Tweening;
    using Falcon.Helpers.Singleton;
    using UnityEngine;
    using Game.Gameplay.WaitingQueue;
    using Game.Gameplay.Utilities;
    using Spine.Unity;

    public class FridgeAnimController : Singleton<FridgeAnimController>, IFridgeStorage
    {
        [SerializeField] private RectTransform   _rectTransform;
        [SerializeField] private SkeletonGraphic _bodyGraphic;
        [SerializeField] private SkeletonGraphic _frontGraphic;

        private List<FoodBox> _foodBoxes = new List<FoodBox>();
        private bool          _isOpening;
        private int           _totalFoodCount;
        private Sequence      _sequence;
        
        public List<FoodBox> FoodBoxes => _foodBoxes;

        public void ReceiveFoodBox(FoodBox foodBox, float delay = 0, Action onComplete = null)
        {
            _foodBoxes.Add(foodBox);
            if (!_isOpening)
            {
                OpenFridge(() => { Receive(foodBox, delay, onComplete); });
            }
            else
            {
                Receive(foodBox, delay, onComplete);
            }

            void Receive(FoodBox targetFoodBox, float timeDelay, Action onReceiveComplete)
            { 
                var parentCached = targetFoodBox.transform.parent;
                targetFoodBox.transform.SetParent(this.transform);
                targetFoodBox.MoveToTarget(_rectTransform.position, 0.3f, timeDelay, 0.4f, () =>
                {
                    Debug.Log("Flying");

                    //AudioManager.Instance.PlaySound(AudioManager.SoundName.Flying);
                    _rectTransform?.DOKill();
                    _rectTransform?.transform.DOScale(1.2f, 0.2f).SetEase(Ease.Linear).OnComplete(() =>
                    {
                        _rectTransform?.transform.DOScale(1f, 0.2f).SetEase(Ease.Linear);
                        targetFoodBox.transform.SetParent(parentCached);
                    });
                });
                onReceiveComplete?.Invoke();
                _totalFoodCount++;
                if (_totalFoodCount == _foodBoxes.Count)
                {
                    PlayCloseFoodBox();
                }
            }
        }

        public FoodBox ReleaseStoredFoodBox(int itemId)
        {
            var storedFoodBox = _foodBoxes.FirstOrDefault(box => box.Id == itemId);
            if (storedFoodBox == null)
            {
                return null;
            }
            
            PlayOpenFoodBox();

            _foodBoxes.Remove(storedFoodBox);
            _totalFoodCount--;
            storedFoodBox.gameObject.SetActive(true);
            if (_foodBoxes.Count == 0)
            {
                CloseFridge();
            }
            
            PlayCloseFoodBox();

            return storedFoodBox;
        }

        private void OpenFridge(Action onComplete)
        {
            _rectTransform.DOAnchorPos(new Vector2(-60, _rectTransform.anchoredPosition.y), 0.5f)
            .OnComplete(() =>
            {
                PlayOpenFoodBox();
                _isOpening = true;
                onComplete?.Invoke();
            });
            
            /*_sequence?.Kill();
            _sequence = DOTween.Sequence();

            _sequence.Insert(0, _rectTransform.DOAnchorPos(new Vector2(-60, _rectTransform.anchoredPosition.y), 0.3f)
                .SetEase(Ease.OutBack));
            _sequence.InsertCallback(0.3f, () => _skeletonGraphic.AnimationState.SetAnimation(0, "open", false));
            _sequence.AppendInterval(1);
            _sequence.OnComplete(() =>
            {
                _isOpening = true;
                onComplete?.Invoke();
            });*/
        }

        private void CloseFridge()
        {
            if (!_isOpening)
            {
                return;
            }

            _isOpening = false;
            PlayCloseFoodBox();
            _rectTransform.DOAnchorPos(new Vector2(120, _rectTransform.anchoredPosition.y), 0.5f).SetDelay(1);
        }

        public void Reset()
        {
            _rectTransform?.DOKill();
            _rectTransform?.DOKill();

            foreach (var foodBox in _foodBoxes)
            {
                if (foodBox != null)
                {
                    foodBox.DOKill();
                    foodBox.Reset();
                    FoodBoxSpawnService.Instance.Return(foodBox);
                }
            }

            _foodBoxes.Clear();
            _isOpening = false;
            if (_rectTransform != null)
            {
                _rectTransform.anchoredPosition     = new Vector2(120, _rectTransform.anchoredPosition.y);
                _rectTransform.transform.localScale = Vector3.one;
            }
        }

        private void PlayOpenFoodBox()
        {
            _bodyGraphic.AnimationState.SetAnimation(0, "open", false);
            _frontGraphic.AnimationState.SetAnimation(0, "open", false);
        }
        
        private void PlayCloseFoodBox()
        {
            _bodyGraphic.AnimationState.SetAnimation(0, "open-out", false);
            _frontGraphic.AnimationState.SetAnimation(0, "open-out", false);
        }
    }
}