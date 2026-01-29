using Falcon.Helpers.EventBus;
using Game.Events;

namespace Game.Gameplay.Combo
{
    using DG.Tweening;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class ComboUI : MonoBehaviour
    {
        [SerializeField] private Slider        _comboTimeSlider;
        [SerializeField] private TMP_Text      _comboCountText;
        [SerializeField] private CanvasGroup   _canvasGroup;
        [SerializeField] private InGameStarUI  _startUI;
        [SerializeField] private ComboTextUI   _comboTextUIPrefab;
        [SerializeField] private RectTransform _comboParent;

        [SerializeField] private float    showDuration = 0.2f;
        [SerializeField] private float    hideDuration = 0.15f;
        private                  float    _comboTime;
        private                  int      _comboCount;
        private                  Sequence _seq;
        private                  Tween    _tween;

        public void Init(float comboTime)
        {
            _comboTime             = comboTime;
            _comboTimeSlider.value = 1;
        }

        public void Active() { _startUI.Init(); }

        public void ReceiveCombo(Vector3 position, bool isMatched)
        {
            if (_comboCount == 0)
            {
                ShowComboUI();
            }

            _comboCount++;
            _tween?.Kill();
            _comboTimeSlider.value = 1;
            _comboCountText.text   = $"Combo x{_comboCount}";

            GameEvent<StarCollectedSignal>.Emit(GameEventConst.STAR_COLLECTED, new StarCollectedSignal()
            {
                amount = _comboCount
            });

            var prefab = GameManagerLucNN.ins.Rent(_comboTextUIPrefab.gameObject, position, Quaternion.identity, _comboParent).GetComponent<ComboTextUI>();
            prefab.Show(_comboCount, isMatched, () => { _startUI.CreateStar(_comboCount, prefab.PivotPos); });
        }

        public void RemainingTime(float remainingTime)
        {
            var amount = remainingTime / _comboTime;
            _tween = _comboTimeSlider.DOValue(amount, 1f).SetEase(Ease.Linear);
        }

        private void ShowComboUI()
        {
            _canvasGroup.alpha   = 0;
            transform.localScale = Vector3.zero;
            gameObject.SetActive(true);
            _seq?.Kill();
            _seq = DOTween.Sequence();
            _seq.Insert(0, _canvasGroup.DOFade(1, showDuration).SetEase(Ease.OutQuint));
            _seq.Insert(0, transform.DOScale(1, showDuration).SetEase(Ease.OutBack));
        }

        public void HideComboUI(bool immediately)
        {
            if (immediately)
            {
                gameObject.SetActive(false);
            }
            else
            {
                _seq?.Kill();
                _seq = DOTween.Sequence();
                _seq.Insert(0, this.transform.DOScale(1.2f, hideDuration).SetEase(Ease.InBack));
                _seq.Insert(0, _canvasGroup.DOFade(0f, hideDuration).SetEase(Ease.InQuint));
            }

            ResetCombo();
        }

        private void ResetCombo()
        {
            _comboCount            = 0;
            _comboTimeSlider.value = 1;
        }
    }
}