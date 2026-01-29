using System;
using MapTool.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MapTool.UI
{
    public class ItemSlotView : MonoBehaviour, IDropHandler
    {
        public event Action<DraggableItemIcon> OnItemDropped;
        
        public void OnDrop(PointerEventData eventData)
        {
            var draggableItem = eventData.pointerDrag.GetComponent<DraggableItemIcon>();
            if (draggableItem != null)
            {
                OnItemDropped?.Invoke(draggableItem);
                Destroy(draggableItem.gameObject);
            }
        }
    }
}
