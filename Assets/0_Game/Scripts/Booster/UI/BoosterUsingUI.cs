namespace Game
{
    using System;
    using System.Collections.Generic;
    using DG.Tweening;
    using UnityEngine;

    public class BoosterUsingUI : MonoBehaviour
    {
        [SerializeField] private List<BoosterUI> boosters;
        [SerializeField] private CanvasGroup _mainCanvasGroup;
        [SerializeField] private PreBoosterAnimationConfig animationConfig;

        private Sequence _mainSequence;
        private Sequence _hideSequence;

        public void ShowBoosters(List<int> boosterIndices, Action onComplete)
        {
            if (boosterIndices == null || boosterIndices.Count == 0)
            {
                onComplete?.Invoke();
                return;
            }

            gameObject.SetActive(true);
            _mainCanvasGroup.alpha = 0;

            _mainSequence?.Kill();
            _mainSequence = DOTween.Sequence();

            float currentTime = animationConfig.showDelay;

            _mainSequence.Insert(currentTime, _mainCanvasGroup.DOFade(1, animationConfig.showDuration));
            currentTime += animationConfig.backgroundFadeDuration;

            float offset = 0;
            List<IBoosterAnimatable> activeBoosterAnimations = new List<IBoosterAnimatable>();

            foreach (int index in boosterIndices)
            {
                if (index >= 0 && index < boosters.Count && boosters[index] != null)
                {
                    IBoosterAnimatable booster = boosters[index];
                    booster.GameObject.SetActive(true);
                    activeBoosterAnimations.Add(booster);

                    _mainSequence.Insert(currentTime + offset, booster.ShowAnimation());
                    _mainSequence.Insert(currentTime + animationConfig.showDuration + offset, booster.UseAnimation());

                    offset += animationConfig.itemOffsetDelay;
                }
            }

            _mainSequence.OnComplete(() => HideBoosters(activeBoosterAnimations, onComplete));
        }

        public void ShowPreBooster(bool useHammer, bool useWand, Action onComplete)
        {
            List<int> indices = new List<int>();
            
            if (useWand) indices.Add(3);
            if (useHammer) indices.Add(4);

            ShowBoosters(indices, onComplete);
        }

        private void HideBoosters(List<IBoosterAnimatable> activeBoosters, Action onComplete)
        {
            _hideSequence?.Kill();
            _hideSequence = DOTween.Sequence();

            foreach (IBoosterAnimatable booster in activeBoosters)
            {
                if (booster.GameObject.activeInHierarchy)
                {
                    _hideSequence.Insert(0, booster.HideAnimation());
                }
            }

            _hideSequence.Insert(animationConfig.hideCanvasDelay, _mainCanvasGroup.DOFade(0, animationConfig.showDuration));
            _hideSequence.OnComplete(() =>
            {
                gameObject.SetActive(false);
                foreach (var activeBooster in activeBoosters)
                {
                    activeBooster.GameObject.SetActive(false);
                }
                onComplete?.Invoke();
            });
        }
    }
}