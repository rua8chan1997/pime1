namespace Game.UI.Reward
{
    using DG.Tweening;
    using Falcon.Helpers.EventBus;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class PlusResource : MonoBehaviour
    {
        [SerializeField] private Transform       _container;
        [SerializeField] private TextMeshProUGUI _textValue;
        [SerializeField] private Transform       _pivot;
        [SerializeField] private Image           _image;
        [SerializeField] private float           _scaleDuration = 0.3f;
        [SerializeField] private Ease            _scaleEase     = Ease.OutBack;
        [SerializeField] private Ease            _hideEase      = Ease.InBack;
        [SerializeField] private float           _hideDelay     = 1f;

        private Tween _scaleTween;
        private void Hide()
        {
            _container.DOScale(Vector3.zero, _scaleDuration)
                .SetEase(_hideEase).OnComplete(() => { GameManagerLucNN.ins.Return(gameObject); });
        }

        private void OnDisable() { _scaleTween?.Kill(); }
    }
}