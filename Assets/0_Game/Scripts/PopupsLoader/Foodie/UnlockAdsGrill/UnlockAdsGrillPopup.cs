namespace Game.Popup.UnlockAdsGrill
{
    using System;
    using _1_An_Assets.Script.Utilities.Popup;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class UnlockAdsGrillPopup : PopupView<UnlockAdsGrillPopupModel>
    {
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _descriptionText;
        [SerializeField] private Image            _iconImage;
        [SerializeField] private TextMeshProUGUI _priceText;
        [SerializeField] private Button           _closeButton;
        [SerializeField] private Button           _watchAdsButton;
        [SerializeField] private Button           _buyByGoldButton;

        public event Action OnClickClose;
        public event Action OnClickWatchAds;
        public event Action OnClickBuyByGold;

        private void OnEnable()
        {
            _closeButton.onClick.AddListener(OnCloseButtonClicked);
            _watchAdsButton.onClick.AddListener(OnWatchAdsButtonClicked);
            _buyByGoldButton.onClick.AddListener(OnBuyByGoldButtonClicked);
        }

        private void OnDisable()
        {
            _closeButton.onClick.RemoveAllListeners();
            _watchAdsButton.onClick.RemoveAllListeners();
            _buyByGoldButton.onClick.RemoveAllListeners();
        }

        public override void OnShow(UnlockAdsGrillPopupModel model)
        {
            base.OnShow(model);
            _priceText.text = $"<sprite=0> {model.price}";
        }

        private void OnCloseButtonClicked()
        {
            OnClickClose?.Invoke();
        }

        private void OnWatchAdsButtonClicked()
        {
            OnClickWatchAds?.Invoke();
        }

        private void OnBuyByGoldButtonClicked()
        {
            OnClickBuyByGold?.Invoke();
        }
    }
}