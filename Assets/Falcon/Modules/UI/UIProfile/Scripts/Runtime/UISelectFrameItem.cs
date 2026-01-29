/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-11
*/

using Falcon.Helpers.EventBus;
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UISelectFrameItem : MonoBehaviour
    {
        public UIPrefabProfileCustomize avatarFrame;
        public Button btnSelect;
        public RectTransform rectSelected;
        public RectTransform rectLock;

        public virtual void SetItemData(int itemIndex, UISelectFrame manager)
        {
            var isUnlocked = UIProfileWrapper.IsFrameUnlocked(itemIndex);

            avatarFrame.ActiveItem(itemIndex);

            btnSelect.onClick.RemoveAllListeners();
            btnSelect.onClick.AddListener(() =>
            {
                if (isUnlocked) manager.ChangeIndex(itemIndex);
            });

            rectSelected.gameObject.SetActive(itemIndex == manager.CurrentIndex);
            rectLock.gameObject.SetActive(!isUnlocked);
        }
    }
}
