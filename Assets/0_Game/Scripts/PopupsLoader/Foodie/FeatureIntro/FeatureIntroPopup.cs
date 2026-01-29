namespace Game.Popup.FeatureIntro
{
    using System;
    using _1_An_Assets.Script.Utilities.Popup;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class FeatureIntroPopupData
    {
        public string Title       { get; set; }
        public string Description { get; set; }
        public Sprite Icon        { get; set; }
    }

    public class FeatureIntroPopup : PopupView<FeatureIntroPopupData>
    {
        [SerializeField] private Image           _image;
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private TextMeshProUGUI _description;
        [SerializeField] private Button          _claimButton;
        [SerializeField] private Button          _closeButton;

        public event Action OnCloseClickAction;
        public event Action OnClaimClickAction;

        protected override void Awake()
        {
            base.Awake();

            if (_closeButton != null)
            {
                _closeButton.onClick.RemoveAllListeners();
                _closeButton.onClick.AddListener(() => OnCloseClickAction?.Invoke());
            }

            if (_claimButton != null)
            {
                _claimButton.onClick.RemoveAllListeners();
                _claimButton.onClick.AddListener(() => OnClaimClickAction?.Invoke());
            }
        }

        public override void OnShow(FeatureIntroPopupData model)
        {
            base.OnShow(model);
            InitView();
        }

        private void InitView()
        {
            if (_title != null && Model != null)
            {
                _title.text = Model.Title;
            }

            if (_description != null && Model != null)
            {
                _description.text = Model.Description;
            }

            if (_image != null && Model != null)
            {
                _image.sprite = Model.Icon;
                _image.SetNativeSize();
            }
        }
    }
}