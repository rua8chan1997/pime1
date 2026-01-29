using _1_An_Assets.Script.Utilities.Popup;
using Falcon.Helpers.EventBus;
using Game.Events;
using Game.Popup;

public static class RetryPopupController
{
    private const  string     RetryPopupPath = "Retry Popup";
    private static RetryPopup retryPopup;
    private static int        level;

    public static void ShowPopup(RetryPopupSignal signal)
    {
        retryPopup = PopupsLoader.Instance.LoadPopup<RetryPopup>(RetryPopupPath);
        level      = signal.Level;
        
        if (retryPopup != null)
        {
            retryPopup.OnRetryClickAction -= OnRetryClick;
            retryPopup.OnRetryClickAction += OnRetryClick;

            retryPopup.OnCloseClickAction -= OnCloseClick;
            retryPopup.OnCloseClickAction += OnCloseClick;

            var model = new RetryPopupModel { CurrentLevel = signal.Level };
            retryPopup.OnShow(model);
        }
    }

    private static void OnRetryClick()
    {
        retryPopup.PlayRetryAnimation(() =>
        {
            retryPopup.OnClose();

            GameEvent<StartLevelSignal>.Emit(GameEventConst.START_GAME, new StartLevelSignal() { levelIndex = level});
        });
    }

    private static void OnCloseClick()
    {
        retryPopup.OnClose();
    }

}