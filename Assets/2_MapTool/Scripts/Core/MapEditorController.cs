using Game.Scripts.Level;
using MapTool.Core;
using MapTool.Data;
using MapTool.Generation;
using MapTool.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

namespace MapTool.Core
{
    public class MapEditorController
    {
        private MapDataManager _dataManager;
        private NewMapView _newMapView;
        private MapView _mapView;
        private InspectorView _inspectorView;
        private PaletteView _paletteView;
        private QueueEditorView _queueEditorView;
        private LayerFilterView _layerFilterView;

        private bool _isQueueEditorMode = false;

        private Camera _mainCamera;

        // UI Buttons
        private Button _saveButton;
        private Button _loadButton;
        private Button _newMapButton;
        private Button _addRowColumnButton;
        private Button _toggleQueueEditorButton;
        private Button _validateButton;

        private TMP_Dropdown _layerFilterDropdown;

        [Header("Databases")]
        private ItemDatabaseSO _itemDatabase;
        private LayerFilterState _currentLayerFilter = LayerFilterState.Default;
        private int _maxLayerIndex;
        private bool _isRowBased;
        private readonly Dictionary<int, int> _availableItems = new Dictionary<int, int>();
        private GrillSlotView _pendingSourceSlotView;
        private GrillData _pendingSourceGrill;
        private SpriteRenderer _pendingSourceRenderer;
        private int _pendingSourceIndex = -1;
        private int _pendingSourceSlotIndex = -1;
        private Color _pendingSourceColor = Color.white;
        private bool _isItemMovePending;

        private Material _pendingSourceMaterial;
        private Material _normalMaterial;


        public void Initialize(MapDataManager dataManager, Camera mainCamera, NewMapView newMapView, MapView mapView, InspectorView inspectorView, PaletteView paletteView, QueueEditorView queueEditorView, ItemDatabaseSO itemDatabaseSO, LayerFilterView layerFilterView,
            Button saveButton, Button loadButton, Button newMapButton, Button addRowColumnButton, Button toggleQueueEditorButton, Button validateButton, TMP_Dropdown layerFilterDropdown)
        {
            _dataManager = dataManager;
            _mainCamera = Camera.main;
            _newMapView = newMapView;
            _mapView = mapView;
            _inspectorView = inspectorView;
            _paletteView = paletteView;
            _queueEditorView = queueEditorView;
            _itemDatabase = itemDatabaseSO;
            _layerFilterView = layerFilterView;

            _saveButton = saveButton;
            _loadButton = loadButton;
            _newMapButton = newMapButton;
            _addRowColumnButton = addRowColumnButton;
            _toggleQueueEditorButton = toggleQueueEditorButton;
            _validateButton = validateButton;
            _layerFilterDropdown = layerFilterDropdown;

            _dataManager.OnMapLoaded += HandleMapLoaded;
            _newMapView.OnAutoGenerateMap += HandleAutoGenerateMap;
            _newMapView.OnBackClicked += HandleBackFromNewMap;
            _mapView.OnItemDropped += HandlePaletteItemDropped;
            _mapView.OnLayerClicked += HandleLayerDishClicked;

            _inspectorView.OnLevelSettingsChanged += HandleLevelSettingsChanged;
            _inspectorView.OnGrillCountChanged += HandleGrillCountChanged;
            _inspectorView.OnRowColumnMechanicChanged += HandleRowColumnMechanicChanged;
            _inspectorView.OnRowColumnRemoved += HandleRowColumnRemoved;
            _inspectorView.OnItemPlaced += HandleItemPlaced;
            _inspectorView.OnGrillMechanicChanged += HandleGrillMechanicChanged;
            _inspectorView.OnGrillRemoved += HandleGrillRemoved;
            _inspectorView.OnAddItemToGrillClicked += HandleAddItemToGrill;
            _inspectorView.OnRemoveItemFromGrillClicked += HandleRemoveItemFromGrill;
            _inspectorView.OnItemMechanicChanged += HandleItemMechanicChanged;
            DraggableGrillIcon.OnIconDropped += HandleGrillIconDropped;

            _queueEditorView.OnAddWaitingSlot += () => HandleAddSlot(true);
            _queueEditorView.OnAddRequirementSlot += () => HandleAddSlot(false);
            _queueEditorView.OnShowedSlotsChanged += HandleShowedSlotsChanged;
            _queueEditorView.OnRemoveSlot += HandleRemoveSlot;
            _queueEditorView.OnRequirementItemChanged += HandleRequirementItemChanged;
            _queueEditorView.OnSlotMechanicChanged += HandleSlotMechanicChanged;
            _queueEditorView.OnUpCurrentSlot += (slot, isWaiting) => HandleMoveSlot(slot, true, isWaiting);
            _queueEditorView.OnDownCurrentSlot += (slot, isWaiting) => HandleMoveSlot(slot, false, isWaiting);

            if (_layerFilterView != null)
            {
                _layerFilterView.OnSelectionChanged += HandleLayerFilterChanged;
            }

            _newMapView.Show(true);
            ShowEditorUI(false);
            UpdateUIState();
            _pendingSourceMaterial = Resources.Load<Material>("Materials/PendingSource");
            _normalMaterial = Resources.Load<Material>("Materials/Normal");
        }

