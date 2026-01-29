using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Falcon.Helpers.EventBus;
 

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UISelectAvatar : MonoBehaviour
    {
        public UIPrefabProfileCustomize prefabCustomize;
        public int CurrentIndex => _currentIndex;

        private UIPopupEditProfile _manager;
        private int _currentIndex;
        private List<int> _data = new List<int>();

        public virtual void ChangeIndex(int index)
        {
        }

        public virtual void UpdateUI(UIPopupEditProfile manager, int currentIndex)
        {
            //Cache
            _manager = manager;
            _currentIndex = currentIndex;

            // _data.Clear();

            var defaultData = UIProfileWrapper.ListAvatarDefault;
            var customizeData = new List<int>();

            //Customize Data Exclude defaultData
            foreach (var item in prefabCustomize.items)
            {
                if (!defaultData.Contains(item.id))
                {
                    customizeData.Add(item.id);
                }
            }

            // Merge Default and Customize Data
            _data = defaultData.Concat(customizeData).OrderBy(x => x).ToList();

            bool fbExists = GameRequest<bool>.Request(Const.EVENT_FACEBOOK_EXISTS);
        }
    }
}