namespace Game.Popup.Win
{
    using System;
    using DG.Tweening;
     
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class NewFeatureBar : MonoBehaviour
    {
        [SerializeField] private Image           _nextMechanicIcon;
        [SerializeField] private TextMeshProUGUI _progressText;
        [SerializeField] private RectTransform   _progressRect;
        [SerializeField] private RectTransform   _progressMask;
        [SerializeField] private Image           _lock;
        [SerializeField] private Transform       _mainIconContainer;
        [SerializeField] private DesFx desFx;

        private Sequence      _sequence;

        private int _currentLevel;
        private int _prevUnlockLevel;
        private int _nextUnlockLevel;
        private int _progress;
        private int _baseProgress;
        private bool _isUnlocked;

        public void Init()
        {
            _sequence?.Kill();
            
            if (_progressRect != null)
            {
                _progressRect.localScale = new Vector3(0, 1, 1);
                _progressRect.sizeDelta = new Vector2(0, _progressRect.sizeDelta.y);
            }
            
            if (_progressText != null)
            {
                _progressText.text = string.Empty;
            }
            
            if (_lock != null)
            {
                Color lockColor = _lock.color;
                lockColor.a = 1f;
                _lock.color = lockColor;
                _lock.transform.localScale = Vector3.one;
            }
            
            if (_nextMechanicIcon != null)
            {
                _nextMechanicIcon.color = Color.gray;
            }
            
            if (_mainIconContainer != null)
            {
                _mainIconContainer.localScale = Vector3.one;
            }
        }

        public void Setup(int currentLevel, int prevUnlockLevel, int nextUnlockLevel, Sprite mechanicSprite)
        {
            _currentLevel = currentLevel;
            _prevUnlockLevel = prevUnlockLevel;
            _nextUnlockLevel = nextUnlockLevel;
            _progress = currentLevel - prevUnlockLevel + 1;
            _baseProgress = nextUnlockLevel - prevUnlockLevel;

            if (_baseProgress <= 0)
            {
                _isUnlocked = false;
                return;
            }

            _isUnlocked = _progress == _baseProgress;

            if (_nextMechanicIcon != null)
            {
                _nextMechanicIcon.sprite = mechanicSprite;
                _nextMechanicIcon.color = Color.gray;
            }

            if (_progressRect != null && _progressMask != null)
            {
                _progressRect.sizeDelta = new Vector2((_progress / (float)_baseProgress) * _progressMask.rect.width, _progressRect.sizeDelta.y);
                _progressRect.localScale = new Vector3(0, 1, 1);
            }

            if (_progressText != null)
            {
                _progressText.text = $"{_progress}/{_baseProgress}";
            }

            if (_lock != null)
            {
                _lock.color = Color.white;
                _lock.transform.localScale = Vector3.one;
            }
        }
        
         
        public void UpdateProgressAnim(Action onUnlockSuccess)
        {
            try
            {
                if (_baseProgress <= 0)
                {
                    return;
                }

                _sequence?.Kill();
                _sequence = DOTween.Sequence();
                
                _sequence.Append(_progressRect.DOScaleX(1, 0.5f).OnComplete(() =>
                {
                    desFx.Play();
                }).SetEase(Ease.Linear));
                
                if (_isUnlocked)
                {
                    _sequence.Append(_mainIconContainer.DOScale(1.2f, 0.2f).SetLoops(2, LoopType.Yoyo));
                    _sequence.Insert(0.7f, _lock.DOFade(0, 0.3f));
                    _sequence.Insert(0.7f, _lock.transform.DOScale(1.2f, 0.3f));
                    _sequence.Insert(0.7f, _nextMechanicIcon.DOColor(Color.white, 0.3f));
                    _sequence.OnComplete(() => onUnlockSuccess?.Invoke());
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }

            return;
        }
    }
}