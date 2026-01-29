using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace _1_An_Assets.Script.Utilities.Popup
{
    public abstract class InGamePopupBase : PopupBase
    {
        [Header("==== IN GAME POPUP ====")]
        [SerializeField] protected Image background;
        [SerializeField] protected CanvasGroup contentCanvasGroup;

        protected Color _defaultBackgroundColor;
        protected float _defaultContentAlpha;
        protected Vector3 _defaultContentLocalScale;

        public Action beforeOnClose;
        
        private Sequence onShowSeq;
        private Sequence onCloseSeq;

        protected virtual bool IsAnimateBackground()
        {
            return true;
        }
        protected virtual bool IsAnimateFadeContent()
        {
            return true;
        }
        protected virtual bool IsAnimateScaleContent()
        {
            return true;
        }
        protected virtual float BackgroundAlpha()
        {
            return 245f;
        }
        protected virtual void Awake()
        {
            if (background != null)
                _defaultBackgroundColor = new Color(background.color.r, background.color.g, background.color.b, BackgroundAlpha()/255f); //background.color;
            if (contentCanvasGroup != null)
            {
                _defaultContentAlpha = contentCanvasGroup.alpha;
                _defaultContentLocalScale = contentCanvasGroup.transform.localScale;
            }
        }
        public override void OnShow()
        {
            if (PopupStatus == PopupBaseShowingStatus.Showing)
                return;
            base.OnShow();
            if (contentCanvasGroup == null)
            {
                OnCompleteShow();
                return;
            }
            ResetBeforeOnShowAnim();
            contentCanvasGroup.interactable = false;

            onShowSeq?.Kill();
            onShowSeq = DOTween.Sequence();
            if (IsAnimateBackground()) onShowSeq.Insert(0f, background.DOFade(0, 0.2f).From().SetEase(Ease.OutQuad).SetUpdate(true));
            if (IsAnimateFadeContent()) onShowSeq.Insert(0f, contentCanvasGroup.DOFade(0.25f, 0.2f).From().SetUpdate(true));
            if (IsAnimateScaleContent()) onShowSeq.Insert(0f, contentCanvasGroup.transform.DOScale(0.25f, 0.3f).From().SetUpdate(true));
            onShowSeq
                .SetUpdate(true) //Bo qua timescale
                .OnComplete(() =>
                {
                    contentCanvasGroup.interactable = true;
                    OnCompleteShow();
                });
        }
        public override void OnClose()
        {
            if (PopupStatus == PopupBaseShowingStatus.Closing)
                return;
            CompleteShow = false;
            beforeOnClose?.Invoke();
            if (ClearActionAfterInvoke())
            {
                beforeOnClose = null;
            }
            if (contentCanvasGroup == null)
            {
                base.OnClose();
                OnCompleteClose();
                return;
            }
            contentCanvasGroup.interactable = false;
            onCloseSeq?.Kill();
            onCloseSeq = DOTween.Sequence();

            if (IsAnimateBackground()) onCloseSeq.Insert(0f, background.DOFade(0, 0.2f).SetUpdate(true));
            if (IsAnimateFadeContent()) onCloseSeq.Insert(0f, contentCanvasGroup.DOFade(0, 0.15f).SetUpdate(true));
            if (IsAnimateScaleContent()) onCloseSeq.Insert(0f, contentCanvasGroup.transform.DOScale(1.3f, 0.2f).SetUpdate(true));

            onCloseSeq
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    base.OnClose();
                    OnCompleteClose();
                });
        }

        protected virtual void ResetBeforeOnShowAnim()
        {
            contentCanvasGroup.alpha = _defaultContentAlpha;
            contentCanvasGroup.transform.localScale = _defaultContentLocalScale;
            background.color = _defaultBackgroundColor;
        }


        public bool CompleteShow { get; set; }

        protected virtual void OnCompleteShow()
        {
            onShowCompleteAction?.Invoke();
            onShowCompleteAction = null;
            CompleteShow = true;
        }
        protected virtual void OnCompleteClose() { }
    }
}
