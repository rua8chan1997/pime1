using Game.Scripts.Level;
using MapTool.Core;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Newtonsoft.Json;

namespace MapTool.Data
{
    public class MapDataManager
    {
        public LevelData CurrentLevelData { get; private set; }
        public List<(int, int)> MatchedAtLayer { get; private set; } = new List<(int, int)>();

        public delegate void MapLoadedHandler();
        public event MapLoadedHandler OnMapLoaded;

        //public List<int> ValidItemIds
        //{
        //    get => CurrentLevelData?.requirementList?.listSlots?.Select(s => s.matchItemId).ToHashSet().ToList() ?? new List<int>();
        //}

        public MapDataManager()
        {
        }

        public void CreateNewMap(bool isRowBased, int count)
        {
            CurrentLevelData = new LevelData
            {
                grillRows = new List<GrillRowColumn>(),
                grillColumns = new List<GrillRowColumn>(),
                levelIndex = 1,
                levelType = LevelType.Normal,
                cooldown = 300,
                waitingList = new SlotList { listSlots = new List<SlotData>(), mechanicData = new MechanicData() },
                requirementList = new SlotList { listSlots = new List<SlotData>(), mechanicData = new MechanicData() }
            };

            var list = isRowBased ? CurrentLevelData.grillRows : CurrentLevelData.grillColumns;

            for (int i = 0; i < count; i++)
            {
                list.Add(new GrillRowColumn
                {
                    rcId = i,
                    listGrill = new List<GrillData>(),
                    mechanicData = new MechanicData { mechanicType = MechanicType.Normal, requirement = 0 }
                });
            }

            UpdateMatchedAtAndNextAt();
        }

        public void AddRowColumn()
        {
            if (CurrentLevelData == null) return;

            bool isRowBased = CurrentLevelData.grillRows.Count > 0 || CurrentLevelData.grillColumns.Count == 0;
            var list = isRowBased ? CurrentLevelData.grillRows : CurrentLevelData.grillColumns;

            int newId = list.Count > 0 ? list.Max(rc => rc.rcId) + 1 : 0;

            list.Add(new GrillRowColumn
            {
                rcId = newId,
                listGrill = new List<GrillData>(),
                mechanicData = new MechanicData { mechanicType = MechanicType.Normal, requirement = 0 }
            });

            UpdateMatchedAtAndNextAt();
        }

        public void RemoveRowColumn(GrillRowColumn rowColumnToRemove)
        {
            if (CurrentLevelData == null || rowColumnToRemove == null) return;

            bool removed = CurrentLevelData.grillRows.Remove(rowColumnToRemove) || CurrentLevelData.grillColumns.Remove(rowColumnToRemove);

            if (removed)
            {
                ReIndexAndRepositionAll();
            }

            UpdateMatchedAtAndNextAt();
        }

        public void UpdateGrillCount(GrillRowColumn rowColumn, int newCount)
        {
            if (rowColumn == null || newCount < 0) return;

            while (rowColumn.listGrill.Count < newCount)
            {
                var newGrillData = new GrillData
                {
                    grillId = -1, // -1 means empty slot
                    listItems = new List<ItemData>()
                };
                rowColumn.listGrill.Add(newGrillData);
            }

            while (rowColumn.listGrill.Count > newCount)
            {
                rowColumn.listGrill.RemoveAt(rowColumn.listGrill.Count - 1);
            }

            ReIndexAndRepositionAll();
            UpdateMatchedAtAndNextAt();
        }

