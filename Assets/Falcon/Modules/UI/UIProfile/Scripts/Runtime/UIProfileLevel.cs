/*
 * Author: namnx
 * Email: namnx@falcongames.com
 * Company: Falcon Games
 * Date: 2025-09-18
 */

using System;
using Falcon.Helpers.EventBus;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UIProfileLevel : MonoBehaviour
    {
        public UICountry uiCountry;
        public TextMeshProUGUI txtLevel;

        public void UpdateUI(int code)
        {
            if (!UIProfileWrapper.UIProfileConfig.useModuleCountry)
            {
                uiCountry.gameObject.SetActive(false);
            }
            else
            {
                uiCountry.gameObject.SetActive(true);
            }

            GameEvent<(Sprite icon, string id, int value)>.Register(
                Const.EVENT_ON_GET_PROFILE_STATISTIC + "_highestlevel", UpdateUI_Stats, this);
        }

        private void OnDisable()
        {
            GameEvent<(Sprite icon, string id, int value)>.Unregister(
                Const.EVENT_ON_GET_PROFILE_STATISTIC + "_highestlevel", UpdateUI_Stats, this);
        }

        private void UpdateUI_Stats((Sprite icon, string id, int value) data)
        {
            txtLevel.SetText($"{data.value}");
        }

        public void ActiveItem(string countryCode)
        {
            uiCountry.UpdateUI(countryCode);
        }
    }
}