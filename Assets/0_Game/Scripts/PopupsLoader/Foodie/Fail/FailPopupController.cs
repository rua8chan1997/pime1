namespace Game.Popup
{
    using System.Collections.Generic;
    using _1_An_Assets.Script.Utilities.Popup;
    using Falcon.Helpers.EventBus;
    using Falcon.Modules.Lives.Runtime;
    using Falcon.Modules.UI.Toast.Runtime;
    using Game.GameTracker;
    using Game.Manager;

    public static class FailPopupController
    {
        private const  string                  FailPopupPath = "Fail Popup";
        private static FailPopup               _failPopup;
        private static int                     _level;
        private static Dictionary<string, int> _resources;
        private static int                     _failMode;

        public static void ShowPopup(FailPopupSignal signal)
        {
            _failPopup = PopupsLoader.Instance.LoadPopup<FailPopup>(FailPopupPath);
            _level     = signal.Level;
            _resources = signal.Resources;
            _failMode  = signal.FailMode;

            if (_failPopup != null)
            {
                _failPopup.OnCloseClickAction -= OnCloseClick;
                _failPopup.OnCloseClickAction += OnCloseClick;

                _failPopup.OnHomeClickAction -= OnLeaveClick;
                _failPopup.OnHomeClickAction += OnLeaveClick;

                var model = new FailPopupModel { CurrentLevel = _level, ResourceValues = _resources };
                _failPopup.OnShow(model);
            }
        }

        private static void OnCloseClick() { _failPopup.OnClose(); }

        private static void OnLeaveClick()
        {
            StaminaManager.ClearCacheStamina();

            LoseGamePopupController.ClosePopup();
            _failPopup.OnClose();
            // AdsManager.ShowInterstitial(AdsManager.InterAdsType.Lose_Level_IV, where: "Failed Popup", level: _level);
            if (_failMode == 2)
            {
                OpenQuitPopup();
            }
            else if (_failMode == 1)
            {
                InGameManager.Instance.ClearResourceCache();
            }
            else
            {
                void StartGameByClick()
                {
                    GameTrackerWrapper.Instance.OnLevelRetry();
                    StaminaManager.UseStamina();
                    LoadToGamePlay();
                }
                
                _failPopup.OnClose();
                if (!StaminaManager.CanUseStamina())
                {
                    //Show refill stamina popup tai day
                    int currentLives = StaminaManager.GetStaminaQuantity();
                    int maxLives     = StaminaManager.GetMaxStamina();

                    int needToFullFill = maxLives - currentLives;
                    return;
                }
                
                StartGameByClick();
            }
        }

        private static void OpenQuitPopup() { GameEvent<QuitPopupSignal>.Emit(QuitPopupSignal.QuitPopupKey, new QuitPopupSignal()); }

        private static bool levelLoaded = false;

        private static void LoadToGamePlay()
        {
            levelLoaded = false;

            var signal = new LoadingPopupSignal(
                loadingText: "Loading...",
                autoEnd: true,
                showLoading: true,
                autoHideCondition: () => levelLoaded,
                onCoverAction: () =>
                {
                    levelLoaded = true;
                }
            );
            GameEvent<LoadingPopupSignal>.Emit(LoadingPopupSignal.LoadingPopupKey, signal);
        }
        
        private static void OnRefillHeartFailed()
        {
            GameEvent<string>.Emit(Const.EVENT_OPEN_UI, "Get more coins !!!");
            GotoShop();
        }

        private static void GotoShop()
        {
            GameEvent<MiniShopPopupSignal>.Emit(MiniShopPopupSignal.MiniShopPopupKey, null);
        }
    }
}