        public void OnDestroy()
        {
            DraggableGrillIcon.OnIconDropped -= HandleGrillIconDropped;
            _dataManager.OnMapLoaded -= HandleMapLoaded;
            _inspectorView.OnLevelSettingsChanged -= HandleLevelSettingsChanged;
            _newMapView.OnAutoGenerateMap -= HandleAutoGenerateMap;
            _newMapView.OnBackClicked -= HandleBackFromNewMap;
            if (_layerFilterView != null)
            {
                _layerFilterView.OnSelectionChanged -= HandleLayerFilterChanged;
            }
            if (_mapView != null)
            {
                _mapView.OnItemDropped -= HandlePaletteItemDropped;
                _mapView.OnLayerClicked -= HandleLayerDishClicked;
            }
        }

        public void Update()
        {
            HandleSelection();
            if (Input.GetKeyDown(KeyCode.Delete))
            {
                HandleDeleteSelectedItem();
            }
        }

        private void HandleAutoGenerateMap(AutoGenerateSettings settings)
        {
            _isRowBased = settings.IsRowBased;
            var config = new OrderGenerationConfig
            {
                grillCount = settings.GrillCount,
                maxDishPerGrill = settings.MaxDishPerGrill,
                orderCount = settings.OrderCount,
                orderTypeCount = settings.OrderTypeCount,
                useRows = settings.IsRowBased,
                grillsPerRow = settings.IsRowBased ? 3 : 4,
                empty = settings.Empty
            };

            var levelData = LevelGenerationPipeline.GenerateLevel(config);
            _dataManager.LoadLevelData(levelData);
        }

        private void HandleBackFromNewMap()
        {
            if (_dataManager.CurrentLevelData == null)
            {
                Debug.LogWarning("No map data exists to go back to.");
                return;
            }

            _newMapView.Show(false);
            ShowEditorUI(true);
            UpdateUIState();
        }

        private void HandleMapLoaded()
        {
            RenderCurrentMap(true);
            _inspectorView.DisplayLevelSettings(_dataManager.CurrentLevelData);
            _newMapView.Show(false);
            ShowEditorUI(true);
            DeselectAll();
            UpdateUIState();

            _isRowBased = _dataManager.CurrentLevelData.grillRows.Count > 0 || _dataManager.CurrentLevelData.grillColumns.Count == 0;

            if (_isQueueEditorMode)
            {
                _queueEditorView.RenderQueues(_dataManager.CurrentLevelData.waitingList, _dataManager.CurrentLevelData.requirementList);
                _queueEditorView.PopulateItemsDropdown();
            }
            else
            {
                _mapView.RenderRequirementPreview(_dataManager.CurrentLevelData.requirementList.listSlots, _itemDatabase, _dataManager.MatchedAtLayer);
            }
            RebuildItemPool();
        }

        private void HandleSelection()
        {
            if (!Input.GetMouseButtonDown(0)) return;

            Vector2 mousePosition = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
            if (HandleSelectionAt(mousePosition)) return;

            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            ClearPendingMove();
            DeselectAll();
        }

