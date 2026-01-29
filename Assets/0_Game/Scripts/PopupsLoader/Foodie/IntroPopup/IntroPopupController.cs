namespace Game.Popup.Intro
{
    using _1_An_Assets.Script.Utilities.Popup;
    using Falcon.Helpers.EventBus;
    using Falcon.Modules.Level.Core;
    using Falcon.Modules.Lives.Runtime;
    using Game.Manager;
    using Game.Popup;
    using Game.Shop;

    public static class IntroPopupController
    {
        private const  string     IntroPopupPath = "IntroPopup";
        private static IntroPopup _introPopup;

        public static void ShowPopup(IntroPopupSignal signal)
        {
            _introPopup = PopupsLoader.Instance.LoadPopup<IntroPopup>(IntroPopupPath);

            if (_introPopup != null)
            {
                _introPopup.OnCloseButtonClicked -= OnClose;
                _introPopup.OnCloseButtonClicked += OnClose;

                _introPopup.OnPlayButtonClicked -= OnPlayNormal;
                _introPopup.OnPlayButtonClicked += OnPlayNormal;

                _introPopup.OnPlayWithBoosterClicked -= OnPlayWithAds;
                _introPopup.OnPlayWithBoosterClicked += OnPlayWithAds;

                var model = new IntroPopupModel
                {
                    CurrentMagicWand = GetMagicWandQuantity(),
                    CurrentHammer    = GetHammerQuantity()
                };

                _introPopup.OnShow(model);
            }
        }

        private static int GetMagicWandQuantity() { return 1; }

        private static int GetHammerQuantity() { return 1; }

        private static void OnClose() { _introPopup?.OnClose(); }

        private static void OnPlayNormal()
        {
            OnClose();
            LoadToGameplayNormal();
        }

        private static void OnPlayWithAds() { LoadToGameplayWithBooster(); }

        static bool levelLoaded;

        private static void LoadToGameplayNormal()
        {
            levelLoaded = false;

            var signal = new LoadingPopupSignal(
                loadingText: "Loading...",
                autoEnd: true,
                showLoading: true,
                autoHideCondition: () => levelLoaded,
                onCoverAction: StartGame
            );
            GameEvent<LoadingPopupSignal>.Emit(LoadingPopupSignal.LoadingPopupKey, signal);
        }

        private static void LoadToGameplayWithBooster()
        {
           
        }

        private static void StartGame()
        {
            int levelToPlay = 10;

            UseSelectedPreBoosters();

            StaminaManager.UseStamina();
            PlaySceneContext.Instance.StartGame(levelToPlay, _introPopup.IsMagicWandSelected, _introPopup.IsHammerSelected);

            levelLoaded = true;
        }

        private static void StartGameWithBooster()
        {
            int levelToPlay = 10;

            UseSelectedPreBoosters();

            StaminaManager.UseStamina();
            PlaySceneContext.Instance.StartGame(levelToPlay, _introPopup.IsMagicWandSelected, _introPopup.IsHammerSelected);

            levelLoaded = true;
        }

        private static void UseSelectedPreBoosters()
        {
            if (_introPopup == null) return;

        }
    }
}