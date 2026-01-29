namespace Game.Popup
{
    using _1_An_Assets.Script.Utilities.Popup;
    using Falcon.Helpers.EventBus;
    using Game.Popup.BuyBooster;
    using Game.Popup.FeatureIntro;
    using Game.Popup.Intro;
    using Game.Popup.Loading;
    using Game.Popup.MiniShop;
    using Game.Popup.Setting;
    using Game.Popup.Win;

    public class FoodiePopupManager : PopupManager
    {
        protected override void RegisterToShowPopup()
        {
            base.RegisterToShowPopup();
            GameEvent<LoadingPopupSignal>.Register(LoadingPopupSignal.LoadingPopupKey, LoadingPopupController.ShowPopup, this);
            GameEvent<WinGamePopupSignal>.Register(WinGamePopupSignal.WinGamePopupKey, WinPopupController.ShowPopup, this);
            GameEvent<RetryPopupSignal>.Register(RetryPopupSignal.RetryPopupKey, RetryPopupController.ShowPopup, this);
            GameEvent<QuitPopupSignal>.Register(QuitPopupSignal.QuitPopupKey, QuitPopupController.ShowPopup, this);
            GameEvent<FailPopupSignal>.Register(FailPopupSignal.FailPopupKey, FailPopupController.ShowPopup, this);
            GameEvent<LoseGamePopupSignal>.Register(LoseGamePopupSignal.LoseGamePopupKey, LoseGamePopupController.ShowPopup, this);
            GameEvent<RefillHeartPopupSignal>.Register(RefillHeartPopupSignal.RefillHeartPopupKey, RefillHeartPopupController.ShowPopup, this);
            GameEvent<SettingPopupSignal>.Register(SettingPopupSignal.SettingPopupKey, SettingPopupController.ShowPopup, this);
            GameEvent<BuyBoosterPopupSignal>.Register(BuyBoosterPopupSignal.BuyBoosterPopupKey, BuyBoosterPopupController.ShowPopup, this);
            GameEvent<MiniShopPopupSignal>.Register(MiniShopPopupSignal.MiniShopPopupKey, MiniShopPopupController.ShowPopup, this);
            GameEvent<IntroPopupSignal>.Register(IntroPopupSignal.IntroPopupKey, IntroPopupController.ShowPopup, this);
            GameEvent<FeatureIntroPopupSignal>.Register(FeatureIntroPopupSignal.FeatureIntroPopupKey, FeatureIntroPopupController.ShowPopup, this);
            GameEvent<WarningPopupSignal>.Register(WarningPopupSignal.WarningPopupKey, WarningPopupController.ShowPopup, this);
            GameEvent<PurchaseFailPopupSignal>.Register(PurchaseFailPopupSignal.PurchaseFailPopupKey, PurchaseFailPopupController.ShowPopup, this);
        }

        protected override void UnregisterFromShowPopup()
        {
            base.UnregisterFromShowPopup();
            GameEvent<LoadingPopupSignal>.Unregister(LoadingPopupSignal.LoadingPopupKey, LoadingPopupController.ShowPopup, this);
            GameEvent<WinGamePopupSignal>.Unregister(WinGamePopupSignal.WinGamePopupKey, WinPopupController.ShowPopup, this);
            GameEvent<RetryPopupSignal>.Unregister(RetryPopupSignal.RetryPopupKey, RetryPopupController.ShowPopup, this);
            GameEvent<QuitPopupSignal>.Unregister(QuitPopupSignal.QuitPopupKey, QuitPopupController.ShowPopup, this);
            GameEvent<FailPopupSignal>.Unregister(FailPopupSignal.FailPopupKey, FailPopupController.ShowPopup, this);
            GameEvent<LoseGamePopupSignal>.Unregister(LoseGamePopupSignal.LoseGamePopupKey, LoseGamePopupController.ShowPopup, this);
            GameEvent<RefillHeartPopupSignal>.Unregister(RefillHeartPopupSignal.RefillHeartPopupKey, RefillHeartPopupController.ShowPopup, this);
            GameEvent<SettingPopupSignal>.Unregister(SettingPopupSignal.SettingPopupKey, SettingPopupController.ShowPopup, this);
            GameEvent<BuyBoosterPopupSignal>.Unregister(BuyBoosterPopupSignal.BuyBoosterPopupKey, BuyBoosterPopupController.ShowPopup, this);
            GameEvent<MiniShopPopupSignal>.Unregister(MiniShopPopupSignal.MiniShopPopupKey, MiniShopPopupController.ShowPopup, this);
            GameEvent<IntroPopupSignal>.Unregister(IntroPopupSignal.IntroPopupKey, IntroPopupController.ShowPopup, this);
            GameEvent<FeatureIntroPopupSignal>.Unregister(FeatureIntroPopupSignal.FeatureIntroPopupKey, FeatureIntroPopupController.ShowPopup, this);
            GameEvent<WarningPopupSignal>.Unregister(WarningPopupSignal.WarningPopupKey, WarningPopupController.ShowPopup, this);
            GameEvent<PurchaseFailPopupSignal>.Unregister(PurchaseFailPopupSignal.PurchaseFailPopupKey, PurchaseFailPopupController.ShowPopup, this);
        }
    }
}