        private bool HandleSelectionAt(Vector2 worldPosition)
        {
            RaycastHit2D hit = Physics2D.Raycast(worldPosition, Vector2.zero);

            if (hit.collider != null)
            {
                if (hit.collider.TryGetComponent(out GrillItemClickHandler iconHandler))
                {
                    var iconSlotView = iconHandler.SlotView;
                    if (iconSlotView != null)
                    {
                        if (TryDropPendingMove(iconSlotView, iconHandler.LayerIndex, iconHandler.SlotIndex)) return true;
                        StartPendingMove(iconSlotView, iconHandler.ListIndex, iconHandler.SlotIndex);
                        if (iconSlotView.GrillData != null)
                        {
                            SelectGrill(iconSlotView.GrillData);
                        }
                        return true;
                    }
                }

                var slotView = hit.collider.GetComponent<GrillSlotView>();
                if (slotView != null)
                {
                    if (slotView.TryGetSlotIndexAtPosition(worldPosition, out int layerIndex, out int slotIndex))
                    {
                        if (TryDropPendingMove(slotView, layerIndex, slotIndex)) return true;
                        int listIndex = slotView.ConvertToListIndex(layerIndex, slotIndex);
                        if (HasValidItemAt(slotView, listIndex))
                        {
                            StartPendingMove(slotView, listIndex, slotIndex);
                            if (slotView.GrillData != null)
                            {
                                SelectGrill(slotView.GrillData);
                            }
                            return true;
                        }
                    }

                    if (slotView.GrillData != null && slotView.GrillData.grillId != -1)
                    {
                        SelectGrill(slotView.GrillData);
                    }
                    else
                    {
                        SelectRowColumn(slotView.ParentView.Data);
                    }
                    return true;
                }

                var selectedView = hit.collider.GetComponent<RowColumnView>();
                if (selectedView != null)
                {
                    ClearPendingMove();
                    SelectRowColumn(selectedView.Data);
                    return true;
                }
            }

            return false;
        }

        private void HandleDeleteSelectedItem()
        {
            if (_pendingSourceSlotView == null || _pendingSourceGrill == null || _pendingSourceIndex < 0) return;
            var items = _pendingSourceGrill.listItems;
            if (items == null || _pendingSourceIndex >= items.Count) return;
            var targetItem = items[_pendingSourceIndex];
            if (targetItem == null || targetItem.itemId < 0) return;

            targetItem.itemId = -1;
            _dataManager.UpdateMatchedAtAndNextAt();
            RebuildItemPool();
            UpdatePalette();
            var grill = _pendingSourceGrill;
            RenderCurrentMap(true);
            ClearPendingMove();
            SelectGrill(grill);
        }

        private void StartPendingMove(GrillSlotView slotView, int listIndex, int slotIndex)
        {
            if (slotView == null || slotView.GrillData == null) return;
            ClearPendingMove();
            _pendingSourceSlotView = slotView;
            _pendingSourceGrill = slotView.GrillData;
            _pendingSourceIndex = listIndex;
            _pendingSourceSlotIndex = slotIndex;
            _pendingSourceRenderer = slotView.GetIconRenderer(listIndex);
            if (_pendingSourceRenderer != null)
            {
                _pendingSourceRenderer.material = _pendingSourceMaterial;
            }
            else
            {
                _pendingSourceRenderer.material = _normalMaterial;
            }
            _isItemMovePending = true;
        }

        private void ClearPendingMove()
        {
            if (_pendingSourceRenderer != null)
            {
                _pendingSourceRenderer.color = _pendingSourceColor;
            }
            _pendingSourceSlotView = null;
            _pendingSourceGrill = null;
            _pendingSourceIndex = -1;
            _pendingSourceSlotIndex = -1;
            _pendingSourceRenderer = null;
            _isItemMovePending = false;
            _pendingSourceColor = Color.white;
        }

        private bool TryDropPendingMove(GrillSlotView targetSlot, int layerIndex, int slotIndex)
        {
            if (!_isItemMovePending || targetSlot == null || targetSlot.GrillData == null || _pendingSourceGrill == null) return false;
            int targetIndex = targetSlot.ConvertToListIndex(layerIndex, slotIndex);
            bool moved = _dataManager.MoveItem(_pendingSourceGrill, _pendingSourceIndex, targetSlot.GrillData, targetIndex);
            if (!moved) return false;
            ClearPendingMove();
            RenderCurrentMap(true);
            SelectGrill(targetSlot.GrillData);
            _mapView.RenderRequirementPreview(_dataManager.CurrentLevelData.requirementList.listSlots, _itemDatabase, _dataManager.MatchedAtLayer);
            return true;
        }

