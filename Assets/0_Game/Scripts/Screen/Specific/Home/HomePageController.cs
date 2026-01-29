using Falcon.Helpers.EventBus;
using Falcon.Modules.Level.Core;
using Falcon.Modules.Lives.Runtime;
using Game.Manager;
using Game.Popup;
using Game.Popup.RemoveAdsBundle;
using Const = Falcon.Modules.UI.Toast.Runtime.Const;

public class HomePageController : PageController<HomePage>
{
    protected override void InitialLoadData()
    {
        var levelIndex = 10;
        _view.SetLevelText(levelIndex);
    }

    protected override void RegisterViewEvents()
    {
        _view.OnPlayButtonClicked -= HandlePlayButtonClick;
        _view.OnPlayButtonClicked += HandlePlayButtonClick;
        _view.OnSettingButtonClicked -= HandleSettingButtonClick;
        _view.OnSettingButtonClicked += HandleSettingButtonClick;
        _view.OnRemoveAdsBundleButtonClicked -= HandleRemoveAdsBundleButtonClick;
        _view.OnRemoveAdsBundleButtonClicked += HandleRemoveAdsBundleButtonClick;
    }
    protected override void UnregisterViewEvents()
    {
        _view.OnPlayButtonClicked -= HandlePlayButtonClick;
        _view.OnSettingButtonClicked -= HandleSettingButtonClick;
        _view.OnRemoveAdsBundleButtonClicked -= HandleRemoveAdsBundleButtonClick;
    }

    private void HandlePlayButtonClick()
    {
        if (!StaminaManager.CanUseStamina())
        {
            //Show refill stamina popup tai day
            int currentLives = StaminaManager.GetStaminaQuantity();
            int maxLives = StaminaManager.GetMaxStamina();

            int needToFullFill = maxLives - currentLives;

            return;
        }

        OpenIntroPopup();
    }

    private void HandleSettingButtonClick()
    {
        GameEvent<SettingPopupSignal>.Emit(SettingPopupSignal.SettingPopupKey, new SettingPopupSignal(isInGame: false));
    }

    private void OnRefillHeartFailed()
    {
        GameEvent<string>.Emit(Const.EVENT_OPEN_UI, "Get more coins !!!");
        GotoShop();
    }

    private void HandleRemoveAdsBundleButtonClick()
    {
        RemoveAdsBundlePopupController.ShowPopup(new RemoveAdsBundlePopupSignal(_view.GetRemoveAdsBundleButton()));
    }

    private void GotoShop() { OutGameManager.Instance.GotoShopPage(); }

    private void OpenIntroPopup() { GameEvent<IntroPopupSignal>.Emit(IntroPopupSignal.IntroPopupKey, new IntroPopupSignal()); }
}