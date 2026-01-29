namespace Game.Popup.Win
{
    using _1_An_Assets.Script.Utilities.Popup;
    using Falcon.Helpers.EventBus;
    using Game.GameTracker;
    using Game.Manager;
    using Game.Scripts.Level;
    using UnityEngine;

    public class WinPopupModel
    {
        public LevelData levelData;
        public int       coin;
    }

    public static class WinPopupController
    {
        private const  string        WinGamePopupPath = "Win Popup";
        private static WinPopup      winPopup;
        private static WinPopupModel model;

        public static void ShowPopup(WinGamePopupSignal signal)
        {
            model = new WinPopupModel()
            {
                levelData = signal.LevelData,
                coin      = signal.Coin
            };

            winPopup = PopupsLoader.Instance.LoadPopup<WinPopup>(WinGamePopupPath);

            if (winPopup != null)
            {
                winPopup.OnContinueClickAction -= OnContinueClick;
                winPopup.OnContinueClickAction += OnContinueClick;

                winPopup.OnAdsBonusRewardClickAction -= OnAdsClick;
                winPopup.OnAdsBonusRewardClickAction += OnAdsClick;

                winPopup.OnShow(model);
            }
            
            GameTrackerWrapper.Instance.OnLevelWin();
            Debug.Log("Level_Win");
        }
        
        private static void OnContinueClick()
        {
            ClosePopup();
                NextLevel();
        }

        private static void OnAdsClick(float xValue)
        {
           
        }
        private static void NextLevel()
        {
            LoadToGameplayNormal();
        }

        private static bool levelLoaded = false;
        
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
        
        private static void StartGame()
        {
            int levelToPlay = 10;

            PlaySceneContext.Instance.StartGame(levelToPlay, false, false);

            levelLoaded = true;
        }

        private static void ClosePopup()
        {
            winPopup.OnClose();
        }
    }
}