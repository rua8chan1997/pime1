namespace Game.Popup.Intro
{
    using System;
    using Falcon.Helpers.EventBus;
    using Falcon.Modules.UI.Toast.Runtime;
    using Game.Gameplay.Booster;
    using Game.Popup;
    using Game.Shop;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class PreBoosterSelectionFrame : MonoBehaviour
    {
        [SerializeField] private int             _boosterIndex;
        [SerializeField] private RewardType      _boosterType;
        [SerializeField] private TextMeshProUGUI _numberText;
        [SerializeField] private GameObject      _selected;
        [SerializeField] private GameObject      _unSelected;
        [SerializeField] private Button          _button;
        [SerializeField] private Image           _background;
        [SerializeField] private Sprite          _unselectedSprite;
        [SerializeField] private Sprite          _selectedSprite;
        [SerializeField] private GameObject      _lock;
        [SerializeField] private GameObject      _status;
        [SerializeField] private Image           _boosterIcon;
        [SerializeField] private TextMeshProUGUI _boosterText;
        [SerializeField] private Sprite          _lockIcon, _normalIcon;

        private bool _isSelected;
        private int  _currentNumber;
        private bool _isLock;
        private int  _lockLevel;
             

        public int  BoosterIndex => _boosterIndex;
        public bool IsSelected   => _isSelected;
        public bool CanSelect    => _currentNumber > 0;

        public event Action<PreBoosterSelectionFrame> OnFrameClicked;

        private void Awake()
        {
            if (_button == null)
            {
                _button = GetComponent<Button>();
            }
        }

        private void OnEnable()
        {
            if (_button != null)
            {
                _button.onClick.AddListener(OnButtonClicked);
            }

        }

        private void OnDisable()
        {
            if (_button != null)
            {
                _button.onClick.RemoveListener(OnButtonClicked);
            }

        }

        public void Init(int number, bool isLocked = false, int lockLevel = 10)
        {
            _currentNumber = number;
            UpdateNumberDisplay();
            SetSelected(false);
            _lockLevel = lockLevel;
            _isLock = isLocked;
            _boosterText.text = $"Lv.{lockLevel}";
            _lock.SetActive(isLocked);
            _boosterIcon.sprite = isLocked ? _lockIcon : _normalIcon;
            _status.SetActive(!isLocked);
        }

        public void SetSelected(bool selected)
        {
            if (_isSelected == selected) return;

            _isSelected = selected;

            if (_isSelected)
            {
                OnSelect();
            }
            else
            {
                OnDeselect();
            }
        }

        private void OnSelect()
        {
            if (_selected != null)
            {
                _selected.SetActive(true);
                _background.sprite = _selectedSprite;
            }

            if (_unSelected != null)
            {
                _unSelected.gameObject.SetActive(false);
            }
        }

        private void OnDeselect()
        {
            if (_selected != null)
            {
                _selected.SetActive(false);
            }

            if (_unSelected != null)
            {
                _unSelected.gameObject.SetActive(true);
                _background.sprite = _unselectedSprite;
            }
        }

        private void UpdateNumberDisplay()
        {
            if (_numberText != null)
            {
                _numberText.text = _currentNumber.ToString();
            }
        }

        private void OnButtonClicked()
        {
            if (_isLock)
            {
                GameEvent<string>.Emit(Const.EVENT_OPEN_UI, $"Unlock at level {_lockLevel}");
                return;
            }
            
            if (_currentNumber <= 0)
            {
                ShowBuyBoosterPopup();
                return;
            }

            OnFrameClicked?.Invoke(this);
        }

        private void ShowBuyBoosterPopup()
        {
            int amount = BoosterConfig.BuyBoosterQuantity;
            int price  = BoosterConfig.GetBoosterPrice(_boosterType);

            GameEvent<BuyBoosterPopupSignal>.Emit(BuyBoosterPopupSignal.BuyBoosterPopupKey,
                new BuyBoosterPopupSignal(_boosterType, amount, price));
        }

        private void OnBoosterQuantityChanged(long newQuantity, string source)
        {
            _currentNumber = (int)newQuantity;
            UpdateNumberDisplay();
        }
    }
}