        public void ReIndexAndRepositionAll()
        {
            if (CurrentLevelData == null) return;

            bool isRowBased = CurrentLevelData.grillRows.Count > 0 || CurrentLevelData.grillColumns.Count == 0;

            if (isRowBased)
            {
                var rows = CurrentLevelData.grillRows;
                int totalRows = rows.Count;
                for (int i = 0; i < totalRows; i++)
                {
                    var row = rows[i];
                    row.rcId = i;
                    for (int j = 0; j < row.listGrill.Count; j++)
                    {
                        row.listGrill[j].position = new Vector2Int(j, row.rcId);
                    }
                }
            }
            else
            {
                var cols = CurrentLevelData.grillColumns;
                for (int i = 0; i < cols.Count; i++)
                {
                    var col = cols[i];
                    col.rcId = i;
                    int totalGrillsInCol = col.listGrill.Count;
                    for (int j = 0; j < totalGrillsInCol; j++)
                    {
                        col.listGrill[j].position = new Vector2Int(col.rcId, j);
                    }
                }
            }
        }

        public void PlaceGrill(GrillRowColumn rowColumn, int slotIndex, MechanicType grillType)
        {
            if (rowColumn == null || slotIndex < 0 || slotIndex >= rowColumn.listGrill.Count)
            {
                return;
            }

            var grillData = rowColumn.listGrill[slotIndex];
            grillData.grillId = (int)grillType;
            grillData.mechanicData = new MechanicData { mechanicType = grillType, requirement = 0 };

            grillData.listItems = new List<ItemData>();

            if (grillType != MechanicType.Conveyor)
            {
                for (int i = 0; i < MechanicLayerHelper.GetMaxItemsPerLayer(grillType); i++)
                {
                    grillData.listItems.Add(new ItemData
                    {
                        itemId = -1,
                        mechanicData = new MechanicData { mechanicType = MechanicType.Normal, requirement = 0 }
                    });
                }
            }
            UpdateMatchedAtAndNextAt();
        }

        public void AddItemToGrill(GrillData grill)
        {
            if (grill == null) return;
            grill.listItems.Add(new ItemData
            {
                itemId = -1,
                mechanicData = new MechanicData { mechanicType = MechanicType.Normal, requirement = 0 }
            });
            UpdateMatchedAtAndNextAt();
        }

        public void RemoveItemFromGrill(GrillData grill, ItemData item)
        {
            if (grill == null || item == null) return;
            grill.listItems.Remove(item);
            UpdateMatchedAtAndNextAt();
        }

        public void UpdateItemMechanic(ItemData itemToUpdate, MechanicData newMechanic)
        {
            if (itemToUpdate == null) return;
            itemToUpdate.mechanicData = newMechanic;
            UpdateMatchedAtAndNextAt();
        }

        public void PlaceItem(GrillData grill, int itemSlotIndex, int itemId)
        {
            if (grill == null || itemSlotIndex < 0 || itemSlotIndex >= grill.listItems.Count)
            {
                return;
            }

            grill.listItems[itemSlotIndex].itemId = itemId;
        }

        public bool MoveItem(GrillData sourceGrill, int sourceIndex, GrillData targetGrill, int targetIndex)
        {
            if (sourceGrill == null || targetGrill == null) return false;
            if (sourceIndex < 0 || targetIndex < 0) return false;
            EnsureItemSlot(sourceGrill, sourceIndex);
            EnsureItemSlot(targetGrill, targetIndex);

            if (sourceIndex >= sourceGrill.listItems.Count || targetIndex >= targetGrill.listItems.Count) return false;
            var sourceItem = sourceGrill.listItems[sourceIndex];
            if (sourceItem == null || sourceItem.itemId < 0) return false;
            var targetItem = targetGrill.listItems[targetIndex];

            sourceGrill.listItems[sourceIndex] = targetItem ?? CreateEmptyItemSlot();
            targetGrill.listItems[targetIndex] = sourceItem;

            UpdateMatchedAtAndNextAt();
            return true;
        }

        private void EnsureItemSlot(GrillData grill, int index)
        {
            if (grill == null) return;
            if (grill.listItems == null)
            {
                grill.listItems = new List<ItemData>();
            }

            while (grill.listItems.Count <= index)
            {
                grill.listItems.Add(CreateEmptyItemSlot());
            }
        }

