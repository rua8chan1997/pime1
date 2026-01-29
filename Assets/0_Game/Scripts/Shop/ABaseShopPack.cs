using Newtonsoft.Json;

namespace Game.Shop
{
    using System;
    using System.Collections.Generic;
    using Falcon.Modules.Lives.Runtime;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public abstract class ABaseShopPack : MonoBehaviour
    {
        [Header("UI References")] [SerializeField]
        protected Button _purchaseButton;

        [SerializeField] protected TextMeshProUGUI _priceText;
        [SerializeField] protected TextMeshProUGUI _rewardText;

        protected PackData _packData;
        private   string   _idPack;
        private   bool     _isSettingUp;

        protected virtual void Awake()
        {
            if (_purchaseButton != null)
            {
                _purchaseButton.onClick.RemoveAllListeners();
                _purchaseButton.onClick.AddListener(OnPurchaseButtonClicked);
            }
        }

        protected virtual void OnDestroy()
        {
            if (_purchaseButton != null)
            {
                _purchaseButton.onClick.RemoveAllListeners();
            }
        }

        protected virtual void OnEnable()
        {
            if (_packData == null)
            {
                return;
            }
        }

        public void Setup(string idPack)
        {
            _idPack   = idPack;
            _packData = PackDataManager.GetPackDataById(idPack);
            if (_packData == null)
            {
                Debug.LogError($"PackData not found for idPack: {idPack}");
                return;
            }

            UpdateUI();
        }

        protected virtual async void UpdateUI()
        {
            try
            {
                if (_packData == null) return;

                UpdateRewardUI();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }


        protected abstract void UpdateRewardUI();

        private void OnPurchaseButtonClicked()
        {
            if (_packData == null || string.IsNullOrEmpty(_packData.productId))
            {
                Debug.LogError($"Cannot purchase: PackData or productId is null for {_idPack}");
                return;
            }

            if (_purchaseButton != null)
            {
                _purchaseButton.interactable = false;
            }

        }
        protected virtual void OnPurchaseFailed()
        {
            if (_purchaseButton != null)
            {
                _purchaseButton.interactable = true;
            }

            PurchaseFailPopupController.ShowPopup(new PurchaseFailPopupSignal());
        }

        protected virtual void ReceiveItems(Dictionary<string, int> listReward)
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

                        break;
                }
            }
        }
    }
}