namespace Game.Popup.Setting
{
    using System.Collections.Generic;
    using _1_An_Assets.Script.Utilities.Popup;
    using Falcon.Helpers.EventBus;
    using Falcon.Modules.Level.Core;
    using Falcon.Modules.UI.Toast.Runtime;
    using Game.Popup;

    public static class SettingPopupController
    {
        private const  string       SettingPopupPath = "Setting Popup";
        private static SettingPopup _settingPopup;

        public static void ShowPopup(SettingPopupSignal signal)
        {
            _settingPopup = PopupsLoader.Instance.LoadPopup<SettingPopup>(SettingPopupPath);

            if (_settingPopup != null)
            {
                _settingPopup.OnVibrationChanged -= OnVibrationChanged;
                _settingPopup.OnVibrationChanged += OnVibrationChanged;

                _settingPopup.OnMusicChanged -= OnMusicChanged;
                _settingPopup.OnMusicChanged += OnMusicChanged;

                _settingPopup.OnSoundChanged -= OnSoundChanged;
                _settingPopup.OnSoundChanged += OnSoundChanged;

                _settingPopup.OnCloseClick -= OnClose;
                _settingPopup.OnCloseClick += OnClose;

                _settingPopup.OnHomeClick -= OnHomeClick;
                _settingPopup.OnHomeClick += OnHomeClick;

                _settingPopup.OnRetryClick -= OnRetryClick;
                _settingPopup.OnRetryClick += OnRetryClick;

                _settingPopup.OnLanguageClick -= OnLanguageClick;
                _settingPopup.OnLanguageClick += OnLanguageClick;

                _settingPopup.OnRestoreClick -= OnRestoreClick;
                _settingPopup.OnRestoreClick += OnRestoreClick;

                var model = new SettingPopupModel(signal.IsInGame);
                _settingPopup.OnShow(model);
            }
        }

        private static void OnVibrationChanged(bool value) { }

        private static void OnMusicChanged(bool value) { }

        private static void OnSoundChanged(bool value) { }

        private static void OnClose() { _settingPopup?.OnClose(); }

        private static void OnHomeClick()
        {
            _settingPopup?.OnClose();
            GoHome();
        }

        private static void OnRetryClick()
        {
            _settingPopup?.OnClose();
            Retry();
        }

        private static void OnLanguageClick()
        {
            GameEvent<string>.Emit(Const.EVENT_OPEN_UI, "Coming Soon !");
        }

        private static void OnRestoreClick()
        {
            GameEvent<string>.Emit(Const.EVENT_OPEN_UI, "Coming Soon !");
        }

        private static void GoHome()
        {
            var resources = new Dictionary<string, int> { { "Heart", 1 } };

            var starAmount = 0;// StarResourceManager.GetCachedValue();

            if (starAmount > 0)
            {
                resources.Add("Star", (int)starAmount);
            }

            var level =10;
            GameEvent<FailPopupSignal>.Emit(FailPopupSignal.FailPopupKey, new FailPopupSignal(1, level, resources));
        }

        private static void Retry()
        {
            var resources = new Dictionary<string, int> { { "Heart", 1 } };

            var starAmount = 0; //StarResourceManager.GetCachedValue();

            if (starAmount > 0)
            {
                resources.Add("Star", (int)starAmount);
            }

            var level = 10;
            GameEvent<FailPopupSignal>.Emit(FailPopupSignal.FailPopupKey, new FailPopupSignal(3, level, resources));
        }
    }
}