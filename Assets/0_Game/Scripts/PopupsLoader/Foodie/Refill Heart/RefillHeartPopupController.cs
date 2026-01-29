using _1_An_Assets.Script.Utilities.Popup;
using Falcon.Modules.Lives.Runtime;
using Game.Popup;
using System;

public static class RefillHeartPopupController
{
    private const  string                RefillHeartPopupPath = "RefillHeart";
    private static RefillHeartPopup      refillHeartPopup;
    private static RefillHeartPopupModel model;

    public static void ShowPopup(RefillHeartPopupSignal signal)
    {
        model = new RefillHeartPopupModel
        {
            PopupTitle          = signal.PopupTitle,
            CoinPrice           = signal.CoinPrice,
            HeartQuantityByCoin = signal.HeartQuantityByCoin,
            HeartQuantityByAds  = signal.HeartQuantityByAds,
            CloseAfterSuccess   = signal.IsClosePopupOnSuccess,
            CloseAfterFailure   = signal.IsClosePopupOnFailure,
            OnRefillSuccess     = signal.OnRefillSuccess,
            OnRefillFailed      = signal.OnRefillFailed
        };

        refillHeartPopup = PopupsLoader.Instance.LoadPopup<RefillHeartPopup>(RefillHeartPopupPath);

        if (refillHeartPopup != null)
        {
            refillHeartPopup.OnWatchClickAction -= OnWatchClick;
            refillHeartPopup.OnWatchClickAction += OnWatchClick;

            refillHeartPopup.OnCoinClickAction -= OnCoinClick;
            refillHeartPopup.OnCoinClickAction += OnCoinClick;

            refillHeartPopup.OnCloseClickAction -= OnCloseClick;
            refillHeartPopup.OnCloseClickAction += OnCloseClick;

            refillHeartPopup.OnShow(model);
        }
    }

    private static void OnWatchClick()
    {
      
    }

    private static void OnCoinClick()
    {
        bool canRefill = !StaminaManager.IsMaxStamina() && StaminaManager.GetStaminaQuantity() < StaminaManager.GetMaxStamina();

        if (!canRefill)
        {
            model?.OnRefillFailed?.Invoke();
            if (model != null && model.CloseAfterFailure)
            {
                refillHeartPopup.OnClose();
            }

            return;
        }
        int quantityToRefill = model.HeartQuantityByCoin;
        int maxStamina       = StaminaManager.GetMaxStamina();
        int currentStamina   = StaminaManager.GetStaminaQuantity();
        int actualRefill     = Math.Min(quantityToRefill, maxStamina - currentStamina);

        if (actualRefill > 0)
        {
            StaminaManager.IncreaseStamina(actualRefill);
            model?.OnRefillSuccess?.Invoke();
            if (model != null && model.CloseAfterSuccess)
            {
                refillHeartPopup.OnClose();
            }
        }
        else
        {

            model?.OnRefillFailed?.Invoke();
            if (model != null && model.CloseAfterFailure)
            {
                refillHeartPopup.OnClose();
            }
        }
    }

    private static void OnCloseClick()
    {
        refillHeartPopup?.OnClose();
    }
}