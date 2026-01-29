namespace Game.Popup.BuyBooster
{
    using _1_An_Assets.Script.Utilities.Popup;
    using Falcon.Helpers.EventBus;

    public static class BuyBoosterPopupController
    {
        private const  string          BuyBoosterPopupPath = "BuyBoosterPopup";
        private static BuyBoosterPopup buyBoosterPopup;
        private static BuyBoosterModel model;

        public static void ShowPopup(BuyBoosterPopupSignal signal)
        {
            model = new BuyBoosterModel()
            {
                boosterType = signal.BoosterType,
                amount      = signal.Amount,
                price       = signal.Price,
            };

            buyBoosterPopup = PopupsLoader.Instance.LoadPopup<BuyBoosterPopup>(BuyBoosterPopupPath);

            if (buyBoosterPopup != null)
            {
                buyBoosterPopup.OnClickClose -= OnClose;
                buyBoosterPopup.OnClickClose += OnClose;

                buyBoosterPopup.OnClickBuyBooster -= OnBuyByCoin;
                buyBoosterPopup.OnClickBuyBooster += OnBuyByCoin;

                buyBoosterPopup.OnClickAdsButton -= OnBuyByAds;
                buyBoosterPopup.OnClickAdsButton += OnBuyByAds;

                buyBoosterPopup.OnShow(model);
            }
        }

        private static void OnBuyByAds()
        {
        }

        private static void OnBuyByCoin()
        {
        }

        private static void OnClose() { buyBoosterPopup?.OnClose(); }
    }
}