        private bool TryDropPendingMoveToLayer(GrillSlotView targetSlot, int layerIndex)
        {
            int slotIndex = _pendingSourceSlotIndex >= 0 ? _pendingSourceSlotIndex : 0;
            slotIndex = Mathf.Clamp(slotIndex, 0, Mathf.Max(0, targetSlot.MaxItemsPerLayerCached - 1));
            return TryDropPendingMove(targetSlot, layerIndex, slotIndex);
        }

        private static bool HasValidItemAt(GrillSlotView slotView, int listIndex)
        {
            var items = slotView?.GrillData?.listItems;
            if (items == null) return false;
            if (listIndex < 0 || listIndex >= items.Count) return false;
            var item = items[listIndex];
            return item != null && item.itemId >= 0;
        }

        private void HandlePaletteItemDropped(RowColumnView rowColumn, GrillSlotView slotView, DraggableItemIcon icon, PointerEventData eventData)
        {
            if (rowColumn == null || slotView == null || icon == null) return;
            var grill = slotView.GrillData;
            if (grill == null) return;

            Vector2 worldPosition = _mainCamera.ScreenToWorldPoint(eventData.position);
            if (slotView.TryGetSlotIndexAtPosition(worldPosition, out int layerIndex, out int slotIndex))
            {
                int listIndex = slotView.ConvertToListIndex(layerIndex, slotIndex);
                if (listIndex >= 0 && listIndex < grill.listItems.Count)
                {
                    HandleItemPlaced(grill, grill.listItems[listIndex], icon.ItemData.id);
                }
            }
        }

        private void HandleLayerDishClicked(RowColumnView rowColumn, GrillSlotView slotView, int layerIndex, PointerEventData eventData)
        {
            if (slotView == null || eventData == null) return;
            Vector2 worldPosition = _mainCamera.ScreenToWorldPoint(eventData.position);

            if (_isItemMovePending)
            {
                if (slotView.TryGetSlotIndexAtPosition(worldPosition, out int resolvedLayer, out int slotIndex))
                {
                    if (resolvedLayer == layerIndex && TryDropPendingMove(slotView, resolvedLayer, slotIndex))
                    {
                        return;
                    }
                }
                if (TryDropPendingMoveToLayer(slotView, layerIndex))
                {
                    return;
                }
            }

            if (HandleSelectionAt(worldPosition)) return;

            if (slotView.GrillData != null)
            {
                SelectGrill(slotView.GrillData);
            }
        }

        private void RebuildItemPool()
        {
            _availableItems.Clear();
            var levelData = _dataManager.CurrentLevelData;
            if (levelData == null)
            {
                UpdatePalette();
                return;
            }

            var totalCounts = new Dictionary<int, int>();
            if (levelData.requirementList?.listSlots != null)
            {
                int copiesPerOrder = GenerationTool.ItemsPerLayer;
                foreach (var slot in levelData.requirementList.listSlots)
                {
                    if (slot == null || slot.matchItemId < 0) continue;
                    totalCounts.TryGetValue(slot.matchItemId, out int total);
                    totalCounts[slot.matchItemId] = total + copiesPerOrder;
                }
            }

            var placedCounts = new Dictionary<int, int>();
            AddPlacedCounts(levelData.grillRows, placedCounts);
            AddPlacedCounts(levelData.grillColumns, placedCounts);

            foreach (var kvp in totalCounts)
            {
                int placed = placedCounts.TryGetValue(kvp.Key, out int count) ? count : 0;
                int available = kvp.Value - placed;
                if (available > 0)
                {
                    _availableItems[kvp.Key] = available;
                }
            }

            UpdatePalette();
        }

        private void AddPlacedCounts(IEnumerable<GrillRowColumn> columns, Dictionary<int, int> placedCounts)
        {
            if (columns == null) return;
            foreach (var column in columns)
            {
                if (column?.listGrill == null) continue;
                foreach (var grill in column.listGrill)
                {
                    if (grill?.listItems == null) continue;
                    foreach (var item in grill.listItems)
                    {
                        if (item == null || item.itemId < 0) continue;
                        placedCounts.TryGetValue(item.itemId, out int current);
                        placedCounts[item.itemId] = current + 1;
                    }
                }
            }
        }

        private void UpdatePalette()
        {
            if (_paletteView == null) return;
            _paletteView.ShowItemPalette(_availableItems);
        }

        private void HandleRowColumnMechanicChanged(GrillRowColumn targetData, MechanicData newMechanic)
        {
            _dataManager.UpdateRowColumnMechanic(targetData, newMechanic);
        }

