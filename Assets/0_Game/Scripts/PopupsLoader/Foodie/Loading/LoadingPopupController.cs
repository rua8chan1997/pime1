namespace Game.Popup.Loading
{
    using _1_An_Assets.Script.Utilities.Popup;

    public static class LoadingPopupController
    {
        private static string loadingPopupName = "LoadingPopup";

        public static void ShowPopup(LoadingPopupSignal signal)
        {
            var model = new LoadingPopupModel(
                loadingText: signal.LoadingText,
                autoEnd: signal.AutoEnd,
                showLoading: signal.ShowLoading,
                onCoverAction: signal.OnCoverAction,
                onBeforeCoverAction: signal.OnBeforeCoverAction,
                onCoverCompleteAction: signal.OnCoverCompleteAction,
                autoHideCondition: signal.AutoHideCondition);
            
            var view = PopupsLoader.Instance.LoadPopup<LoadingPopup>(loadingPopupName);
            if (view != null)
            {
                view.OnShow(model);
            }
        }
    }
}