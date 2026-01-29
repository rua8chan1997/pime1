namespace Game.Popup.UnlockAdsGrill
{
    using System;
    using _1_An_Assets.Script.Utilities.Popup;
    using Falcon.Helpers.EventBus;
    using Game.Popup;

    public static class UnlockAdsGrillPopupController
    {
        private const string UnlockAdsGrillPopupPath = "UnlockAdsGrillPopup";
        private static UnlockAdsGrillPopup unlockAdsGrillPopup;
        private static UnlockAdsGrillPopupModel model;

        public static void ShowPopup(int price, Action onUnlockSuccess)
        {
            model = new UnlockAdsGrillPopupModel()
            {
                price           = price,
                onUnlockSuccess = onUnlockSuccess
            };

            unlockAdsGrillPopup = PopupsLoader.Instance.LoadPopup<UnlockAdsGrillPopup>(UnlockAdsGrillPopupPath);

            if (unlockAdsGrillPopup != null)
            {
                unlockAdsGrillPopup.OnClickClose -= OnClose;
                unlockAdsGrillPopup.OnClickClose += OnClose;
                unlockAdsGrillPopup.OnClickBuyByGold -= OnBuyByGold;
                unlockAdsGrillPopup.OnClickBuyByGold += OnBuyByGold;

                unlockAdsGrillPopup.OnShow(model);
            }
        }

        private static void OnBuyByGold()
        {
  
        }

        private static void OnUnlockSuccess()
        {
            model?.onUnlockSuccess?.Invoke();
            OnClose();
        }

        private static void OnClose()
        {
            unlockAdsGrillPopup?.OnClose();
            model = null;
        }
    }
}