        private static ItemData CreateEmptyItemSlot()
        {
            return new ItemData
            {
                itemId = -1,
                mechanicData = new MechanicData { mechanicType = MechanicType.Normal, requirement = 0 }
            };
        }

        public void InitializeEmptyQueues()
        {
            if (CurrentLevelData.waitingList == null)
                CurrentLevelData.waitingList = new SlotList { listSlots = new List<SlotData>(), mechanicData = new MechanicData() };

            if (CurrentLevelData.requirementList == null)
                CurrentLevelData.requirementList = new SlotList { listSlots = new List<SlotData>(), mechanicData = new MechanicData() };
        }

        public void AddSlot(bool isWaiting)
        {
            var list = isWaiting ? CurrentLevelData.waitingList.listSlots : CurrentLevelData.requirementList.listSlots;
            int newId = list.Count > 0 ? list.Max(s => s.slotId) + 1 : 0;

            list.Add(new SlotData
            {
                slotId = newId,
                matchItemId = -1,
                mechanicData = new MechanicData { mechanicType = MechanicType.Normal, requirement = 0 }
            });
            UpdateMatchedAtAndNextAt();
        }

        public void RemoveSlot(SlotData slotToRemove)
        {
            CurrentLevelData.waitingList.listSlots.Remove(slotToRemove);
            CurrentLevelData.requirementList.listSlots.Remove(slotToRemove);
            UpdateMatchedAtAndNextAt();
        }

        public void MoveSlot(SlotData slot, bool moveUp, bool isWaitingList)
        {
            if (CurrentLevelData == null) return;

            var list = isWaitingList ? CurrentLevelData.waitingList.listSlots : CurrentLevelData.requirementList.listSlots;
            int index = list.IndexOf(slot);

            if (index < 0 || index >= list.Count) return;
            int targetIndex = moveUp ? index - 1 : index + 1;
            if (targetIndex < 0 || targetIndex >= list.Count) return;

            var targetSlot = list[targetIndex];
            list[index] = targetSlot;
            list[targetIndex] = slot;

            int id = list[targetIndex].slotId;
            list[targetIndex].slotId = list[index].slotId;
            list[index].slotId = id;

            UpdateMatchedAtAndNextAt();
        }

        public void UpdateRequirementItem(SlotData slotToUpdate, int newItemId)
        {
            var slot = CurrentLevelData.requirementList.listSlots.FirstOrDefault(s => s.slotId == slotToUpdate.slotId);
            if (slot == null) return;

            int oldItemId = slot.matchItemId;
            slot.matchItemId = newItemId;

            if (oldItemId >= 0 && oldItemId != newItemId)
            {
                foreach (var s in CurrentLevelData.requirementList.listSlots)
                {
                    if (s.matchItemId == oldItemId)
                    {
                        s.matchItemId = newItemId;
                    }
                }

                ReplaceAllItemsOnMap(oldItemId, newItemId);
            }

            UpdateMatchedAtAndNextAt();
        }

        private void ReplaceAllItemsOnMap(int oldItemId, int newItemId)
        {
            if (CurrentLevelData == null) return;

            void ProcessList(List<GrillRowColumn> list)
            {
                foreach (var rc in list)
                {
                    if (rc.listGrill == null) continue;
                    foreach (var grill in rc.listGrill)
                    {
                        if (grill.listItems == null) continue;
                        foreach (var item in grill.listItems)
                        {
                            if (item.itemId == oldItemId)
                            {
                                item.itemId = newItemId;
                            }
                        }
                    }
                }
            }

            ProcessList(CurrentLevelData.grillRows);
            ProcessList(CurrentLevelData.grillColumns);
        }

