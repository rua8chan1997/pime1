namespace Game.Gameplay
{
    using UnityEngine;
    using UnityEngine.UI;
    using DG.Tweening;
    using UnityEngine.Events;
    using Utilities;
    using System.Collections.Generic;
    using System.Linq;
    using Item;
    using System;
    using Spine.Unity;

    public class FoodBox : MonoBehaviour
    {
        [Header("Normal Box")] [SerializeField]
        private Image _adsLidImage;

        [SerializeField] private SkeletonGraphic _boxSkeleton;
        [SerializeField] private CanvasGroup     _lidCanvasGroup;
        [SerializeField] private CanvasGroup     _adsLidCanvasGroup;
        [SerializeField] private Image           _icon;
        [SerializeField] private CanvasGroup     _main;
        [SerializeField] private CanvasGroup     _boxCanvas;
        [SerializeField] private Transform[]     _pivots;
        

        [SerializeField] private AnimationCurve itemScaleXCurve;
        [SerializeField] private AnimationCurve itemScaleYCurve;
        [SerializeField] private AnimationCurve itemRotateZCurve;

        [Header("Ads Box")] [SerializeField] private Button     _adsButton;
        [SerializeField]                     private GameObject _adsIcon;

        public event UnityAction OnAdsButtonClick;

        public int  Id      { get; set; }
        public bool IsReady { get; private set; }

        private          Vector3                   _lidOriginalPos;
        private          Vector3                   _boxSkeletonOriginalPos;
        private          Vector3                   _adsLidCanvasGroupOriginalScale;
        private readonly List<BaseItemView>        _items            = new List<BaseItemView>();
        private readonly List<ABaseItemController> _itemsControllers = new List<ABaseItemController>();
        private          Sequence                  _tween;
        private          bool                      _isMatchedRequire;
        private const    float                     DefaultScale = 0.6f;

        private void Awake()
        {
            _lidOriginalPos = _adsLidImage.transform.localPosition;
            _boxSkeletonOriginalPos = _boxSkeleton.transform.localPosition;
            _adsLidCanvasGroupOriginalScale = _adsLidCanvasGroup.transform.localScale;
            _adsButton.onClick.AddListener(() => OnAdsButtonClick?.Invoke());
        }

        public void Reset()
        {
            _tween?.Kill();
            _adsLidCanvasGroup.alpha = 0;
            _adsLidImage.gameObject.SetActive(false);
            _adsLidImage.transform.localPosition = _lidOriginalPos + Vector3.up * 100;
            _adsLidCanvasGroup.transform.localScale = _adsLidCanvasGroupOriginalScale;
            _adsIcon.SetActive(false);
            _adsIcon.transform.localScale = Vector3.one;
            _adsButton.gameObject.SetActive(false);
            _icon.color = new Color(_icon.color.r, _icon.color.g, _icon.color.b, 0);
            _boxSkeleton.AnimationState.SetAnimation(0, "idle", false);
            _boxSkeleton.transform.localPosition = _boxSkeletonOriginalPos;
            _boxCanvas.alpha = 1;
            _boxSkeleton.gameObject.SetActive(true);
            Id               = -1;
            IsReady          = false;

            if (_itemsControllers.Count > 0)
            {
                foreach (var item in _itemsControllers)
                {
                    if (item != null && item.ItemViewInstance != null)
                    {
                        item.Dispose();
                    }
                }
            }

            _itemsControllers.Clear();
            _items.Clear();
        }

        private void CloseLidBox(UnityAction onComplete)
        {
            //AudioManager.Instance.PlaySound(AudioManager.SoundName.Box_Close);
            Debug.Log("Box_Close");

            _tween?.Kill();
            _tween                = DOTween.Sequence();
            _lidCanvasGroup.alpha = 0;
            _icon.color           = new Color(1, 1, 1, 0);
            _icon.gameObject.SetActive(true);

            var itemsToDispose = _itemsControllers.ToList();
            _itemsControllers.Clear();

            foreach (var item in _items)
            {
                if (item != null && item.SpriteRenderer != null)
                {
                    _tween.Insert(0, item.SpriteRenderer.DOFade(0, 0.2f).SetEase(Ease.InBack));
                }
            }

            _items.Clear();

            _boxSkeleton.AnimationState.SetAnimation(0, "close", false);

            _tween.Insert(0, _lidCanvasGroup.DOFade(1, 0.2f).SetEase(Ease.OutBack));
            _tween.Insert(0.4f, _lidCanvasGroup.DOFade(1, 0.3f));
            _tween.Insert(0.7f, _icon.DOFade(1, 0.2f));

            _tween.OnComplete(() =>
            {
                IsReady = true;
                foreach (var item in itemsToDispose)
                {
                    if (item != null && item.ItemViewInstance != null)
                    {
                        item.Dispose();
                    }
                }

                onComplete?.Invoke();
            });
        }

        public void Unlock(UnityAction onComplete)
        {
            var pos      = _boxSkeleton.transform.localPosition;
            var cachePos = pos;
            pos                                  += Vector3.up * 100;
            _boxSkeleton.transform.localPosition =  pos;
            _boxSkeleton.gameObject.SetActive(true);
            _boxCanvas.alpha                          =  0;
            _tween?.Kill();
            _tween = DOTween.Sequence();
            _tween.Insert(0, _adsIcon.transform.DOScale(0, 0.3f).SetEase(Ease.InBack));
            _tween.Insert(0.2f, _adsLidCanvasGroup.transform.DOScale(1.3f, 0.3f).SetEase(Ease.InBack).SetEase(Ease.InBack));
            _tween.Insert(0.2f, _adsLidCanvasGroup.DOFade(0, 0.3f));
            _tween.Insert(0.5f, _boxCanvas.DOFade(1, 0.5f));
            _tween.Insert(0.5f, _boxSkeleton.transform.DOLocalMove(cachePos, 0.5f).SetEase(Ease.OutBack));
            _tween.OnComplete(() =>
            {
                _adsIcon.SetActive(false);
                _adsButton.gameObject.SetActive(false);
                onComplete?.Invoke();
            });
            _tween.OnKill(() =>
            {
                _boxCanvas.alpha = 1;
                _boxSkeleton.transform.localPosition = cachePos;
            });
        }

        public void MoveToTarget(Vector3 targetPos
            , float duration
            , float delay = 0
            , float targetScale = 1
            , UnityAction onComplete = null)
        {
            _tween?.Kill();
            _tween = DOTween.Sequence();
            _tween.Insert(0, transform.DOJump(targetPos, 0.5f, 1, duration).SetEase(Ease.Linear));
            _tween.Insert(0, transform.DOScale(targetScale, duration).SetEase(Ease.Linear));
            _tween.OnComplete(() => onComplete?.Invoke());
            _tween.SetDelay(delay);
        }

        public void ShowOnSpawnNew(Vector3 targetPos
            , bool isAdsSlot = false
            , float duration = 0f
            , float delay = 0.1f
            , Action onComplete = null)
        {
            Reset();
            _tween?.Kill();
            _tween                        = DOTween.Sequence();
            _main.alpha                   = 0;
            _main.transform.localScale    = Vector3.one;
            _main.transform.localPosition = targetPos + Vector3.up * 100;
            if (isAdsSlot)
            {
                SetSlotAsAds();
            }

            _tween.Insert(0, _main.DOFade(1, duration).SetEase(Ease.OutBack));
            _tween.Insert(0, _main.transform.DOScale(Vector3.one, duration / 2f).SetEase(Ease.Linear));
            _tween.Insert(0, _main.transform.DOLocalMove(targetPos, duration).SetEase(Ease.OutBack));
            _tween.SetDelay(delay);
            _tween.OnComplete(() => { onComplete?.Invoke(); });
        }

        public void ReceiveItems(List<ABaseItemController> items, bool isMatchRequired, UnityAction onComplete = null)
        {
            IsReady = false;
            var validItems = items?
                .Where(item => item != null)
                .ToList();

            if (validItems == null || validItems.Count == 0)
            {
                onComplete?.Invoke();
                return;
            }

            Id                = validItems[0].ItemId;
            _isMatchedRequire = isMatchRequired;

            _tween?.Kill();
            _tween       = DOTween.Sequence();
            _icon.sprite = AssetLoadingManager.GetSprite(validItems[0].ItemId);
            _items.Clear();
            _itemsControllers.Clear();
            int index = 0;
            foreach (var item in validItems)
            {
                item.ItemViewInstance.transform.SetParent(null);
                _items.Add(item.ItemViewInstance);
                _itemsControllers.Add(item);
                item.ItemViewInstance.SpriteRenderer.SetLayer(LayerHelper.COLLECTED_ITEM_LAYER, index);
                // _tween.Insert(0, item.ItemViewInstance.transform.DOScaleX(1.1f, 0.2f).SetEase(itemScaleXCurve));
                // _tween.Insert(0, item.ItemViewInstance.transform.DOScaleY(1.1f, 0.2f).SetEase(itemScaleXCurve));

                var delay = 0.1f * index;

                _tween.Insert(delay, item.ItemViewInstance.transform.DOScaleX(DefaultScale, 0.9f).SetEase(itemScaleXCurve));
                _tween.Insert(delay, item.ItemViewInstance.transform.DOScaleY(DefaultScale, 0.9f).SetEase(itemScaleYCurve));
                _tween.Insert(delay + 0.2f, item.ItemViewInstance.transform.DOLocalRotate(new Vector3(0, 0, -30), 0.75f).SetEase(itemRotateZCurve));
                _tween.Insert(delay + 0.2f
                    , item.ItemViewInstance.transform.DOJump(_pivots[index].position, 1f, 1, 0.75f)
                        .SetEase(Ease.OutBack));
                index++;
            }

            _tween.OnComplete(() => CloseLidBox(onComplete));
        }

        public void SetAdsButtonInteractable(bool interactable)
        {
            if (_adsButton != null)
            {
                _adsButton.interactable = interactable;
            }
        }

        private void SetSlotAsAds()
        {
            _icon.gameObject.SetActive(false);
            _adsIcon.SetActive(true);
            _adsIcon.transform.localScale = Vector3.one;
            _adsButton.gameObject.SetActive(true);
            _adsButton.interactable              = true;
            _adsLidCanvasGroup.alpha             = 1;
            _adsLidImage.transform.localPosition = Vector3.zero;
            _boxCanvas.alpha                     = 0;
            _boxSkeleton.gameObject.SetActive(false);
            _boxSkeleton.transform.localPosition = _boxSkeletonOriginalPos;
        }
    }
}