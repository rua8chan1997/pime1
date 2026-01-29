namespace Game.Popup.MiniShop
{
    using System;
    using _1_An_Assets.Script.Utilities.Popup;
    using UnityEngine;
    using UnityEngine.UI;

    public class MiniShopPopup : PopupView<MiniShopModel>
    {
        [SerializeField] private Button _btnMoreOffer, _btnClose;


        public event Action OnClickClose;
        
        protected override void Awake()
        {
            base.Awake();
            _btnMoreOffer.onClick.RemoveAllListeners();
            _btnMoreOffer.onClick.AddListener(OnClickMoreOffer);
            
            _btnClose.onClick.RemoveAllListeners();
            _btnClose.onClick.AddListener(OnCloseClick);
        }

        private void OnEnable()
        {
        }

        private void OnClickMoreOffer()
        {
        }

        private void OnCloseClick()
        {
            OnClickClose?.Invoke();
        }
    }
}