        public void UpdateSlotMechanic(SlotData slotToUpdate, MechanicData newMechanic)
        {
            var waitingSlot = CurrentLevelData.waitingList.listSlots.FirstOrDefault(s => s.slotId == slotToUpdate.slotId);
            if (waitingSlot != null)
            {
                waitingSlot.mechanicData = newMechanic;
                return;
            }

            var requirementSlot = CurrentLevelData.requirementList.listSlots.FirstOrDefault(s => s.slotId == slotToUpdate.slotId);
            if (requirementSlot != null)
            {
                requirementSlot.mechanicData = newMechanic;
            }
            UpdateMatchedAtAndNextAt();
        }

        public void UpdateShowedSlots(bool isWaitingList, int count)
        {
            if (CurrentLevelData == null) return;
            var list = isWaitingList ? CurrentLevelData.waitingList : CurrentLevelData.requirementList;
            if (list != null)
            {
                list.showedSlots = count;
            }
            UpdateMatchedAtAndNextAt();
        }

        public void UpdateGrillMechanic(GrillData grillToUpdate, MechanicData newMechanic)
        {
            if (grillToUpdate == null) return;

            grillToUpdate.mechanicData = newMechanic;
            grillToUpdate.grillId = (int)newMechanic.mechanicType;
            UpdateMatchedAtAndNextAt();
        }

        public void RemoveGrill(GrillData grillToRemove)
        {
            if (grillToRemove == null) return;

            grillToRemove.grillId = -1;
            grillToRemove.mechanicData = null;
            grillToRemove.listItems.Clear();
            UpdateMatchedAtAndNextAt();
        }

        public void UpdateRowColumnMechanic(GrillRowColumn rowColumnToUpdate, MechanicData newMechanic)
        {
            if (rowColumnToUpdate == null) return;
            rowColumnToUpdate.mechanicData = newMechanic;
            UpdateMatchedAtAndNextAt();
        }

        public void UpdateLevelSettings(int index, LevelType type, float cooldown)
        {
            if (CurrentLevelData == null) return;
            CurrentLevelData.levelIndex = index;
            CurrentLevelData.levelType = type;
            CurrentLevelData.cooldown = cooldown;
            UpdateMatchedAtAndNextAt();
        }

        public void LoadMap(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                return;
            }
            CurrentLevelData = JsonConvert.DeserializeObject<LevelData>(json);
            UpdateMatchedAtAndNextAt();
            OnMapLoaded?.Invoke();
        }

        public void LoadLevelData(LevelData levelData)
        {
            if (levelData == null)
            {
                return;
            }

            CurrentLevelData = levelData;
            UpdateMatchedAtAndNextAt();
            OnMapLoaded?.Invoke();
        }

        public string SaveMap()
        {
            if (CurrentLevelData == null)
            {
                return string.Empty;
            }
            return JsonConvert.SerializeObject(CurrentLevelData, Formatting.Indented);
        }

        public int CalculateMaxLayerIndex()
        {
            if (CurrentLevelData == null) return 0;

            int maxIndex = 0;
            void Process(IEnumerable<GrillRowColumn> columns)
            {
                if (columns == null) return;
                foreach (var column in columns)
                {
                    if (column?.listGrill == null) continue;
                    foreach (var grill in column.listGrill)
                    {
                        int layers = MechanicLayerHelper.CalculateLayerCount(grill);
                        if (layers <= 0) continue;
                        maxIndex = Mathf.Max(maxIndex, layers - 1);
                    }
                }
            }

            Process(CurrentLevelData.grillRows);
            Process(CurrentLevelData.grillColumns);
            return maxIndex;
        }

