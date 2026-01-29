using System;
using System.Threading.Tasks;
namespace Game.Popup.Loading
{
    using System.Collections;
    using _1_An_Assets.Script.Utilities.Popup;
    using DG.Tweening;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class LoadingPopup : PopupView<LoadingPopupModel>
    {
        [Header("UI References")] [SerializeField]
        private CanvasGroup logoCanvasGroup;

        [SerializeField] private CanvasGroup     sliderBarCanvasGroup;
        [SerializeField] private Slider          sliderBar;
        [SerializeField] private TextMeshProUGUI loadingTmp;

        [Header("Animation Settings")] 
        [SerializeField] private float progressBarDuration = 0.5f;
        [SerializeField] private float minShowTime = 2.5f;
        private const float BonusTime = 0.1f;
        
        private bool _animationDoneFlag = false;
        private bool _isClosingRequested;
        private float _targetProgress;
        private       Sequence  _animationSequence;
        private       Coroutine _autoHideCoroutine;
        public static bool      IsShowing { get; private set; }

        protected override string LayerName()
        {
            return "FrontUI";
        }
        public override void OnShow(LoadingPopupModel model)
        {
            // We call the PopupView's OnShow first to set the model
            base.OnShow(model);
            IsShowing = true;

            _animationDoneFlag = false;
            _isClosingRequested = false;
            
            _animationSequence?.Kill();
            _animationSequence = DOTween.Sequence();

            // Reset UI elements before showing
            sliderBar.value            = 0.1f;
            _targetProgress = UnityEngine.Random.Range(0.8f, 0.9f);
            
            sliderBarCanvasGroup.alpha = 0f;
            loadingTmp.text            = string.IsNullOrEmpty(Model.LoadingText) ? "Loading..." : Model.LoadingText;
            loadingTmp.alpha           = 0f;

            if (logoCanvasGroup)
            {
                logoCanvasGroup.alpha                = 0f;
                logoCanvasGroup.transform.localScale = Vector3.one * 1.03f;
            }

            // Build animation sequence based on the model's properties
            if (Model.ShowLoading)
            {
                _animationSequence.Insert(0.1f, sliderBarCanvasGroup.DOFade(1f, 0.15f).SetEase(Ease.InQuad))
                    .Insert(0.2f, loadingTmp.DOFade(1f, 0.15f));
                if (logoCanvasGroup)
                {
                    logoCanvasGroup.gameObject.SetActive(true);
                    _animationSequence.Insert(0.1f, logoCanvasGroup.DOFade(1f, 0.2f))
                        .Insert(0.1f, logoCanvasGroup.transform.DOScale(1f, 0.25f).SetEase(Ease.OutSine));
                }

                if (Model.AutoEnd)
                {
                    _animationSequence.Insert(0.35f, sliderBar.DOValue(_targetProgress, progressBarDuration));
                    _animationSequence.InsertCallback(0.35f, () => Model.OnBeforeCoverAction?.Invoke());
                    _animationSequence.InsertCallback(0.35f + progressBarDuration, () => Model.OnCoverAction?.Invoke());
                    if (model.AutoHideCondition != null)
                    {
                        _autoHideCoroutine = StartCoroutine(CheckAutoHideConditionCoroutine());
                    }
                    else
                    {
                        _animationSequence.InsertCallback(0.375f + progressBarDuration, RequestClose); // Automatically close
                    }
                }
                else
                {
                    _animationSequence.InsertCallback(0.35f, () => Model.OnBeforeCoverAction?.Invoke());
                    _animationSequence.InsertCallback(0.35f + BonusTime, () => Model.OnCoverAction?.Invoke());
                }
            }
            else
            {
                if (logoCanvasGroup) logoCanvasGroup.gameObject.SetActive(false);
                _animationSequence.InsertCallback(0.225f, () => Model.OnBeforeCoverAction?.Invoke());
                _animationSequence.InsertCallback(0.225f + BonusTime, () => Model.OnCoverAction?.Invoke());
                if (Model.AutoEnd)
                {
                    _animationSequence.InsertCallback(0.25f + BonusTime, RequestClose);
                }
            }

            _animationSequence.SetUpdate(true).SetAutoKill(true);
        }

        public override void OnClose()
        {
            if (PopupStatus == PopupBaseShowingStatus.Closing) return;

            _animationSequence?.Kill();
            _animationSequence = DOTween.Sequence();

            if (_autoHideCoroutine != null)
            {
                StopCoroutine(_autoHideCoroutine);
                _autoHideCoroutine = null;
            }

            if (Model.ShowLoading)
            {
                _animationSequence
                    .Insert(0f, sliderBar.DOValue(1f, 0.1f))
                    .Insert(0f, sliderBarCanvasGroup.DOFade(0f, 0.2f))
                    .Insert(0f, loadingTmp.DOFade(0f, 0.2f));
                if (logoCanvasGroup) _animationSequence.Insert(0.05f, logoCanvasGroup.DOFade(0f, 0.15f));
            }

            _animationSequence
                .SetUpdate(true)
                .SetAutoKill(true)
                .OnComplete(() =>
                {
                    // This is the logic that happens after the closing animation finishes.
                    // It's manually copied from PopupBase to ensure correct popup lifecycle.
                    PopupStatus    = PopupBaseShowingStatus.Closing;
                    IsShowing      = false;
                    IsShowingPopup = false;
                    PopupsLoader.PopupShowing--;

                    gameObject.SetActive(false);

                    Model.OnCoverCompleteAction?.Invoke(); // Invoke model-specific action
                    onCloseAction?.Invoke(); // Invoke generic popup action
                    if (ClearActionAfterInvoke())
                    {
                        onCloseAction = null;
                    }
                });
        }

        private void SetProgress(float progress01)
        {
            _targetProgress = Mathf.Clamp(progress01, 0.1f, 1f);
            sliderBar.DOValue(_targetProgress, 0.1f);
        }

        public void SetDetail(string detail) { loadingTmp.text = detail; }

        private IEnumerator CheckAutoHideConditionCoroutine()
        {
            float percent = 0;
            while (!Model.AutoHideCondition())
            {
                percent += Time.deltaTime;
                SetProgress(Mathf.Clamp(percent, 0f, 0.9f));
                yield return null;
            }
            RequestClose();
            // if (percent >= 1)
            // {
            //     RequestClose();
            //     yield break;
            // }
        }
        public async void RequestClose()
        {
            if (_isClosingRequested) return;
            _isClosingRequested = true;
            OnClose();
        }

        public void AnimationDone()
        {
            _animationDoneFlag = true;
        }
    }
}