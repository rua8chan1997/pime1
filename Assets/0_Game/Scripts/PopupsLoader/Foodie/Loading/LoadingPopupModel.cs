using System;

namespace Game.Popup.Loading
{
    public class LoadingPopupModel
    {
        public string     LoadingText           { get; }
        public bool       AutoEnd               { get; }
        public bool       ShowLoading           { get; }
        public Action     OnCoverAction         { get; }
        public Action     OnCoverCompleteAction { get; }
        public Action     OnBeforeCoverAction   { get; }
        public Func<bool> AutoHideCondition     { get; }

        public LoadingPopupModel(string loadingText = "Loading", bool autoEnd = true, bool showLoading = true,
            Action onCoverAction = null, Action onCoverCompleteAction = null, Action onBeforeCoverAction = null,
            Func<bool> autoHideCondition = null)
        {
            LoadingText = loadingText;
            AutoEnd = autoEnd;
            ShowLoading = showLoading;
            OnCoverAction = onCoverAction;
            OnCoverCompleteAction = onCoverCompleteAction;
            OnBeforeCoverAction = onBeforeCoverAction;
            AutoHideCondition = autoHideCondition;
        }
    }
}
