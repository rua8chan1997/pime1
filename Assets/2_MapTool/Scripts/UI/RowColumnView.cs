using System;
using Game.Scripts.Level;
using MapTool.Core;
using System.Collections.Generic;
using MapTool.Data;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MapTool.UI
{
    /// <summary>
    /// Represents a single row or column in the world space view.
    /// This is attached to the prefab that gets instantiated by MapView.
    /// </summary>
    public class RowColumnView : MonoBehaviour
    {
        [Header("Visuals")]
        [SerializeField] private GameObject grillSlotPrefab;
        [SerializeField] private Transform slotContainer;
        [SerializeField] private BoxCollider2D boxCollider;
        [SerializeField] private float slotSpacing = 1.1f;
        [SerializeField] private Transform background;

        public event Action<int, MechanicType> OnGrillPlaced;
        public event Action<GrillSlotView, DraggableItemIcon, PointerEventData> OnItemDropped;
        public event Action<GrillSlotView, int, PointerEventData> OnLayerClicked;
        public GrillRowColumn Data { get; private set; }
        
        private GrillVisualsSO _grillVisuals;
        private ItemDatabaseSO _itemDatabase;
        private readonly List<GameObject> _spawnedSlots = new List<GameObject>();
        private LayerFilterState _layerFilter;
        private const float scaleFactor = 10f;

        public void Initialize(GrillRowColumn data, bool isRowBased, GrillVisualsSO grillVisuals, ItemDatabaseSO itemDatabase, LayerFilterState layerFilter)
        {
            this.Data = data;
            this._grillVisuals = grillVisuals;
            this._itemDatabase = itemDatabase;
            this._layerFilter = layerFilter;
            gameObject.name = $"RowColumn_{data.rcId}";
            
            RenderSlots(isRowBased);

            var scale = new Vector3(isRowBased ? scaleFactor : 1, isRowBased ? 1 : scaleFactor, 1);
            background.localScale = scale;
            boxCollider.size = new Vector2(isRowBased ? scaleFactor : 1, isRowBased ? 1 : scaleFactor);
        }

        public void RenderSlots(bool isRowBased)
        {
            // Clear old slots
            foreach (var slot in _spawnedSlots) Destroy(slot);
            _spawnedSlots.Clear();

            // Draw new slots
            if (grillSlotPrefab == null || slotContainer == null) return;
            
            for (int i = 0; i < Data.listGrill.Count; i++)
            {
                var grillData = Data.listGrill[i];
                float offset = i - (Data.listGrill.Count - 1) / 2.0f;
                Vector3 position = isRowBased
                    ? new Vector3(offset * slotSpacing, 0, 0)
                    : new Vector3(0, offset * slotSpacing + MapView.Instance.GetLayerSpacing() * i, 0);

                GameObject slotInstance = Instantiate(grillSlotPrefab, slotContainer);
                slotInstance.transform.localPosition = position;

                var slotView = slotInstance.GetComponent<GrillSlotView>();
                if (slotView != null)
                {
                    slotView.Initialize(i, this, grillData, _itemDatabase);
                
                    if (grillData.grillId != -1 && _grillVisuals != null)
                    {
                        Sprite grillSprite = _grillVisuals.GetSpriteFor(grillData.mechanicData.mechanicType);
                        slotView.DisplayGrill(grillSprite);
                    }
                    else
                    {
                        slotView.DisplayEmpty();
                    }

                    slotView.DisplayItems(grillData.listItems, _layerFilter);
                    slotView.OnItemDropped += (icon, eventData) => OnItemDropped?.Invoke(slotView, icon, eventData);
                    slotView.OnLayerClicked += (layer, eventData) => OnLayerClicked?.Invoke(slotView, layer, eventData);
                }

                _spawnedSlots.Add(slotInstance);
            }
        }
    }
}