        private void HandleRowColumnRemoved(GrillRowColumn rowColumnToRemove)
        {
            if (rowColumnToRemove == null) return;
            _dataManager.RemoveRowColumn(rowColumnToRemove);
            RenderCurrentMap(true);
            DeselectAll();
            RebuildItemPool();
            UpdatePalette();
            _mapView.RenderRequirementPreview(_dataManager.CurrentLevelData.requirementList.listSlots, _itemDatabase, _dataManager.MatchedAtLayer);
        }

        private void HandleLevelSettingsChanged(int index, LevelType type, float cooldown)
        {
            _dataManager.UpdateLevelSettings(index, type, cooldown);
        }

        public void ValidateMap()
        {
            if (_dataManager.CurrentLevelData == null)
            {
                _inspectorView.ShowValidationReport("There is no map data to validate.");
                return;
            }

            MapDataValidator.Validate(_dataManager.CurrentLevelData, _itemDatabase, out string report);

            _inspectorView.ShowValidationReport(report);
        }

        private void HandleGrillIconDropped(DraggableGrillIcon icon, PointerEventData eventData)
        {
            Vector2 worldPosition = _mainCamera.ScreenToWorldPoint(eventData.position);

            RaycastHit2D[] hits = Physics2D.RaycastAll(worldPosition, Vector2.zero);

            if (hits.Length > 0)
            {
                foreach (var hit in hits)
                {
                    GrillSlotView slotView = hit.collider.GetComponent<GrillSlotView>();
                    if (slotView != null)
                    {
                        RowColumnView parentRow = slotView.ParentView;
                        int slotIndex = slotView.SlotIndex;
                        MechanicType grillType = icon.GrillType;

                        HandleGrillPlaced(parentRow.Data, slotIndex, grillType);

                        return;
                    }
                }
            }
        }

        private void SelectGrill(GrillData data)
        {
            if (data == null) return;
            _inspectorView.DisplayGrill(data, _itemDatabase);
            _paletteView.ShowItemPalette(_availableItems);
            // if (!_isQueueEditorMode && _paletteView != null)
            // {
            //     _paletteView.gameObject.SetActive(true);
            // }
        }

        private void SelectRowColumn(GrillRowColumn data)
        {
            if (data == null) return;
            _inspectorView.DisplayRowColumn(data, _isRowBased);
            _paletteView.ShowGrillPalette();
        }

        private void DeselectAll()
        {
            _inspectorView.Clear();
            _inspectorView.DisplayLevelSettings(_dataManager.CurrentLevelData);
        }

        private void HandleGrillCountChanged(GrillRowColumn targetData, int newCount)
        {
            _dataManager.UpdateGrillCount(targetData, newCount);

            RowColumnView viewToUpdate = _mapView.FindViewFor(targetData);
            if (viewToUpdate != null)
            {
                bool isRowBased = _dataManager.CurrentLevelData.grillRows.Count > 0 || _dataManager.CurrentLevelData.grillColumns.Count == 0;
                viewToUpdate.RenderSlots(isRowBased);
            }

            _inspectorView.DisplayRowColumn(targetData, _isRowBased);
            
            RebuildItemPool();
            UpdatePalette();
            RenderCurrentMap(true);
        }

        private void HandleItemPlaced(GrillData targetGrill, ItemData targetItem, int newItemId)
        {
            targetItem.itemId = newItemId;
            _inspectorView.DisplayGrill(targetGrill, _itemDatabase);
            RebuildItemPool();
            UpdatePalette();
            _mapView.RenderRequirementPreview(_dataManager.CurrentLevelData.requirementList.listSlots, _itemDatabase, _dataManager.MatchedAtLayer);
            RenderCurrentMap(true);
        }

        private void HandleAddItemToGrill(GrillData targetGrill)
        {
            _dataManager.AddItemToGrill(targetGrill);
            _inspectorView.DisplayGrill(targetGrill, _itemDatabase);
            RebuildItemPool();
            UpdatePalette();
            _mapView.RenderRequirementPreview(_dataManager.CurrentLevelData.requirementList.listSlots, _itemDatabase, _dataManager.MatchedAtLayer);

            RenderCurrentMap(true);
        }

