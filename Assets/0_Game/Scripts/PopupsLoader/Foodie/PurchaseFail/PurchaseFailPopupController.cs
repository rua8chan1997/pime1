using _1_An_Assets.Script.Utilities.Popup;
using UnityEngine;

public static class PurchaseFailPopupController
{
    private static string purchaseFailPopupName = "Purchase Fail Popup";
    
    public static void ShowPopup(PurchaseFailPopupSignal signal)
    {
        var model = new PurchaseFailPopupModel();
        var view = PopupsLoader.Instance.LoadPopup<PurchaseFailPopup>(purchaseFailPopupName);
        if (view != null)
        {
            view.OnShow(model);
        }
    }
}
