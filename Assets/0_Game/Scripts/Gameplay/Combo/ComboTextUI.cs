
namespace Game.Gameplay.Combo
{
    using System;
    using DG.Tweening;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class ComboTextUI : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Transform _pivot;
        [SerializeField] private TMP_Text _comboText;
        [SerializeField] private Sprite[] _sprites;

        private Sequence _seq;

        public Vector3 PivotPos => _pivot.position;

        public void Show(int combo, bool isMatchedRequire, Action onComplete)
        {
            _seq?.Kill();
            _seq = DOTween.Sequence();

            var index = Mathf.Min(_sprites.Length - 1, combo);
            _image.sprite = _sprites[index];
            _image.SetNativeSize();
            _image.gameObject.SetActive(isMatchedRequire);

            _comboText.text = $"x{combo}";
            _canvasGroup.alpha = 0;
            transform.localScale = Vector3.zero;

            _seq.Insert(0, _canvasGroup.DOFade(1, 0.4f));
            _seq.Insert(0, this.transform.DOScale(1, 0.4f).SetEase(Ease.OutBack));
            _seq.OnComplete(() => onComplete?.Invoke());
            DelayToHide();
        }

        private void DelayToHide()
        {
            DOVirtual.DelayedCall(0.6f, () =>
            {
                transform.DOScale(0, 0.4f).SetEase(Ease.InBack)
                    .OnComplete(() => GameManagerLucNN.ins.Return(gameObject));
            });
        }
    }
}