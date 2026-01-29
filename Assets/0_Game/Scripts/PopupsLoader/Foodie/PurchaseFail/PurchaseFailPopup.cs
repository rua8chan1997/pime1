using _1_An_Assets.Script.Utilities.Popup;
using UnityEngine;

public class PurchaseFailPopupSignal
{
    public static readonly string PurchaseFailPopupKey = "foodie.purchase_fail_popup";
}
public class PurchaseFailPopupModel
{
    
}
public class PurchaseFailPopup : PopupView<PurchaseFailPopupModel>
{
    protected override void OnCompleteShow()
    {
        base.OnCompleteShow();
        Debug.Log("lose");
        //AudioManager.Instance.PlaySound(AudioManager.SoundName.Level_Lose);
    }
}
