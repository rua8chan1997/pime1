namespace Game.Effect.FloatingEffect
{
    using DG.Tweening;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class FloatingEffectItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text    _textFloating;
        [SerializeField] private Image       _iconFloating;
        [SerializeField] private CanvasGroup _canvasGroup;

        private Sequence _floatingSeq;

        public void StartMove(Vector3 position, string text, Sprite icon)
        {
            transform.localScale = Vector3.zero;
            transform.position   = position;
            _textFloating.text        = text;
            _iconFloating.sprite      = icon;

            _floatingSeq?.Kill();
            _floatingSeq = DOTween.Sequence();

            _floatingSeq.Insert(0, transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack));
            _floatingSeq.Insert(0f, _canvasGroup.DOFade(1, 0.3f).SetEase(Ease.Linear));
            _floatingSeq.Insert(0f, transform.DOLocalMoveY(this.transform.localPosition.y + 100, 1).SetEase(Ease.Linear));
            _floatingSeq.Insert(0.7f, _canvasGroup.DOFade(0, 0.3f));

            _floatingSeq.OnComplete(() =>
            {
                this.transform.SetParent(null);
                GameManagerLucNN.ins.Return(this.gameObject);
            });
        }
    }
}