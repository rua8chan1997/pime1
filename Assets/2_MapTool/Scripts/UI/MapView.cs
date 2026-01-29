using System;
using System.Collections.Generic;
using Falcon.Helpers.Singleton;
using Game.Scripts.Level;
using MapTool.Core;
using MapTool.Data;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MapTool.UI
{
    public class MapView : Singleton<MapView>
    {
        public event Action<RowColumnView, GrillSlotView, DraggableItemIcon, PointerEventData> OnItemDropped;
        public event Action<GrillRowColumn, int, MechanicType> OnGrillPlacedOnRow;

        [Header("Prefabs")]
        [SerializeField] private RowColumnView rowColumnPrefab;

        [Header("References")]
        [SerializeField] private RequirementPreviewView requirementPreviewView;

        [Header("Configuration")]
        [SerializeField] private GrillVisualsSO grillVisuals;

        [Header("Settings")]
        [SerializeField] private float spacing = 2f;
        [SerializeField] private float layerRowSpacing = 0.35f;

        private List<GameObject> _spawnedObjects = new List<GameObject>();
        private int _maxLayerIndex;
        private bool _isRowBased;

        public event Action<RowColumnView, GrillSlotView, int, PointerEventData> OnLayerClicked;
        public RequirementPreviewView RequirementPreviewView => requirementPreviewView;

        public void RenderMap(LevelData levelData, ItemDatabaseSO itemDatabase, LayerFilterState layerFilter, int maxLayerIndex)
        {
            ClearMap();
            _maxLayerIndex = maxLayerIndex;
            bool isRowBased = levelData.grillRows.Count > 0 || levelData.grillColumns.Count == 0;
            _isRowBased = isRowBased;
            IReadOnlyList<GrillRowColumn> list = isRowBased ? levelData.grillRows : levelData.grillColumns;

            if (rowColumnPrefab == null)
            {
                Debug.LogError("RowColumnPrefab is not assigned in MapView!");
                return;
            }

            float effectiveSpacing = spacing + GetLayerSpacing(layerFilter, maxLayerIndex);
            for (int i = 0; i < list.Count; i++)
            {
                Vector3 position = isRowBased
                    ? new Vector3(0, i * effectiveSpacing, 0)
                    : new Vector3(effectiveSpacing * i, 0, 0);

                RowColumnView rowColInstance = Instantiate(rowColumnPrefab, position, Quaternion.identity, this.transform);

                rowColInstance.Initialize(list[i], isRowBased, grillVisuals, itemDatabase, layerFilter);
                rowColInstance.OnGrillPlaced += (slotIndex, grillType) =>
                {
                    OnGrillPlacedOnRow?.Invoke(rowColInstance.Data, slotIndex, grillType);
                };

                rowColInstance.OnItemDropped += (slotView, icon, eventData) =>
                {
                    OnItemDropped?.Invoke(rowColInstance, slotView, icon, eventData);
                };
                rowColInstance.OnLayerClicked += (slotView, layerIndex, eventData) =>
                {
                    OnLayerClicked?.Invoke(rowColInstance, slotView, layerIndex, eventData);
                };

                _spawnedObjects.Add(rowColInstance.gameObject);
            }
            if (requirementPreviewView != null)
            {
                Vector3 position = Vector3.zero;
                
                if(_isRowBased){
                    if(_spawnedObjects[_spawnedObjects.Count - 1].transform.GetChild(1).childCount > 0){
                        position = _spawnedObjects[_spawnedObjects.Count - 1].transform.GetChild(1).GetChild(0).position + Vector3.up * 3;
                    }
                    else{
                        position = _spawnedObjects[_spawnedObjects.Count - 1].transform.GetChild(1).position + Vector3.up * 3;
                    }
                }
                else{
                    if(_spawnedObjects[0].transform.GetChild(1).childCount > 0){
                        position = _spawnedObjects[0].transform.GetChild(1).GetChild(_spawnedObjects[0].transform.GetChild(1).childCount - 1).position + Vector3.up * 3;
                    }
                    else{
                        position = _spawnedObjects[0].transform.GetChild(1).position + Vector3.up * 3;
                    }
                }
                requirementPreviewView.SetPosition(position);
            }
        }

        private void ClearMap()
        {
            foreach (var obj in _spawnedObjects)
            {
                Destroy(obj);
            }
            _spawnedObjects.Clear();
        }

        public void RenderRequirementPreview(List<SlotData> requirementSlots, ItemDatabaseSO itemDatabase, List<(int, int)> matchedAtAndLayer)
        {
            if (requirementPreviewView != null)
            {
                Vector3 position = _isRowBased ? _spawnedObjects[_spawnedObjects.Count - 1].transform.GetChild(1).GetChild(0).position + Vector3.up * 3
                : _spawnedObjects[0].transform.GetChild(1).GetChild(_spawnedObjects[0].transform.GetChild(1).childCount - 1).position + Vector3.up * 3;
                requirementPreviewView.RenderPreview(position, requirementSlots, itemDatabase, matchedAtAndLayer);
            }
        }

        public RowColumnView FindViewFor(GrillRowColumn data)
        {
            foreach (var obj in _spawnedObjects)
            {
                var view = obj.GetComponent<RowColumnView>();
                if (view != null && view.Data == data)
                {
                    return view;
                }
            }
            return null;
        }

        public float GetLayerSpacing()
        {
            return layerRowSpacing * (_maxLayerIndex + 1);
        }

        public float GetLayerSpacing(LayerFilterState filter, int maxLayerIndex)
        {
            if (filter.Mode != LayerFilterMode.All || maxLayerIndex <= 0)
            {
                return 0f;
            }

            return layerRowSpacing * (maxLayerIndex + 1);
        }
    }
}