namespace Game.Popup
{
    using System.Collections.Generic;
    using _1_An_Assets.Script.Utilities.Popup;
    using Falcon.Helpers.EventBus;
    using Game.Events;
    using Game.GameTracker;

    public static class LoseGamePopupController
    {
        private const  string        PopupPath = "Lose Popup";
        private static LoseGamePopup popup;
        private static int           revivePrice;
        private static int           level;
        private static List<string>  loseReasons = new List<string>();

        public static void ShowPopup(LoseGamePopupSignal signal)
        {
            popup = PopupsLoader.Instance.LoadPopup<LoseGamePopup>(PopupPath);
            level = signal.Level;
            loseReasons.Add(signal.LoseReason);

            if (popup == null) return;

            bool canShowAds = true;
            revivePrice = 900;

            popup.OnPlayOnCoinClickAction -= OnPlayOnCoinClick;
            popup.OnPlayOnCoinClickAction += OnPlayOnCoinClick;

            popup.OnPlayOnAdsClickAction -= OnPlayOnAdsClick;
            popup.OnPlayOnAdsClickAction += OnPlayOnAdsClick;

            popup.OnFailClickAction -= OnFailClick;
            popup.OnFailClickAction += OnFailClick;

            var model = new LoseGamePopupModel
            {
                loseReason    = signal.LoseReason,
                title         = GetLoseReason(signal.LoseReason),
                revivePrice   = revivePrice,
                showAdsButton = canShowAds
            };

            popup.OnShow(model);
        }

        public static void ClosePopup() { popup?.OnClose(); }

        private static void OnPlayOnCoinClick()
        {
        }

        private static void OnPlayOnAdsClick()
        {
        }

        private static void ReviveSuccess(bool byAds)
        {
            popup.OnClose();
            GameEvent<ContinueGameSignal>.Emit(GameEventConst.CONTINUE_GAME, new ContinueGameSignal() { loseReasons = loseReasons });
            loseReasons.Clear();
            GameTrackerWrapper.Instance.OnReviveUsed(byAds);
        }

        private static void OnFailClick()
        {
            var resources = new Dictionary<string, int>();

            resources.Add("Heart", 1);

            var starAmount = 0; //StarResourceManager.GetCachedValue();

            if (starAmount > 0)
            {
                resources.Add("Star", (int)starAmount);
            }

            popup.PlayFailAnimation(() =>
            {
                GameEvent<FailPopupSignal>.Emit(FailPopupSignal.FailPopupKey,
                    new FailPopupSignal(2, level, resources));
            });
        }

        private static string GetLoseReason(string key)
        {
            switch (key)
            {
                case "TIME_OUT":
                    return "Time Out";
                case "OUT_OF_GRILL":
                    return "Out Of Grill";
                case "OUT_OF_WAITING_QUEUE":
                    return "Out Of Box";
                default:
                    return key;
            }
        }

        private static void GotoShop() { GameEvent<MiniShopPopupSignal>.Emit(MiniShopPopupSignal.MiniShopPopupKey, null); }
    }
}