        public void UpdateMatchedAtAndNextAt()
        {
            MatchedAtLayer.Clear();
            if (CurrentLevelData == null || CurrentLevelData.requirementList?.listSlots == null)
            {
                return;
            }

            var orderedItems = BuildOrderedItemIds();
            var itemPositions = new Dictionary<int, List<int>>();
            for (int index = 0; index < orderedItems.Count; index++)
            {
                int id = orderedItems[index].ItemId;
                if (id < 0) continue;
                if (!itemPositions.TryGetValue(id, out var list))
                {
                    list = new List<int>();
                    itemPositions[id] = list;
                }
                list.Add(index);
            }

            const int groupSize = 3;
            var groupTracker = new Dictionary<int, int>();

            foreach (var slot in CurrentLevelData.requirementList.listSlots)
            {
                if (slot == null || slot.matchItemId < 0)
                {
                    MatchedAtLayer.Add((-1, -1));
                    continue;
                }

                if (!itemPositions.TryGetValue(slot.matchItemId, out var positions) || positions.Count == 0)
                {
                    MatchedAtLayer.Add((-1, -1));
                    continue;
                }

                int groupIndex = groupTracker.TryGetValue(slot.matchItemId, out int tracked) ? tracked : 0;
                int matchedAt = GetGroupEndIndex(positions, groupIndex, groupSize);
                int matchedLayer = -1;
                if (matchedAt >= 0 && matchedAt < orderedItems.Count)
                {
                    matchedLayer = orderedItems[matchedAt].LayerIndex;
                }

                MatchedAtLayer.Add((matchedAt, matchedLayer));
                groupTracker[slot.matchItemId] = groupIndex + 1;
            }
        }

        private List<(int ItemId, int LayerIndex)> BuildOrderedItemIds()
        {
            var ordered = new List<(int ItemId, int LayerIndex)>();
            if (CurrentLevelData == null) return ordered;

            bool isRowBased = CurrentLevelData.grillRows.Count > 0 || CurrentLevelData.grillColumns.Count == 0;
            var rows = isRowBased ? CurrentLevelData.grillRows : CurrentLevelData.grillColumns;
            AppendRowColumns(rows, ordered);
            return ordered;
        }

        private void AppendRowColumns(IEnumerable<GrillRowColumn> rows, List<(int ItemId, int LayerIndex)> ordered)
        {
            if (rows == null) return;

            int maxLayerCount = 0;
            var grillsByLayer = new List<(GrillData Grill, int LayerCount)>();
            foreach (var row in rows)
            {
                if (row?.listGrill == null) continue;
                foreach (var grill in row.listGrill)
                {
                    int layerCount = MechanicLayerHelper.CalculateLayerCount(grill);
                    maxLayerCount = Mathf.Max(maxLayerCount, layerCount);
                    grillsByLayer.Add((grill, layerCount));
                }
            }

            for (int layer = 0; layer < maxLayerCount; layer++)
            {
                foreach (var (grill, layerCount) in grillsByLayer)
                {
                    AppendLayerItems(grill, layer, ordered);
                }
            }
        }

        private void AppendLayerItems(GrillData grill, int layerIndex, List<(int ItemId, int LayerIndex)> ordered)
        {
            if (grill == null || grill.listItems == null) return;
            int maxItemsPerLayer = MechanicLayerHelper.GetMaxItemsPerLayer(grill.mechanicData?.mechanicType ?? MechanicType.Normal);
            if (maxItemsPerLayer <= 0) return;

            int startIndex = layerIndex * maxItemsPerLayer;
            if (startIndex >= grill.listItems.Count) return;

            int endIndex = Mathf.Min(startIndex + maxItemsPerLayer, grill.listItems.Count);
            for (int i = startIndex; i < endIndex; i++)
            {
                var item = grill.listItems[i];
                if (item == null || item.itemId < 0) continue;
                ordered.Add((item.itemId, layerIndex));
            }
        }

        private int GetGroupEndIndex(List<int> positions, int groupIndex, int groupSize)
        {
            if (positions == null || positions.Count == 0 || groupSize <= 0) return -1;
            int start = groupIndex * groupSize;
            if (start >= positions.Count) return -1;
            int end = Mathf.Min(start + groupSize, positions.Count) - 1;
            return positions[end];
        }
    }
}