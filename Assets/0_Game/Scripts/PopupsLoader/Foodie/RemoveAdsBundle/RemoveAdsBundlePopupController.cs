namespace Game.Popup.RemoveAdsBundle
{
    using System;
    using System.Collections.Generic;
    using _1_An_Assets.Script.Utilities.Popup;
    using Falcon.Helpers.EventBus;
    using Falcon.Modules.Lives.Runtime;
    using Falcon.Modules.UI.Reward.Runtime;
    using Game.Shop;

    public static class RemoveAdsBundlePopupController
    {
        private const string PopupPath = "Remove Ads Bundle Popup";
        private const string IdPack = "Remove_ADS_Bundle";

        private static RemoveAdsBundlePopup _popup;
        private static RemoveAdsBundlePopupModel _model;
        private static PackData _packData;
        private static UnityEngine.UI.Button _removeAdsBundleButton;

        public static void ShowPopup(RemoveAdsBundlePopupSignal signal)
        {
            _removeAdsBundleButton = signal.RemoveAdsBundleButton;
            _packData = PackDataManager.GetPackDataById(IdPack);
            if (_packData == null)
            {
                return;
            }

            _popup = PopupsLoader.Instance.LoadPopup<RemoveAdsBundlePopup>(PopupPath);

            if (_popup != null)
            {
                _popup.OnCloseClick -= OnClose;
                _popup.OnCloseClick += OnClose;

                _popup.OnPurchaseClick -= OnPurchase;
                _popup.OnPurchaseClick += OnPurchase;

                _model = new RemoveAdsBundlePopupModel
                {
                    PriceText = "..."
                };

                _popup.OnShow(_model);
            }
        }

        private static async void UpdatePrice()
        {
            if (_packData == null || string.IsNullOrEmpty(_packData.productId))
            {
                return;
            }
        }

        private static void OnIapInitialized()
        {
            UpdatePrice();
        }

        private static void OnPurchase()
        {
            if (_packData == null || string.IsNullOrEmpty(_packData.productId))
            {
                return;
            }
            _popup?.SetPurchaseInteractable(false);
        }

        private static void OnPurchaseSuccess()
        {
            _popup?.SetPurchaseInteractable(true);

            if (_packData == null)
            {
                return;
            }

            var fakeReward = new List<(string, long)>();

            foreach (var reward in _packData.rewards)
            {
                fakeReward.Add((reward.Key, reward.Value));
            }

            GameEvent<(List<(string id, long value)> rewards, string title, string description)>.Emit(UIReward.EVENT_ENTRY_LIST, (fakeReward, "Purchase Successful!", string.Empty));
            ReceiveItems(_packData.rewards);
            RefreshHomePageButton();
            OnClose();
        }

        private static void OnClose()
        {
            _popup?.OnClose();
        }

        private static void RefreshHomePageButton()
        {
     
        }

        private static void ReceiveItems(Dictionary<string, int> listReward)
        {
            foreach (var reward in listReward)
            {
                switch (reward.Key)
                {
                    case nameof(RewardType.Gold):
                        break;
                    case nameof(RewardType.unlimited_live):
                        StaminaManager.AddUnlimitedStaminaTime(reward.Value / 1000);
                        break;
                    case nameof(RewardType.BoosterShovel):
                    case nameof(RewardType.BoosterAddPlate):
                    case nameof(RewardType.BoosterFridge):
                    case nameof(RewardType.BoosterShuffle):
                        break;
                    default:
                        if (reward.Key.Contains("Gold"))
                        {
                        }

                        break;
                }
            }
        }
    }
}
