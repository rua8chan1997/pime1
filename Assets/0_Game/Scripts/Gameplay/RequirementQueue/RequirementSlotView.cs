namespace Game.Gameplay.RequirementQueue
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using DG.Tweening;
    using Collecting;
    using Item;
    using Item.Command;
    using Utilities;
    using Spine;
    using Spine.Unity;
    using UnityEngine;
    using UnityEngine.Events;
    using Image = UnityEngine.UI.Image;
    using Random = UnityEngine.Random;

    public class RequirementSlotView : MonoBehaviour, ISlotView
    {
        [SerializeField] private CanvasGroup _main;
        [SerializeField] private Image[] _requirementSlots;
        [SerializeField] private CanvasGroup _requirementGroup;
        [SerializeField] private Transform _receiveTransform;
        [SerializeField] private SkeletonGraphic _uiShipperAnim;
        [SerializeField] private Image _angryImage;

        [Header("Anim Path")]
        [SerializeField] private string _idleMove;
        [SerializeField] private string _happyFace;
        [SerializeField] private string _angryFace;
        [SerializeField] private List<string> _stop;

        [SerializeField] private float timeToGetAngry = 10f;
        [SerializeField] private float minTimeToRandomAnim = 2f;
        [SerializeField] private float maxTimeToRandomAnim = 5f;

        private FoodBox _currentFoodBox;
        private TrackEntry _angryTrackEntry;
        private TrackEntry _randomStopTrackEntry;
        private Tween _scheduleRandomAnimTween;
        private Tween _scheduleAngryFaceTween;
        private string _firstStopAnimation;
        private bool _shouldScheduleAngryFace;
        private ICommand _currentMoveCommand;

        public Transform Transform => transform;
        public Action onReceiveComplete;

        public virtual void Reset()
        {
            DOTween.Kill(this.transform);
            ReturnCurrentFoodBox();
            ClearAngryAnimation();
            ClearStopAnimationSchedule();
            
            // Hủy command hiện tại nếu có
            if (_currentMoveCommand != null)
            {
                _currentMoveCommand.Undo();
                _currentMoveCommand = null;
            }
            
            onReceiveComplete                      = null;
            _main.alpha                            = 1;
            _requirementGroup.alpha                = 1;
            isAngry                                = false;
            _requirementGroup.transform.localScale = Vector3.one;
        }

        public void Init(RequirementSlotData data)
        {
            foreach (var slot in _requirementSlots)
            {
                slot.sprite = AssetLoadingManager.GetSprite(data.itemId);
            }

            if (_angryImage != null)
            {
                _angryImage.enabled = false;
            }
        }

        public void ForcePlayAnimStop()
        {
            if (_uiShipperAnim == null || _uiShipperAnim.AnimationState == null)
                return;

            if (_stop == null || _stop.Count == 0)
                return;

            ClearAngryAnimation();
            ClearStopAnimationSchedule();

            var state = _uiShipperAnim.AnimationState;
            _firstStopAnimation = _stop[0];

            state.SetAnimation(0, _firstStopAnimation, true);

            if (_angryImage != null)
            {
                _angryImage.enabled = false;
            }

            _shouldScheduleAngryFace = /*Random.value < 0.5f && !string.IsNullOrEmpty(_angryFace)*/ true;
            ScheduleAngryFaceIfNeeded();

            if (_stop.Count > 1)
            {
                ScheduleRandomStopAnimation();
            }
        }

        private void ScheduleRandomStopAnimation()
        {
            if (_uiShipperAnim == null || _uiShipperAnim.AnimationState == null)
                return;

            var delay = Random.Range(minTimeToRandomAnim, maxTimeToRandomAnim);
            _scheduleRandomAnimTween = DOVirtual.DelayedCall(delay, PlayRandomStopAnimation);
        }

        private void PlayRandomStopAnimation()
        {
            if (_uiShipperAnim == null || _uiShipperAnim.AnimationState == null)
                return;

            if (_stop == null || _stop.Count <= 1 || string.IsNullOrEmpty(_firstStopAnimation))
                return;

            var availableAnimations = _stop.Where(anim => anim != _firstStopAnimation && !string.IsNullOrEmpty(anim)).ToList();

            if (availableAnimations.Count == 0)
                return;

            var randomIndex = Random.Range(0, availableAnimations.Count);
            var randomAnimation = availableAnimations[randomIndex];

            var state = _uiShipperAnim.AnimationState;
            ClearRandomStopAnimation();

            _randomStopTrackEntry = state.SetAnimation(0, randomAnimation, false);

            if (_randomStopTrackEntry != null)
            {
                _randomStopTrackEntry.Complete += OnRandomStopAnimationComplete;
            }

            ScheduleAngryFaceIfNeeded();
        }

        private void OnRandomStopAnimationComplete(TrackEntry entry)
        {
            if (_uiShipperAnim == null || _uiShipperAnim.AnimationState == null)
                return;

            if (string.IsNullOrEmpty(_firstStopAnimation))
                return;

            ClearRandomStopAnimation();

            var state = _uiShipperAnim.AnimationState;
            state.SetAnimation(0, _firstStopAnimation, true);

            ScheduleAngryFaceIfNeeded();
            ScheduleRandomStopAnimation();
        }

        private void ClearRandomStopAnimation()
        {
            if (_randomStopTrackEntry != null)
            {
                _randomStopTrackEntry.Complete -= OnRandomStopAnimationComplete;
                _randomStopTrackEntry = null;
            }
        }

        private void ClearStopAnimationSchedule()
        {
            if (_scheduleRandomAnimTween != null)
            {
                _scheduleRandomAnimTween.Kill();
                _scheduleRandomAnimTween = null;
            }

            ClearRandomStopAnimation();
            _firstStopAnimation = null;
            _shouldScheduleAngryFace = false;
        }

        private bool isAngry = false;
        
        private void ScheduleAngryFaceIfNeeded()
        {
            if (isAngry)
            {
                return;
            }

            isAngry = true;
            var delay = timeToGetAngry * Random.Range(1f, 3f);
            _scheduleAngryFaceTween = DOVirtual.DelayedCall(delay, PlayAngryFaceAnimation);
        }

        private void PlayAngryFaceAnimation()
        {
            if (_uiShipperAnim == null || _uiShipperAnim.AnimationState == null)
                return;

            if (string.IsNullOrEmpty(_angryFace))
                return;

            var state = _uiShipperAnim.AnimationState;
            ClearAngryAnimation();
            //AudioManager.Instance.PlaySound(AudioManager.SoundName.Shipper_Angry);
            Debug.Log("Shipper_Angry");

            _angryTrackEntry = state.SetAnimation(1, _angryFace, true);

            if (_angryTrackEntry != null)
            {
                _angryTrackEntry.Start += OnAngryAnimationStart;
            }
        }

        private void ClearAngryAnimation()
        {
            if (_scheduleAngryFaceTween != null)
            {
                _scheduleAngryFaceTween.Kill();
                _scheduleAngryFaceTween = null;
            }

            if (_angryTrackEntry != null)
            {
                _angryTrackEntry.Start -= OnAngryAnimationStart;
                _angryTrackEntry = null;
            }

            if (_uiShipperAnim != null)
            {
                _uiShipperAnim.AnimationState.SetAnimation(1, "Normal", true);
            }
        }

        private void OnAngryAnimationStart(TrackEntry entry)
        {
            if (_angryImage != null)
            {
                _angryImage.enabled = true;
            }
        }


        public void Receive(FoodBox foodBox)
        {
            if (foodBox == null) return;
            ReturnCurrentFoodBox();
            ClearStopAnimationSchedule();
            _currentFoodBox = foodBox;
            _currentFoodBox.MoveToTarget(_receiveTransform.position, 0.2f, 0, 0.7f, () =>
            {
                _uiShipperAnim.AnimationState.SetAnimation(0, _happyFace, true);
                onReceiveComplete?.Invoke();
            });
        }

        public void Receive(List<ABaseItemController> items, UnityAction onComplete = null)
        {
            var collectedItems = items?
                .Where(item => item != null)
                .ToList();

            if (collectedItems == null || collectedItems.Count == 0) return;

            // Sử dụng command pattern để di chuyển items lên slot
            _currentMoveCommand = new MoveItemsToSlotCommand(
                collectedItems,
                this,
                _receiveTransform,
                _uiShipperAnim,
                _happyFace,
                ClearStopAnimationSchedule,
                () => onReceiveComplete?.Invoke(),
                (foodBox) => _currentFoodBox = foodBox,
                onComplete
            );
            
            _currentMoveCommand.Execute();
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

        private void ReturnCurrentFoodBox()
        {
            if (_currentFoodBox == null) return;
            DOTween.Kill(_currentFoodBox.transform);
            FoodBoxSpawnService.Instance.Return(_currentFoodBox);
            _currentFoodBox = null;
        }

        public virtual void PlayPopAnimation(Action onComplete)
        {
            Debug.Log("Shipper_Angry");

            //AudioManager.Instance.PlaySound(AudioManager.SoundName.Shipper_Happy);

            ClearAngryAnimation();
            ClearStopAnimationSchedule();
            _uiShipperAnim.AnimationState.SetAnimation(1, _happyFace, true);

            var popupSeq = DOTween.Sequence();
            popupSeq.Insert(0, transform.DOLocalMoveY(transform.localPosition.y + 20, 0.2f));
            popupSeq.Insert(0.2f, transform.DOLocalMoveX(transform.localPosition.x - 2000, 0.5f));
            popupSeq.Insert(0f, _requirementGroup.DOFade(0, 0.3f));
            popupSeq.Insert(0f, _requirementGroup.transform.DOScale(0, 0.3f).SetEase(Ease.InBack));
            popupSeq.OnComplete(() =>
            {
                ReturnCurrentFoodBox();
                onComplete?.Invoke();
            });
        }

        public virtual void PlayPushAnimation(Vector3 startPosition, int siblingIndex, Action onComplete)
        {
            this.transform.position = startPosition;
            _main.transform.localPosition = Vector3.right * 200;
            _main.alpha = 0;
            transform.SetSiblingIndex(siblingIndex);
            gameObject.SetActive(true);


            _uiShipperAnim.AnimationState.SetAnimation(0, _idleMove, true);

            var pushSeq = DOTween.Sequence();

            pushSeq.OnStart(() =>
            {
                _requirementGroup.alpha = 0;
                _requirementGroup.transform.localScale = Vector3.zero;
            });
            pushSeq.Insert(0, _main.transform.DOLocalMoveX(0, 0.3f).SetEase(Ease.OutBack));
            pushSeq.Insert(0, _main.DOFade(1, 0.1f));
            pushSeq.Insert(0.3f, _requirementGroup.DOFade(1, 0.3f));
            pushSeq.Insert(0.3f, _requirementGroup.transform.DOScale(1, 0.3f).SetEase(Ease.OutBack));
            pushSeq.OnComplete(() =>
            {
                ForcePlayAnimStop();
                onComplete?.Invoke();
            });
        }
    }
}