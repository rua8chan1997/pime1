namespace Game.Tutorial.Specific.StartGame
{
    using System.Collections;
    using DG.Tweening;
    using Falcon.Helpers.EventBus;
    using Game.Events;
    using Game.Gameplay.Collecting;
    using Game.Manager;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class FocusWaitFoodBoxStep : TutorialStep
    {
        [SerializeField] private CanvasGroup     _canvasGroup;
        [SerializeField] private TextMeshProUGUI _messageText;
        [SerializeField] private Button          _skipButton;
        [SerializeField] private int             _foodBoxIndex;
        [SerializeField] private Transform       _fakeFoodBox;
        [SerializeField] private float           _waitDuration = 3f;
        [SerializeField] private float           _fadeDelay;

        private Sequence       _sequence;
        private WaitForSeconds _waitToEndStep;
        private Coroutine      _coroutine;

        public override void Init(ATutorialController controller)
        {
            base.Init(controller);
            _waitToEndStep = new WaitForSeconds(_waitDuration);
        }

        public override void StartStep()
        {
            base.StartStep();

            if (_skipButton != null)
            {
                _skipButton.onClick.AddListener(OnSkipClicked);
            }

            var currentFoodBox = LogicBoardManager.Instance.WaitingQueueManager.CurrentSlot<ISlot>()[_foodBoxIndex];
            if (currentFoodBox != null)
            {
                var view = currentFoodBox.View;
                _fakeFoodBox.position = view.Transform.position;
            }

            AnimStart();
        }

        private void AnimStart()
        {
            _canvasGroup.alpha = 0;
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            _sequence.Insert(_fadeDelay, _canvasGroup.DOFade(1, 0.3f));
            _sequence.OnComplete(() =>
            {
                GameEvent<FocusFoodBoxOnTutorialSignal>.Emit(GameEventConst.FOCUS_GRILL_ON_TUTORIAL, new FocusFoodBoxOnTutorialSignal()
                {
                    foodBoxIndex = _foodBoxIndex
                });
            });
            _coroutine = StartCoroutine(CoWaitToNextStep());
        }

        private void AnimStop()
        {
            _canvasGroup.alpha = 1;
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            _sequence.Append(_canvasGroup.DOFade(0, 0.3f));
        }

        private IEnumerator CoWaitToNextStep()
        {
            yield return _waitToEndStep;
            GoToNextStep();
        }

        private void OnSkipClicked()
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
            }

            GoToNextStep();
        }

        public override void StopStep()
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
            }

            if (_skipButton != null)
            {
                _skipButton.onClick.RemoveListener(OnSkipClicked);
            }

            AnimStop();

            GameEvent<UnFocusFoodBoxOnTutorialSignal>.Emit(GameEventConst.UNFOCUS_GRILL_ON_TUTORIAL, default);

            base.StopStep();
        }
    }
}