        private void HandleRemoveItemFromGrill(GrillData targetGrill, ItemData itemToRemove)
        {
            _dataManager.RemoveItemFromGrill(targetGrill, itemToRemove);
            _inspectorView.DisplayGrill(targetGrill, _itemDatabase);
            RebuildItemPool();
            UpdatePalette();
            _mapView.RenderRequirementPreview(_dataManager.CurrentLevelData.requirementList.listSlots, _itemDatabase, _dataManager.MatchedAtLayer);

            RenderCurrentMap(false);
        }

        private void HandleItemMechanicChanged(ItemData targetItem, MechanicData newMechanic)
        {
            _dataManager.UpdateItemMechanic(targetItem, newMechanic);

            RenderCurrentMap(false);
        }

        private void HandleGrillMechanicChanged(GrillData targetGrill, MechanicData newMechanic)
        {
            _dataManager.UpdateGrillMechanic(targetGrill, newMechanic);
            RenderCurrentMap(true);
        }

        private void HandleGrillRemoved(GrillData targetGrill)
        {
            var parentRowCol = FindParentOf(targetGrill);

            _dataManager.RemoveGrill(targetGrill);
            RebuildItemPool();
            UpdatePalette();
            _mapView.RenderRequirementPreview(_dataManager.CurrentLevelData.requirementList.listSlots, _itemDatabase, _dataManager.MatchedAtLayer);
            if (parentRowCol != null)
                _inspectorView.DisplayRowColumn(parentRowCol, _isRowBased);
            RenderCurrentMap(true);
        }

        private GrillRowColumn FindParentOf(GrillData grill)
        {
            foreach (var row in _dataManager.CurrentLevelData.grillRows)
            {
                if (row.listGrill.Contains(grill)) return row;
            }
            foreach (var col in _dataManager.CurrentLevelData.grillColumns)
            {
                if (col.listGrill.Contains(grill)) return col;
            }
            return null;
        }

        private void HandleGrillPlaced(GrillRowColumn targetRow, int slotIndex, MechanicType grillType)
        {
            _dataManager.PlaceGrill(targetRow, slotIndex, grillType);

            RowColumnView viewToUpdate = _mapView.FindViewFor(targetRow);
            if (viewToUpdate != null)
            {
                bool isRowBased = _dataManager.CurrentLevelData.grillRows.Count > 0 || _dataManager.CurrentLevelData.grillColumns.Count == 0;
                viewToUpdate.RenderSlots(isRowBased);
            }

            SelectRowColumn(targetRow);
            RenderCurrentMap(true);
        }

        public bool ToggleQueueEditor()
        {
            _isQueueEditorMode = !_isQueueEditorMode;
            ClearPendingMove();

            _queueEditorView.Show(_isQueueEditorMode);
            _mapView.gameObject.SetActive(!_isQueueEditorMode);
            _paletteView.gameObject.SetActive(!_isQueueEditorMode);
            _inspectorView.gameObject.SetActive(!_isQueueEditorMode);

            if (_isQueueEditorMode)
            {
                _dataManager.InitializeEmptyQueues();
                _queueEditorView.RenderQueues(_dataManager.CurrentLevelData.waitingList, _dataManager.CurrentLevelData.requirementList);
            }
            UpdateUIState();
            return _isQueueEditorMode;
        }

        private void HandleAddSlot(bool isWaiting)
        {
            _dataManager.AddSlot(isWaiting);
            _queueEditorView.RenderQueues(_dataManager.CurrentLevelData.waitingList, _dataManager.CurrentLevelData.requirementList);
            _mapView.RenderRequirementPreview(_dataManager.CurrentLevelData.requirementList.listSlots, _itemDatabase, _dataManager.MatchedAtLayer);
            RebuildItemPool();
        }

        private void HandleRemoveSlot(SlotData slotToRemove)
        {
            _dataManager.RemoveSlot(slotToRemove);
            _queueEditorView.RenderQueues(_dataManager.CurrentLevelData.waitingList, _dataManager.CurrentLevelData.requirementList);
            _mapView.RenderRequirementPreview(_dataManager.CurrentLevelData.requirementList.listSlots, _itemDatabase, _dataManager.MatchedAtLayer);
            RebuildItemPool();
        }

        private void HandleMoveSlot(SlotData slot, bool moveUp, bool isWaiting)
        {
            _dataManager.MoveSlot(slot, moveUp, isWaiting);
            _queueEditorView.RenderQueues(_dataManager.CurrentLevelData.waitingList, _dataManager.CurrentLevelData.requirementList);
            _mapView.RenderRequirementPreview(_dataManager.CurrentLevelData.requirementList.listSlots, _itemDatabase, _dataManager.MatchedAtLayer);
            RebuildItemPool();
        }

