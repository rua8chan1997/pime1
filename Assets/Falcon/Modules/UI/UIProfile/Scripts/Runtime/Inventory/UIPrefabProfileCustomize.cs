/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-18
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UIPrefabProfileCustomize : MonoBehaviour
    {
        public List<Item> items = new List<Item>();

        [Serializable]
        public class Item
        {
            public int id;
            public Transform transform;
        }

        public virtual void ActiveItem(int id)
        {
            foreach (var item in items) item.transform.gameObject.SetActive(false);

            {
                var item = items.Find(x => x.id == id);
                if (item != null)
                {
                    item.transform.gameObject.SetActive(true);
                }
                else
                {
                    var itemDefault = items.Find(x => x.id == 0);
                    if (itemDefault != null) itemDefault.transform.gameObject.SetActive(true);
                }
            }
        }

        public virtual Transform GetItem(int id)
        {
            foreach (var item in items)
            {
                if (item.id == id) return item.transform;
            }

            return null;
        }

        public virtual List<Item> GetListItem()
        {
            return items;
        }
    }
}
