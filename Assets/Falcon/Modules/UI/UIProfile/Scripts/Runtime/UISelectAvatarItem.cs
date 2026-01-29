/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-11
 */

using System;
using Falcon.Helpers.EventBus;
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UISelectAvatarItem : MonoBehaviour
    {
        public UIPrefabProfileCustomize avatar;
        public Button btnSelect;
        public RectTransform rectSelected;
        public RectTransform rectLock;
        private UISelectAvatar _selectAvatar;

        public virtual void SetItemData(int itemIndex, UISelectAvatar manager)
        {
            _selectAvatar = manager;
            var fbId = UIProfileWrapper.UIProfileConfig.idAvatarFacebook;
            var isUnlocked = itemIndex == fbId || UIProfileWrapper.IsAvatarUnlocked(itemIndex);

            avatar.ActiveItem(itemIndex);

            btnSelect.onClick.RemoveAllListeners();

            rectSelected.gameObject.SetActive(itemIndex == manager.CurrentIndex);
            rectLock.gameObject.SetActive(!isUnlocked);
        }
    }
}