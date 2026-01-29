using _1_An_Assets.Script.Utilities.Popup;
using Game.Popup;
using UnityEngine;

public static class EditInfoPopupController
{
    private const  string            EditInfoPopupPath = "EditInfo";
    private static EditInfoPopup     _editInfoPopup;
    
    public static void ShowPopup(EditInfoPopupData model)
    {
        _editInfoPopup = PopupsLoader.Instance.LoadPopup<EditInfoPopup>(EditInfoPopupPath);

        if (_editInfoPopup != null)
        {
            _editInfoPopup.OnShow(model);
        }
    }
}
