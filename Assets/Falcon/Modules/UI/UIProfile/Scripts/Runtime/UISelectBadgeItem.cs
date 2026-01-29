/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-08-29
*/

using Falcon.Helpers.EventBus;
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UISelectBadgeItem : MonoBehaviour
    {
        public UIPrefabProfileCustomize badge;
        public Button btnSelect;
        public RectTransform rectSelected;
        public RectTransform rectLock;

        public virtual void SetItemData(int itemIndex, UISelectBadge manager)
        {
            var isUnlocked = UIProfileWrapper.IsBadgeUnlocked(itemIndex);

            badge.ActiveItem(itemIndex);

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