        private void HandleRequirementItemChanged(SlotData slotToUpdate, int newItemId)
        {
            _dataManager.UpdateRequirementItem(slotToUpdate, newItemId);
            _mapView.RenderRequirementPreview(_dataManager.CurrentLevelData.requirementList.listSlots, _itemDatabase, _dataManager.MatchedAtLayer);
            RebuildItemPool();


            _queueEditorView.RenderQueues(_dataManager.CurrentLevelData.waitingList, _dataManager.CurrentLevelData.requirementList);

            RebuildItemPool();
            UpdatePalette();
            RenderCurrentMap(true);
        }

        private void HandleSlotMechanicChanged(SlotData slotToUpdate, MechanicData newMechanic)
        {
            _dataManager.UpdateSlotMechanic(slotToUpdate, newMechanic);
        }

        private void HandleShowedSlotsChanged(bool isWaitingList, int count)
        {
            _dataManager.UpdateShowedSlots(isWaitingList, count);
        }

        private void HandleLayerFilterChanged(LayerFilterState filter)
        {
            _currentLayerFilter = ClampFilterToMax(filter);
            if (_dataManager.CurrentLevelData != null)
            {
                RenderCurrentMap();
            }
        }

        private void UpdateLayerFilterOptions()
        {
            _currentLayerFilter = ClampFilterToMax(_currentLayerFilter);
            _layerFilterView?.SetOptions(_maxLayerIndex, _currentLayerFilter);
        }

        private LayerFilterState ClampFilterToMax(LayerFilterState filter)
        {
            if (filter.Mode == LayerFilterMode.Layer && filter.LayerIndex > _maxLayerIndex)
            {
                return LayerFilterState.Default;
            }
            return filter;
        }

        private void RenderCurrentMap(bool refreshFilterOptions = false)
        {
            ClearPendingMove();
            if (_dataManager.CurrentLevelData == null || _mapView == null) return;
            int newMaxLayerIndex = _dataManager.CalculateMaxLayerIndex();
            bool shouldRefreshOptions = refreshFilterOptions || newMaxLayerIndex != _maxLayerIndex;
            _maxLayerIndex = newMaxLayerIndex;
            if (shouldRefreshOptions)
            {
                UpdateLayerFilterOptions();
            }
            else
            {
                _currentLayerFilter = ClampFilterToMax(_currentLayerFilter);
            }
            _mapView.RenderMap(_dataManager.CurrentLevelData, _itemDatabase, _currentLayerFilter, _maxLayerIndex);
        }

        public void AddRowColumn()
        {
            if (_dataManager.CurrentLevelData == null) return;
            _dataManager.AddRowColumn();
            RenderCurrentMap(true);
        }

        public void ShowNewMapView()
        {
            ShowEditorUI(false);
            _newMapView.Show(true);
            _newMapView.SetBackButtonVisibility(_dataManager.CurrentLevelData != null);
            UpdateUIState();
        }

        private void ShowEditorUI(bool show)
        {
            _mapView.gameObject.SetActive(show);
            _mapView.RequirementPreviewView.gameObject.SetActive(show);
            _inspectorView.gameObject.SetActive(show);
            _paletteView.gameObject.SetActive(show);
        }

        private void UpdateUIState()
        {
            bool hasData = _dataManager.CurrentLevelData != null;
            bool isNewMapViewActive = _newMapView.gameObject.activeSelf;

            bool isEditorMode = hasData && !isNewMapViewActive && !_isQueueEditorMode;
            bool canToggleQueue = hasData && !isNewMapViewActive;

            if (_saveButton) _saveButton.gameObject.SetActive(true);
            if (_loadButton) _loadButton.gameObject.SetActive(true);

            if (_newMapButton) _newMapButton.gameObject.SetActive(isEditorMode);
            if (_addRowColumnButton) _addRowColumnButton.gameObject.SetActive(isEditorMode);
            if (_toggleQueueEditorButton) _toggleQueueEditorButton.gameObject.SetActive(canToggleQueue);
            if (_validateButton) _validateButton.gameObject.SetActive(isEditorMode || canToggleQueue);
            if (_layerFilterDropdown) _layerFilterDropdown.gameObject.SetActive(isEditorMode);
        }
    }
}