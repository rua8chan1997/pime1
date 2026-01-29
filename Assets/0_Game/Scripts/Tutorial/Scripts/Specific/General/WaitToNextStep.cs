namespace Game.Tutorial
{
    using System.Collections;
    using DG.Tweening;
    using UnityEngine;

    public class WaitToNextStep : TutorialStep
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private float       _duration;
        [SerializeField] private float       _delay;

        private Sequence       _sequence;
        private WaitForSeconds _waitToEndStep;
        private Coroutine      _coroutine;

        public override void Init(ATutorialController controller)
        {
            base.Init(controller);
            _waitToEndStep = new WaitForSeconds(_duration);
        }

        public override void StartStep()
        {
            base.StartStep();
            AnimStart();
        }

        private void AnimStart()
        {
            _canvasGroup.alpha = 0;
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            _sequence.Insert(_delay, _canvasGroup.DOFade(1, 0.3f));
            _coroutine = StartCoroutine(CoWaitToNextStep());
        }

        private void AnimStop()
        {
            _canvasGroup.alpha = 1;
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            _sequence.Append(_canvasGroup.DOFade(0, 0.3f));
            _coroutine = StartCoroutine(CoWaitToNextStep());
        }

        private IEnumerator CoWaitToNextStep()
        {
            yield return _waitToEndStep;
            GoToNextStep();
        }

        public override void StopStep()
        {
            StopCoroutine(_coroutine);
            AnimStop();
            base.StopStep();
        }
    }
}