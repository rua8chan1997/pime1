using System.Collections.Generic;
using Game.Scripts.Level;
using MapTool.Data;
using UnityEngine;

namespace MapTool.UI
{
    public class RequirementPreviewView : MonoBehaviour
    {
        [SerializeField] private RequirementPreviewItemView itemPrefab;
        [SerializeField] private Transform container;
        [SerializeField] private float spacing = 1.2f; // Spacing between items

        public void RenderPreview(Vector3 position, List<SlotData> requirementSlots, ItemDatabaseSO itemDatabase, List<(int, int)> matchedAtAndLayer)
        {
            transform.position = position;
            foreach (Transform child in container)
            {
                Destroy(child.gameObject);
            }

            if (requirementSlots == null || itemDatabase == null || itemPrefab == null)
            {
                return;
            }

            Vector3 currentPosition = Vector3.zero;
            int order = 1;

            for(int i = 0; i < requirementSlots.Count; i++)
            {
                var slot = requirementSlots[i];
                int matchedAt = -1;
                int nextAt = -1;
                if (matchedAtAndLayer != null && i < matchedAtAndLayer.Count)
                {
                    matchedAt = matchedAtAndLayer[i].Item1;
                    nextAt = matchedAtAndLayer[i].Item2;
                }

                if (slot.matchItemId <= 0) continue; 
                
                var itemData = itemDatabase.FindById(slot.matchItemId);
                if (itemData != null)
                {
                    var itemView = Instantiate(itemPrefab, container);
                    itemView.transform.localPosition = currentPosition;
                    itemView.SetIcon(itemData.sprite);
                    itemView.SetRequireId(slot.matchItemId, order, matchedAt, nextAt);
                    order++;
                    
                    // Assuming the sprite's bounds can give us a width
                    // For more accuracy, you might use a fixed width or BoxCollider2D size
                    float itemWidth = itemView.GetComponent<SpriteRenderer>().bounds.size.x;
                    currentPosition.x += itemWidth + spacing;
                }
            }
        }

        public void SetPosition(Vector3 position){
            transform.position = position;
        }
    }
}
