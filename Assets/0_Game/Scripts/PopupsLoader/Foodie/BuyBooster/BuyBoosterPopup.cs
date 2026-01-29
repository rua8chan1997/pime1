namespace Game.Popup.BuyBooster
{
    using System;
    using _1_An_Assets.Script.Utilities.Popup;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class BuyBoosterPopup : PopupView<BuyBoosterModel>
    {
        [SerializeField] private TextMeshProUGUI _titlePopup;
        [SerializeField] private TextMeshProUGUI _priceText;
        [SerializeField] private Image           _boosterImage;
        [SerializeField] private TextMeshProUGUI _amountText;
        [SerializeField] private Button          _closeButton;
        [SerializeField] private Button          _buyButton;
        [SerializeField] private Button          _adsButton;
        
        public event Action OnClickBuyBooster;
        public event Action OnClickAdsButton;
        public event Action OnClickClose;

        private void OnEnable()
        {
            _closeButton.onClick.AddListener(OnCloseButtonClicked);
            _buyButton.onClick.AddListener(OnBuyButtonClicked);
            _adsButton.onClick.AddListener(OnAdsButtonClicked);
        }

        private void OnDisable()
        {
            _closeButton.onClick.RemoveAllListeners();
            _buyButton.onClick.RemoveAllListeners();
            _adsButton.onClick.RemoveAllListeners();
        }

        public override void OnShow(BuyBoosterModel model)
        {
            base.OnShow(model);

        }

        private void OnCloseButtonClicked()
        {
            OnClickClose?.Invoke();
        }

        private void OnBuyButtonClicked()
        {
            OnClickBuyBooster?.Invoke();
        }

        private void OnAdsButtonClicked()
        {
            OnClickAdsButton?.Invoke();
        }
    }
}