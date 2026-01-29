namespace Game.Popup
{
    using _1_An_Assets.Script.Utilities.Popup;
    using Falcon.Helpers.EventBus;
    using Falcon.Modules.Level.Core;
    using Falcon.Modules.Lives.Runtime;
    using Falcon.Modules.UI.Toast.Runtime;
    using Game.GameTracker;
    using Game.Manager;

    public static class QuitPopupController
    {
        private const  string    QuitPopupPath = "Quit Popup";
        private static QuitPopup quitPopup;

        public static void ShowPopup(QuitPopupSignal signal)
        {
            quitPopup = PopupsLoader.Instance.LoadPopup<QuitPopup>(QuitPopupPath);

            InGameManager.Instance.ClearResourceCache();
            GameTrackerWrapper.Instance.OnLevelFail();

            if (quitPopup != null)
            {
                quitPopup.OnReturnHomeButtonClick -= OnHomeClick;
                quitPopup.OnReturnHomeButtonClick += OnHomeClick;

                quitPopup.OnRetryButtonClick -= RetryButtonClick;
                quitPopup.OnRetryButtonClick += RetryButtonClick;

                quitPopup.OnShow(new QuitPopupModel());
            }
        }

        private static void OnHomeClick()
        {
            quitPopup.PlayQuitAnimation(() =>
            {
                quitPopup.OnClose();
            });
        }

        private static void RetryButtonClick()
        {
            void StartGameByClick()
            {
                quitPopup.OnClose();
                StaminaManager.UseStamina();
                LoadToGamePlay();
            }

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

        private static bool levelLoaded;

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
                    int levelToPlay = 10;

                    PlaySceneContext.Instance.StartGame(levelToPlay, false, false);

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

        private static void GotoShop() { GameEvent<MiniShopPopupSignal>.Emit(MiniShopPopupSignal.MiniShopPopupKey, null); }
    }
}