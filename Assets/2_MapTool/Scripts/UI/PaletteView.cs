using System;
using System.Collections.Generic;
using Game.Scripts.Level;
using MapTool.Data;
using MapTool.Core;
using TMPro;
using UnityEngine;

namespace MapTool.UI
{
    /// <summary>
    /// Manages the palette panel UI on the left.
    /// Displays lists of available rows, grills, or items to be placed on the map.
    /// </summary>
    public class PaletteView : MonoBehaviour
    {
        [Header("Setup")]
        [SerializeField] private Canvas canvas;
        [SerializeField] private Transform iconContainer;
        
        [Header("Prefabs")]
        [SerializeField] private DraggableGrillIcon grillIconPrefab;
        [SerializeField] private DraggableItemIcon itemIconPrefab;
        
        [Header("Databases")]
        [SerializeField] private ItemDatabaseSO itemDatabase;
        

        public void ShowGrillPalette()
        {
            ClearPalette();
            if (grillIconPrefab == null) return;

            var validGrillTypes = MechanicHelper.GetValidMechanics(MechanicContext.Grill);
            foreach (MechanicType type in validGrillTypes)
            {
                DraggableGrillIcon icon = Instantiate(grillIconPrefab, iconContainer);
                icon.Initialize(type, canvas.transform);
            }
            
            gameObject.SetActive(true);
        }

        public void ShowItemPalette(IReadOnlyDictionary<int, int> availableItems)
        {
            ClearPalette();
            if (itemIconPrefab == null || itemDatabase == null || availableItems == null) return;

            foreach (var kvp in availableItems)
            {
                if (kvp.Value <= 0) continue;
                var itemDef = itemDatabase.FindById(kvp.Key);
                if (itemDef == null) continue;

                for (int i = 0; i < kvp.Value; i++)
                {
                    DraggableItemIcon icon = Instantiate(itemIconPrefab, iconContainer);
                    icon.Initialize(itemDef, canvas.transform);
                }
            }

            gameObject.SetActive(iconContainer.childCount > 0);
        }

        private void ClearPalette()
        {
            foreach (Transform child in iconContainer)
            {
                Destroy(child.gameObject);
            }
        }
    }
}
