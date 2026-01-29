using UnityEngine;
using System.Collections.Generic;
using System.Linq;
 

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UISelectBadge : MonoBehaviour
    {
        public UIPrefabProfileCustomize prefabCustomize;
        public int CurrentIndex => _currentIndex;

        private UIPopupEditProfile _manager;
        private int _currentIndex;
        private List<int> _data = new List<int>();

        public virtual void ChangeIndex(int index)
        {
            //Cache
            _currentIndex = index;
            _manager.currentBadgeId = index;
            //_manager.badge.SendMessage("ActiveItem", index);

        }

        public virtual void UpdateUI(UIPopupEditProfile manager, int currentIndex)
        {
            //Cache
            _manager = manager;
            _currentIndex = currentIndex;

            _data.Clear();

            var defaultData = UIProfileWrapper.ListBadgeDefault;
            var customizeData = new List<int>();

            //Customize Data Exclude defaultData
            foreach (var item in prefabCustomize.items)
            {
                if (!defaultData.Contains(item.id))
                {
                    customizeData.Add(item.id);
                }
            }

            _data = defaultData.Concat(customizeData).OrderBy(x => x).ToList();

        }
    }
}
