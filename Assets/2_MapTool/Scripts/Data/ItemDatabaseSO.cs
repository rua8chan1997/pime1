using System;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace MapTool.Data
{
    [Serializable]
    public class ItemDefinition
    {
        public int id;
        public Sprite sprite;
    }

    [CreateAssetMenu(fileName = "ItemDatabase", menuName = "MapTool/Item Database SO")]
    public class ItemDatabaseSO : ScriptableObject
    {
        [Header("All Item Definitions")]
        public ItemDefinition[] allItems;

        public ItemDefinition FindById(int itemId)
        {
            if (allItems == null) return null;
            foreach (var item in allItems)
            {
                if (item == null) continue;
                if (item.id == itemId)
                {
                    return item;
                }
            }
            return null;
        }

        [Header("Auto Populate Sprites")]
        [Tooltip("Load all sprites from this Resources path (e.g. \"ItemSprites\").")]
        public string spriteLoadPath;

#if UNITY_EDITOR
        [ContextMenu("Load Sprites From Path")]
        public void LoadSpritesFromPath()
        {
            if (string.IsNullOrEmpty(spriteLoadPath))
            {
                Debug.LogWarning("Sprite load path is empty.");
                return;
            }

            string searchPath = spriteLoadPath;
            string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { searchPath });
            if (guids == null || guids.Length == 0)
            {
                Debug.LogWarning($"No sprites found in path: {searchPath}");
                return;
            }

            var spriteList = new System.Collections.Generic.List<ItemDefinition>();

            foreach (var guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
                if (sprite != null)
                {
                    string spriteName = sprite.name;
                    if (spriteName.StartsWith("item_"))
                    {
                        string idStr = spriteName.Substring("".Length);
                        idStr = idStr.Replace("item_", "");
                        int idValue = 0;
                        if (int.TryParse(idStr, out idValue))
                        {
                            spriteList.Add(new ItemDefinition
                            {
                                id = idValue,
                                sprite = sprite
                            });
                        }
                    }
                }
            }

            spriteList.Sort((a, b) => a.id.CompareTo(b.id));

            allItems = spriteList.ToArray();
            EditorUtility.SetDirty(this);
        }
#endif
    }
}
