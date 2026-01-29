namespace Game.Popup.Setting
{
    using System;
    using _1_An_Assets.Script.Utilities.Popup;
    using UnityEngine;
    using UnityEngine.UI;

    public class SettingPopup : PopupView<SettingPopupModel>
    {
        [SerializeField] private RectTransform           _settingGroup;
        [SerializeField] private ToggleSettingButton _vibrationButton;
        [SerializeField] private ToggleSettingButton _musicButton;
        [SerializeField] private ToggleSettingButton _soundButton;

        [SerializeField] private float _outGameSettingHeight;
        [SerializeField] private float _inGameSettingHeight;

        [Header("InGame")] [SerializeField] private GameObject _inGameGroup;
        [SerializeField]                    private Button     _retryButton;
        [SerializeField]                    private Button     _homeButton;

        [Header("OutGame")] [SerializeField] private GameObject _outGameGroup;
        [SerializeField]                     private Button     _languageButton;
        [SerializeField]                     private Button     _restoreButton;

        [Header("Close")] [SerializeField] private Button _closeButton;

        public event Action<bool> OnVibrationChanged;
        public event Action<bool> OnMusicChanged;
        public event Action<bool> OnSoundChanged;
        public event Action       OnRetryClick;
        public event Action       OnHomeClick;
        public event Action       OnLanguageClick;
        public event Action       OnRestoreClick;
        public event Action       OnCloseClick;

        protected override void Awake()
        {
            base.Awake();

            if (_closeButton != null)
            {
                _closeButton.onClick.RemoveAllListeners();
                _closeButton.onClick.AddListener(() => OnCloseClick?.Invoke());
            }

            if (_retryButton != null)
            {
                _retryButton.onClick.RemoveAllListeners();
                _retryButton.onClick.AddListener(() => OnRetryClick?.Invoke());
            }

            if (_homeButton != null)
            {
                _homeButton.onClick.RemoveAllListeners();
                _homeButton.onClick.AddListener(() => OnHomeClick?.Invoke());
            }

            if (_languageButton != null)
            {
                _languageButton.onClick.RemoveAllListeners();
                _languageButton.onClick.AddListener(() => OnLanguageClick?.Invoke());
            }

            if (_restoreButton != null)
            {
                _restoreButton.onClick.RemoveAllListeners();
                _restoreButton.onClick.AddListener(() => OnRestoreClick?.Invoke());
            }
        }

        public override void OnShow(SettingPopupModel model)
        {
            base.OnShow(model);
            InitView();
            SubscribeToSettings();
        }

        public override void OnClose()
        {
            UnsubscribeFromSettings();
            base.OnClose();
        }

        private void InitView()
        {
            _inGameGroup.SetActive(Model.IsInGame);
            _outGameGroup.SetActive(!Model.IsInGame);
            _settingGroup.sizeDelta = new Vector2(_settingGroup.sizeDelta.x, Model.IsInGame ? _inGameSettingHeight : _outGameSettingHeight);

        }

        private void SubscribeToSettings()
        {
        }

        private void UnsubscribeFromSettings()
        {

        }

        private void OnVibrationToggleChanged(bool value)
        {
            OnVibrationChanged?.Invoke(value);
        }

        private void OnMusicToggleChanged(bool value)
        {
            OnMusicChanged?.Invoke(value);
        }

        private void OnSoundToggleChanged(bool value)
        {
            OnSoundChanged?.Invoke(value);
        }

        private void UpdateVibrationUI(bool value)
        {
            if (_vibrationButton != null)
            {
                _vibrationButton.SetUp(value, OnVibrationToggleChanged);
            }
        }

        private void UpdateMusicUI(bool value)
        {
            if (_musicButton != null)
            {
                _musicButton.SetUp(value, OnMusicToggleChanged);
            }
        }

        private void UpdateSoundUI(bool value)
        {
            if (_soundButton != null)
            {
                _soundButton.SetUp(value, OnSoundToggleChanged);
            }
        }
    }
}