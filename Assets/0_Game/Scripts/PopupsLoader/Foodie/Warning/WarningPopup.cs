using System;
using _1_An_Assets.Script.Utilities.Popup;
using Game.Scripts.Level;
using UnityEngine;

public class WarningPopupData
{
    public int Level { get; set; }
}

public class WarningPopup :  PopupView<WarningPopupData>
{
    [SerializeField] private GameObject hardObject, superHardObject;
    //public event Action OnCloseAction;
    
    public override void OnShow(WarningPopupData model)
    {
        base.OnShow(model);
        InitView();
    }

    private void InitView()
    {
        LevelType levelType = LevelType.Hard;
        if (Model.Level % 10 == 0) levelType = LevelType.SuperHard;
        if (hardObject != null) hardObject.SetActive(levelType == LevelType.Hard);
        if (superHardObject != null) superHardObject.SetActive(levelType == LevelType.SuperHard);
    }


    protected override void OnCompleteShow()
    {
        base.OnCompleteShow();
        Debug.Log("Warning");

        //AudioManager.Instance.PlaySound(AudioManager.SoundName.Warning);
    }
}
