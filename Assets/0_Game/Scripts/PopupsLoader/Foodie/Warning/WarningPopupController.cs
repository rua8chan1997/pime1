using System;
using _1_An_Assets.Script.Utilities.Popup;
using Game.Gameplay.Utilities;
using Game.Popup;
using Game.Popup.FeatureIntro;
using UnityEngine;

public static class WarningPopupController
{
    private const  string            WarningPopupPath = "Warning";
    private static WarningPopup      warningPopup;
        
    public static void ShowPopup(WarningPopupSignal signal)
    {
        warningPopup = PopupsLoader.Instance.LoadPopup<WarningPopup>(WarningPopupPath);

        if (warningPopup != null)
        {
            warningPopup.onCloseAction += signal.OnClosePopup;
            var model = new WarningPopupData
            {
                Level = signal.WarningLevel
            };
            warningPopup.OnShow(model);
        }
    }
}
