/*
 * Author: dongvv
 * Email: dongvv@falcongames.com
 * Company: Falcon Games
 * Date: 2025-08-28
*/

using System;
using System.Collections.Generic;
 
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UIPrefabProfileCustomizeStyleName : MonoBehaviour
    {
        public List<Item> items = new List<Item>();
        public Vector2 fontSizeRange = new Vector2(3, 30);
        public TextAnchor alignment = TextAnchor.MiddleCenter;

        [Serializable]
        public class Item
        {
            public int id;
            public Text text;
        }

        protected virtual void Awake()
        {
            foreach (var item in items)
            {
                var bestFit = item.text.resizeTextForBestFit;
                if (bestFit)
                {
                    item.text.resizeTextMinSize = (int)fontSizeRange.x;
                    item.text.resizeTextMaxSize = (int)fontSizeRange.y;
                }
                item.text.alignment = alignment;
            }
        }

        public virtual void ActiveItem(int id)
        {
            foreach (var item in items) item.text.gameObject.SetActive(false);

            {
                var item = items.Find(x => x.id == id);
                if (item != null)
                {
                    item.text.gameObject.SetActive(true);
                }
                else
                {
                    var itemDefault = items.Find(x => x.id == 0);
                    if (itemDefault != null) itemDefault.text.gameObject.SetActive(true);
                }
            }
        }

        public virtual void ActiveItem((int id, string strText) data)
        {
            var id = data.id;
            var strText = data.strText;

            ActiveItem(id);
            var item = GetItem(id);
            if (item != null) item.text = strText;
        }

        public virtual Text GetItem(int id)
        {
            foreach (var item in items)
            {
                if (item.id == id) return item.text;
            }

            var itemDefault = items.Find(x => x.id == 0);
            if (itemDefault != null) return itemDefault.text;

            return null;
        }

        public virtual List<Item> GetListItem()
        {
            return items;
        }
    }
}
