namespace Game.Gameplay.WaitingQueue
{
    using System;
    using Game.Manager;
    using UnityEngine;

    public class AdsWaitingSlotView : WaitingSlotView
    {
        public event Action OnWatchAdsClickAction;

        private void OnEnable()
        {
            if (_boxInstance)
                _boxInstance.OnAdsButtonClick += OnWatchAdsClick;
        }

        private void OnDisable()
        {
            if (_boxInstance)
                _boxInstance.OnAdsButtonClick -= OnWatchAdsClick;
        }

        protected override void OnBoxAssigned()
        {
            base.OnBoxAssigned();
            _isProcessing = false;
            if (isActiveAndEnabled && _boxInstance)
            {
                _boxInstance.OnAdsButtonClick -= OnWatchAdsClick;
                _boxInstance.OnAdsButtonClick += OnWatchAdsClick;
            }
        }

        public override void Reset()
        {
            if (_boxInstance)
            {
                _boxInstance.OnAdsButtonClick -= OnWatchAdsClick;
            }
            _isProcessing = false;
            base.Reset();
            OnWatchAdsClickAction = null;
        }

        public void OpenAfterWatchAds()
        {
            if (_boxInstance)
            {
                _boxInstance.Unlock(null);
            }
        }

        private bool _isProcessing;

        private void OnWatchAdsClick()
        {
            if (_isProcessing) return;
            if(InGameManager.Instance.LevelState != 0) return;
            
            _isProcessing = true;
            if (_boxInstance != null)
            {
                _boxInstance.SetAdsButtonInteractable(false);
            }
            Debug.Log("click");

            //AudioManager.Instance.PlaySound(AudioManager.SoundName.Click);
            //AudioManager.OnclickShake();
            OnWatchAdsClickAction?.Invoke();
        }
    }
}
