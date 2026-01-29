using System;
using Falcon.Helpers.EventBus;
using Falcon.Modules.Core.UI.Runtime;
 
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UIPopupEditProfileName : MonoBehaviour
    {
        public Button btnExit;
        public TextMeshProUGUI txtDescription;
        public Button btnConfirm;

        public InputField inputFieldName;

        public virtual void UpdateUI(int reason)
        {
            btnExit.onClick.RemoveAllListeners();
            btnExit.onClick.AddListener(CloseThisUIPopup);

            btnConfirm.onClick.RemoveAllListeners();
            btnConfirm.onClick.AddListener(() =>
            {
                UIProfileWrapper.ChangeName(inputFieldName.text, success =>
                {
                    if (success)
                    {
                        CloseThisUIPopup();
                    }
                    else
                    {
                    }
                });
            });

            inputFieldName.text = string.Empty;
            inputFieldName.onEndEdit.RemoveAllListeners();
            inputFieldName.onEndEdit.AddListener(ChangeName);
            inputFieldName.onValueChanged.RemoveAllListeners();
            inputFieldName.onValueChanged.AddListener(ChangeName);
        }

        protected virtual void ChangeName(string newName)
        {
            inputFieldName.text = newName;
        }

        protected virtual void CloseThisUIPopup()
        {
            var allPopupStack = UIWrapper.GetAllPopupStack();
            if (allPopupStack.Count > 0)
            {
                foreach (var popup in allPopupStack)
                {
                    if (popup.name == transform.name)
                    {
                        UIWrapper.ClosePopup(transform);
                    }
                }
            }
        }
    }
}
