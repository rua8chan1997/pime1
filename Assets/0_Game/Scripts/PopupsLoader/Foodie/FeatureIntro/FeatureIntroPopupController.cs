namespace Game.Popup.FeatureIntro
{
    using System;
    using _1_An_Assets.Script.Utilities.Popup;
    using Game.Gameplay.Utilities;

    public static class FeatureIntroPopupController
    {
        private const  string            FeatureIntroPopupPath = "FeatureIntro";
        private static FeatureIntroPopup featureIntroPopup;
        private static  Action            onPopupClose;
        
        public static void ShowPopup(FeatureIntroPopupSignal signal)
        {
            featureIntroPopup = PopupsLoader.Instance.LoadPopup<FeatureIntroPopup>(FeatureIntroPopupPath);

            if (featureIntroPopup != null)
            {
                featureIntroPopup.OnCloseClickAction -= OnClose;
                featureIntroPopup.OnCloseClickAction += OnClose;

                featureIntroPopup.OnClaimClickAction -= OnClaim;
                featureIntroPopup.OnClaimClickAction += OnClaim;

                var model = new FeatureIntroPopupData
                {
                    Title = signal.Title,
                    Description = signal.Description, 
                    Icon = AssetLoadingManager.GetFeatureTutSprite(signal.Title)
                };

                onPopupClose = signal.OnClosePopup;

                featureIntroPopup.OnShow(model);
            }
        }

        private static void OnClose()
        {
            featureIntroPopup?.OnClose();
            onPopupClose?.Invoke();
            onPopupClose = null;
        }

        private static void OnClaim()
        {
            featureIntroPopup?.OnClose();
            onPopupClose?.Invoke();
            onPopupClose = null;
        }
    }
}

