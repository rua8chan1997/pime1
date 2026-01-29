namespace Game.Gameplay.RequirementQueue.Specific
{
    using System;
    using DG.Tweening;
    using UnityEngine;
    using UnityEngine.UI;

    public class AdsRequirementSlotView : RequirementSlotView
    {
        [SerializeField] private Button _watchAdsButton;
        [SerializeField] private Image _adsTrans;

        public event Action OnWatchAdsClickAction;
        private Sequence _seq;
        private Vector3 _lidPos;
        private Vector3 _adsIconPos;

        private void Awake()
        {
            _watchAdsButton.onClick.AddListener(OnWatchAdsClick);
        }

        public override void Reset()
        {
            base.Reset();
            OnWatchAdsClickAction = null;
            _seq?.Kill();
            _adsTrans.transform.localRotation = Quaternion.identity;
            _adsTrans.color = Color.white;
        }

        public void OpenAfterWatchAds()
        {
            _seq?.Kill();
            _seq = DOTween.Sequence();
        }

        private void OnWatchAdsClick()
        {
            Debug.Log("click");
            //AudioManager.Instance.PlaySound(AudioManager.SoundName.Click);
            //AudioManager.OnclickShake();
            OnWatchAdsClickAction?.Invoke();
        }

        public override void PlayPopAnimation(Action onComplete)
        {
            _seq?.Kill();
            _seq = DOTween.Sequence();
            _seq.Insert(0, _adsTrans.transform.DORotate(new Vector3(0, 0, 180), 0.4f).SetEase(Ease.InBack));
            _seq.Insert(0.25f, _adsTrans.DOFade(0, 0.1f).SetEase(Ease.InBack));
            _seq.OnComplete(() => onComplete?.Invoke());
        }
    }
}
