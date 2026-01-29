namespace Game.Popup.RemoveAdsBundle
{
    using System;
    using _1_An_Assets.Script.Utilities.Popup;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class RemoveAdsBundlePopup : PopupView<RemoveAdsBundlePopupModel>
    {
        [SerializeField] private Button _closeButton;
        [SerializeField] private Button _purchaseButton;
        [SerializeField] private TextMeshProUGUI _priceText;
        [SerializeField] private GameObject _skeleton;

        public event Action OnCloseClick;
        public event Action OnPurchaseClick;

        protected override void Awake()
        {
            base.Awake();

            if (_closeButton != null)
            {
                _closeButton.onClick.RemoveAllListeners();
                _closeButton.onClick.AddListener(OnCloseClicked);
            }

            if (_purchaseButton != null)
            {
                _purchaseButton.onClick.RemoveAllListeners();
                _purchaseButton.onClick.AddListener(OnPurchaseClicked);
            }
        }

        public override void OnShow(RemoveAdsBundlePopupModel model)
        {
            base.OnShow(model);
            _skeleton.gameObject.SetActive(true);
            SetPriceText(model.PriceText);
            SetPurchaseInteractable(true);
        }

        public void SetPriceText(string priceText)
        {
            if (_priceText != null)
            {
                _priceText.text = priceText;
            }
        }

        public void SetPurchaseInteractable(bool interactable)
        {
            if (_purchaseButton != null)
            {
                _purchaseButton.interactable = interactable;
            }
        }

        private void OnCloseClicked()
        {
            OnCloseClick?.Invoke();
        }

        private void OnPurchaseClicked()
        {
            OnPurchaseClick?.Invoke();
        }

        public override void OnClose()
        {
            base.OnClose();
            _skeleton.gameObject.SetActive(false);
        }
    }
}
