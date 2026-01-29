/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-09-17
 */

using System;
using Falcon.Helpers.EventBus;
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UITeam : MonoBehaviour
    {
        public Image icon;
        public Image iconDefault;
        public Text txtName;
        public Button clanBtn;

        public void UpdateUI(int code)
        {
            GameEvent<(int, Action<int, string, Sprite>)>.Emit("falcon.modules.clan.get_user_clan", (code, Callback));
        }

        void Callback(int clanId, string clanName, Sprite clanIcon)
        {
            if (clanId != 0 && !string.IsNullOrEmpty(clanName))
            {
                txtName.text = clanName;
                icon.sprite = clanIcon;
                iconDefault.gameObject.SetActive(false);
                icon.gameObject.SetActive(true);
                clanBtn.onClick.RemoveAllListeners();
                clanBtn.interactable = true;
                clanBtn.onClick.AddListener(() =>
                {
                    GameEvent<int>.Emit("falcon.modules.clan.open_clan_info_popup", clanId);
                });
            }
            else
            {
                clanBtn.interactable = false;
                icon.gameObject.SetActive(false);
                iconDefault.gameObject.SetActive(true);
            }
        }
    }
}