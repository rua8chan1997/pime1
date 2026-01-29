using System;
using _1_An_Assets.Script.Utilities.Popup;
using Falcon.Helpers.EventBus;
using Falcon.Modules.UI.Toast.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EditInfoPopupData
{

}
public class EditInfoPopup : PopupView<EditInfoPopupData>
{
    [SerializeField] private Button closeButton, btnSave, btnEditName;
    [SerializeField] private AvatarUI avatarUI;
    [SerializeField] private TMP_InputField inputName;
    [SerializeField] private GameObject equippedField;
    private bool _nameChanged;
    
    private string newName = "";
    protected override void Awake()
    {
        base.Awake();
        closeButton.onClick.AddListener(OnCloseClick);
        btnEditName.onClick.AddListener(BtnEditNameClick);
        btnSave.onClick.AddListener(BtnSave);
        inputName.onEndEdit.AddListener(OnNameSubmit);
    }
    
    public override void OnShow(EditInfoPopupData model)
    {
        base.OnShow(model);
        InitView();
    }
    private void InitView()
    {
        _nameChanged = false;
        bool setSaveActive = _nameChanged;
        btnSave.gameObject.SetActive(setSaveActive);
        equippedField.gameObject.SetActive(!setSaveActive);
    }
    public void OnChangeName()
    {
    }
    public void BtnEditNameClick()
    {
        inputName.Select();
    }
    public void OnNameSubmit(string name)
    {
    }
    private void InitInputName()
    {
        inputName.text = inputName.text.Trim();
        for (int i = 0; i < inputName.text.Length; i++)
        {
            inputName.text = inputName.text.Replace("  ", " ");
        }
        if (inputName.text.Length > 16)
        {
            inputName.text = inputName.text.Substring(0, 16) + "...";
        }
    }
    public void BtnSave()
    {
        OnClose();
    }
    public void OnCloseClick()
    {
        OnClose();
    }
}