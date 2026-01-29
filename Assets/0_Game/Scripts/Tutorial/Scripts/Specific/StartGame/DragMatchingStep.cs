namespace Game.Tutorial.Specific.StartGame
{
    using System.Collections.Generic;
    using DG.Tweening;
    using Falcon.Helpers.EventBus;
    using Game.Events;
    using Game.Gameplay.Base;
    using Game.Gameplay.Item;
    using Game.Gameplay.Manager;
    using Game.Manager;
    using UnityEngine;
    using UnityEngine.UI;

    public class DragMatchingStep : TutorialStep
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Image       _handGuide;
        [SerializeField] private Image       _handIcon;
        [SerializeField] private int         _fromGrillId;
        [SerializeField] private int         _fromSlotIndex;
        [SerializeField] private int         _toGrillId;
        [SerializeField] private int         _toSlotIndex;
        [SerializeField] private float       _handMoveDuration = 1.5f;
        [SerializeField] private float       _handIdleDuration = 0.5f;

        private Sequence _handAnimationSequence;
        private ABaseItemController _allowedItem;

        public override void StartStep()
        {
            _canvasGroup.alpha = 0;
            base.StartStep();
            _canvasGroup.DOFade(1, 0.3f);
            GameEvent<ItemPlacedSignal>.Register(GameEventConst.ITEM_PLACED, OnItemPlaced, this);
            GameEvent<FocusGrillOnTutorialSignal>.Emit(GameEventConst.FOCUS_GRILL_ON_TUTORIAL, new FocusGrillOnTutorialSignal()
            {
                fromGrillIndex = _fromGrillId,
                toGrillIndex   = _toGrillId,
                fromSlotIndex  = _fromSlotIndex,
            });

            if (LogicBoardManager.Instance == null || _handGuide == null) return;
            
            StartCoroutine(SetupInteractionAfterDelay());

            var fromSlotPosition = LogicBoardManager.Instance.GetSlotPosition(_fromGrillId, _fromSlotIndex) + Vector3.right * 0.5f;
            var toSlotPosition   = LogicBoardManager.Instance.GetSlotPosition(_toGrillId, _toSlotIndex) + Vector3.right * 0.5f;

            if (fromSlotPosition == Vector3.zero || toSlotPosition == Vector3.zero) return;
            _handGuide.transform.position = fromSlotPosition;
            _handGuide.gameObject.SetActive(true);

            _handAnimationSequence = DOTween.Sequence();
            _handAnimationSequence.AppendInterval(_handIdleDuration);
            _handAnimationSequence.Append(_handGuide.transform.DOMove(toSlotPosition, _handMoveDuration));
            _handAnimationSequence.Append(_handGuide.transform.DOMove(toSlotPosition + Vector3.down , 0.2f));
            _handAnimationSequence.Insert(_handIdleDuration + _handMoveDuration, _handIcon.DOFade(0, 0.2f));
            _handAnimationSequence.AppendInterval(0.2f);
            _handAnimationSequence.SetLoops(-1, LoopType.Restart);
        }

        private System.Collections.IEnumerator SetupInteractionAfterDelay()
        {
            yield return null;
            yield return null;
            
            _allowedItem = LogicBoardManager.Instance.GetItemAtSlot(_fromGrillId, _fromSlotIndex);
            int retryCount = 0;
            while (_allowedItem == null && retryCount < 10)
            {
                yield return null;
                _allowedItem = LogicBoardManager.Instance.GetItemAtSlot(_fromGrillId, _fromSlotIndex);
                retryCount++;
            }
            
            if (_allowedItem != null && _allowedItem.IsActive)
            {
                var allowedItems = new List<IBlockable> { _allowedItem };
                InteractionBlocker.Instance.BlockInteractionsWithWhitelist(allowedItems);
            }
        }

        public override void StopStep()
        {
            base.StopStep();
            
            if (_handAnimationSequence != null)
            {
                _handAnimationSequence.Kill();
                _handAnimationSequence = null;
            }

            if (_handGuide != null)
            {
                _handGuide.gameObject.SetActive(false);
            }

            _canvasGroup.alpha = 1;
            _canvasGroup.DOFade(0, 0.3f);
            GameEvent<ItemPlacedSignal>.Unregister(GameEventConst.ITEM_PLACED, OnItemPlaced, this);
            GameEvent<UnFocusGrillOnTutorialSignal>.Emit(GameEventConst.UNFOCUS_GRILL_ON_TUTORIAL, default);
        }

        private void OnItemPlaced(ItemPlacedSignal signal) { GoToNextStep(); }
    }
}