namespace Game.Gameplay.GrillBoard
{
    using System;
    using Game.Manager;
    using Game.Popup.UnlockAdsGrill;
    using Spine;
    using Spine.Unity;
    using UnityEngine;
    using UnityEngine.EventSystems;

    public class AdsGrillBoardView : NormalGrillBoardView
    {
        private const int UnlockPrice = 250;

        [SerializeField] private SkeletonAnimation _adsSkeletonAnimation;

        public Action onWatchAdsSuccess;

        private bool       _isOpened;
        private bool       _isPendingOpened;
        private TrackEntry _currentTrackEntry;

        public override void OnPointerClick(PointerEventData eventData)
        {
            if(InGameManager.Instance.LevelState != 0) return;
            Debug.Log("click");

            //AudioManager.Instance.PlaySound(AudioManager.SoundName.Click);
            //AudioManager.OnclickShake();
            if (_isOpened || _isPendingOpened)
            {
                base.OnPointerClick(eventData);
                return;
            }

            ShowUnlockPopup();
        }

        private void ShowUnlockPopup()
        {
            UnlockAdsGrillPopupController.ShowPopup(UnlockPrice, OnUnlockSuccess);
        }

        private void OnUnlockSuccess()
        {
            onWatchAdsSuccess?.Invoke();
        }

        public void OnAdsWatchSuccess()
        {
            if (_isOpened) return;
            _isPendingOpened = true;
            OpenAfterWatchAds();
        }

        private void OpenAfterWatchAds()
        {
            if (_adsSkeletonAnimation == null) return;

            UnsubscribeFromTrackEntry();

            _adsSkeletonAnimation.gameObject.SetActive(true);
            
            TrackEntry firstTrack = _adsSkeletonAnimation.AnimationState.SetAnimation(0, "Open-clock", false);
            TrackEntry secondTrack = _adsSkeletonAnimation.AnimationState.AddAnimation(0, "Open", false, 0f);
            
            _currentTrackEntry = secondTrack;
            _currentTrackEntry.Complete += OnOpenSequenceComplete;
            _currentTrackEntry.End += OnOpenSequenceComplete;
        }

        private void OnOpenSequenceComplete(TrackEntry entry)
        {
            UnsubscribeFromTrackEntry();
            _isOpened = true;
            _adsSkeletonAnimation.gameObject.SetActive(false);
        }

        private void UnsubscribeFromTrackEntry()
        {
            if (_currentTrackEntry != null)
            {
                _currentTrackEntry.Complete -= OnOpenSequenceComplete;
                _currentTrackEntry.End -= OnOpenSequenceComplete;
                _currentTrackEntry = null;
            }
        }

        public override void Reset()
        {
            base.Reset();
            _isOpened        = false;
            _isPendingOpened = false;
            
            UnsubscribeFromTrackEntry();

            if (_adsSkeletonAnimation != null)
            {
                _adsSkeletonAnimation.gameObject.SetActive(true);
                _adsSkeletonAnimation.AnimationState.SetAnimation(0, "Idle-clock", true);
            }
        }

        public override bool HasAvailableSlot()
        {
            if (!_isOpened) return false;
            return base.HasAvailableSlot();
        }

        private void OnDisable()
        {
            UnsubscribeFromTrackEntry();
        }
    }
}