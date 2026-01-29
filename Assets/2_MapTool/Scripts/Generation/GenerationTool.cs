namespace MapTool.Generation
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Game.Scripts.Level;
    using Newtonsoft.Json;
    using UnityEngine;

    public static class GenerationTool
    {
        public const int ItemsPerLayer = 3;
        private static readonly int[] PhaseSatisfiedLayerCaps = { 2, 3, 4, 5, int.MaxValue };
        private static readonly int[] PhaseWaitingLayerStarts = { 3, 4, 5, 6, int.MaxValue };
        private static readonly System.Random Random = new System.Random();

        public static LevelData Generate(LevelGenerationRequest request)
        {
            ValidateRequest(request);
            var grills = CreateGrillBuffers(request.Grills);
            var slots = CreateSlots(request.Grills);
            var assignments = BuildAssignments(request.Orders);
            Distribute(assignments, grills, slots, request.Empty);
            return BuildLevelData(grills, request);
        }

        public static void SaveToFile(LevelData levelData, string path)
        {
            if (levelData == null) throw new ArgumentNullException(nameof(levelData));
            if (string.IsNullOrEmpty(path)) throw new ArgumentException(nameof(path));
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            File.WriteAllText(path, JsonConvert.SerializeObject(levelData, Formatting.Indented));
        }

        private static void ValidateRequest(LevelGenerationRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (request.Orders == null || request.Orders.Count == 0) throw new ArgumentException("Orders are required");
            if (request.Grills == null || request.Grills.Count == 0) throw new ArgumentException("Grills are required");
            int totalSlots = request.Grills.Sum(g => (g.WaitDishCount + 1) * ItemsPerLayer);
            int requiredSlots = request.Orders.Count * ItemsPerLayer;
            if (totalSlots < requiredSlots) throw new InvalidOperationException("Insufficient grill capacity for orders");
            int availableEmptySlots = totalSlots - requiredSlots;
            if (request.Empty > availableEmptySlots) throw new InvalidOperationException($"Requested empty slots ({request.Empty}) exceed available unused slots ({availableEmptySlots})");
        }

        private static List<GrillBuffer> CreateGrillBuffers(IReadOnlyList<GrillSetup> grills)
        {
            var list = new List<GrillBuffer>(grills.Count);
            for (int i = 0; i < grills.Count; i++)
            {
                list.Add(new GrillBuffer(grills[i].WaitDishCount));
            }
            return list;
        }

        private static List<SlotRef> CreateSlots(IReadOnlyList<GrillSetup> grills)
        {
            var slots = new List<SlotRef>();
            for (int i = 0; i < grills.Count; i++)
            {
                int layers = grills[i].WaitDishCount + 1;
                for (int layer = 0; layer < layers; layer++)
                {
                    for (int slot = 0; slot < ItemsPerLayer; slot++)
                    {
                        slots.Add(new SlotRef
                        {
                            GrillIndex = i,
                            LayerIndex = layer,
                            SlotIndex = slot
                        });
                    }
                }
            }
            return slots;
        }

        private static List<OrderAssignment> BuildAssignments(IReadOnlyList<int> orders)
        {
            var assignments = new List<OrderAssignment>(orders.Count);
            var phaseCounts = CalculatePhaseCounts(orders.Count);
            int offset = 0;
            for (int phase = 0; phase < phaseCounts.Length; phase++)
            {
                int count = phaseCounts[phase];
                int satisfied = GetSatisfiedCountForPhase(phase, count);
                for (int i = 0; i < count; i++)
                {
                    assignments.Add(new OrderAssignment
                    {
                        ItemId = orders[offset + i],
                        PhaseIndex = phase,
                        ShouldWait = phase < 4 && i >= satisfied
                    });
                }
                offset += count;
            }
            return assignments;
        }

        private static int[] CalculatePhaseCounts(int totalOrders)
        {
            var counts = new int[5];
            if (totalOrders == 0) return counts;
            counts[0] = Mathf.RoundToInt(totalOrders * 0.35f);
            counts[1] = Mathf.RoundToInt(totalOrders * 0.10f);
            counts[2] = Mathf.RoundToInt(totalOrders * 0.15f);
            counts[3] = Mathf.RoundToInt(totalOrders * 0.20f);
            AdjustPhaseCounts(counts, totalOrders);
            counts[4] = totalOrders - (counts[0] + counts[1] + counts[2] + counts[3]);
            return counts;
        }

        private static void AdjustPhaseCounts(int[] counts, int totalOrders)
        {
            int sum = counts[0] + counts[1] + counts[2] + counts[3];
            if (sum <= totalOrders) return;
            int diff = sum - totalOrders;
            for (int i = counts.Length - 2; i >= 0 && diff > 0; i--)
            {
                int reduction = Mathf.Min(diff, counts[i]);
                counts[i] -= reduction;
                diff -= reduction;
            }
        }

        private static int GetSatisfiedCountForPhase(int phase, int count)
        {
            if (count == 0) return 0;
            if (phase == 4) return count;
            return Mathf.Clamp(Mathf.RoundToInt(count * 0.8f), 0, count);
        }

        private static void Distribute(List<OrderAssignment> assignments, List<GrillBuffer> grills, List<SlotRef> slots, int empty)
        {
            foreach (var assignment in assignments)
            {
                for (int copy = 0; copy < ItemsPerLayer; copy++)
                {
            var slot = assignment.ShouldWait
                        ? FindSlot(slots, grills, PhaseWaitingLayerStarts[assignment.PhaseIndex], int.MaxValue, assignment.ItemId)
                        : FindSlot(slots, grills, 0, PhaseSatisfiedLayerCaps[assignment.PhaseIndex], assignment.ItemId);
                    if (slot == null)
                    {
                slot = FindSlot(slots, grills, 0, int.MaxValue, assignment.ItemId);
                    }
                    if (slot == null) throw new InvalidOperationException("Not enough slots for assignments");
                    AssignSlot(grills[slot.GrillIndex], slot, assignment.ItemId);
                    slot.Used = true;
                }
            }

            var remainingSlots = slots.Where(s => !s.Used).ToList();
            Shuffle(remainingSlots);
            foreach (var slot in remainingSlots)
            {
                AssignSlot(grills[slot.GrillIndex], slot, -1);
                slot.Used = true;
            }

            EnsureLayerVisibility(grills);
            EnsureFirstGrillHasEmptySlots(grills, empty);
        }

        private static SlotRef FindSlot(List<SlotRef> slots, List<GrillBuffer> buffers, int minLayerInclusive, int maxLayerInclusive, int? itemId = null)
        {
            var candidates = new List<SlotRef>();
            foreach (var slot in slots)
            {
                if (slot.Used) continue;
                if (slot.LayerIndex < minLayerInclusive || slot.LayerIndex > maxLayerInclusive) continue;
                if (itemId.HasValue && !CanPlaceInLayer(buffers[slot.GrillIndex], slot.LayerIndex, itemId.Value)) continue;
                candidates.Add(slot);
            }
            if (candidates.Count == 0) return null;
            int index = Random.Next(candidates.Count);
            return candidates[index];
        }

        private static bool CanPlaceInLayer(GrillBuffer buffer, int layerIndex, int itemId)
        {
            if (buffer == null || buffer.Items == null) return true;
            int start = layerIndex * ItemsPerLayer;
            int count = 0;
            for (int offset = 0; offset < ItemsPerLayer; offset++)
            {
                int index = start + offset;
                if (index >= buffer.Items.Length) break;
                if (buffer.Items[index].itemId == itemId)
                {
                    count++;
                }
            }
            return count < 2;
        }

        private static void AssignSlot(GrillBuffer buffer, SlotRef slot, int itemId)
        {
            int index = slot.LayerIndex * ItemsPerLayer + slot.SlotIndex;
            buffer.Items[index] = new ItemData
            {
                itemId = itemId,
                mechanicData = new MechanicData
                {
                    mechanicType = MechanicType.Normal,
                    requirement = 0
                }
            };
        }

        private static void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int swapIndex = Random.Next(i + 1);
                (list[i], list[swapIndex]) = (list[swapIndex], list[i]);
            }
        }

        private static void EnsureLayerVisibility(List<GrillBuffer> grills)
        {
            foreach (var buffer in grills)
            {
                for (int layer = 0; layer < buffer.LayerCount; layer++)
                {
                    if (LayerHasRealItem(buffer, layer)) continue;
                    if (TrySwapWithinLayer(buffer, layer)) continue;
                    TrySwapFromLowerLayer(buffer, layer + 1, layer);
                }
            }
        }

        private static void EnsureFirstGrillHasEmptySlots(List<GrillBuffer> grills, int empty)
        {
            if (grills == null || grills.Count == 0) return;
            int requiredEmptySlots = empty;
            int currentEmpty = 0;
            // var first = grills[0];
            // int currentEmpty = CountEmptySlotsInRange(first, 0, ItemsPerLayer);
            // if (currentEmpty >= requiredEmptySlots) return;

            // while (currentEmpty < requiredEmptySlots)
            // {
            //     int filledIndex = FindFilledIndexInRange(first, 0, ItemsPerLayer);
            //     if (filledIndex < 0) break;

            //     var emptySlot = FindTargetSlot(grills, first);
            //     if (emptySlot == null) break;

            //     emptySlot.Buffer.Items[emptySlot.Index] = first.Items[filledIndex];
            //     first.Items[filledIndex] = CreateEmptyItemData();
            //     currentEmpty++;
            // }

            for(int i = 0; i < grills.Count; i++){
                var first = grills[i];
                int emptySlots = CountEmptySlotsInRange(first, 0, ItemsPerLayer);
                currentEmpty += emptySlots;
                if (currentEmpty >= requiredEmptySlots) return;
                while(emptySlots < ItemsPerLayer - 1){
                    int filledIndex = FindFilledIndexInRange(first, 0, ItemsPerLayer);
                    if (filledIndex < 0) break;
                    var emptySlot = FindTargetSlot(grills, first);
                    if (emptySlot == null) break;
                    emptySlot.Buffer.Items[emptySlot.Index] = first.Items[filledIndex];
                    first.Items[filledIndex] = CreateEmptyItemData();
                    emptySlots++;
                    currentEmpty++;
                    if (currentEmpty >= requiredEmptySlots) return;
                }
            }
        }

        private static int CountEmptySlotsInRange(GrillBuffer buffer, int start, int count)
        {
            int empty = 0;
            for (int i = start; i < start + count && i < buffer.Items.Length; i++)
            {
                if (buffer.Items[i].itemId == -1)
                {
                    empty++;
                }
            }
            return empty;
        }

        private static int FindFilledIndexInRange(GrillBuffer buffer, int start, int count)
        {
            for (int i = start; i < start + count && i < buffer.Items.Length; i++)
            {
                if (buffer.Items[i].itemId != -1)
                {
                    return i;
                }
            }
            return -1;
        }

        private static SlotLocation FindTargetSlot(List<GrillBuffer> grills, GrillBuffer first)
        {
            int higherLayerIndex = FindEmptySlotInRange(first, ItemsPerLayer, first.Items.Length - ItemsPerLayer);
            if (higherLayerIndex >= 0)
            {
                return new SlotLocation { Buffer = first, Index = higherLayerIndex };
            }

            for (int i = 1; i < grills.Count; i++)
            {
                var buffer = grills[i];
                int emptyIndex = FindEmptySlotInRange(buffer, 0, buffer.Items.Length);
                if (emptyIndex >= 0)
                {
                    return new SlotLocation { Buffer = buffer, Index = emptyIndex };
                }
            }

            return null;
        }

        private static int FindEmptySlotInRange(GrillBuffer buffer, int start, int count)
        {
            for (int i = start; i < start + count && i < buffer.Items.Length; i++)
            {
                if (buffer.Items[i].itemId == -1)
                {
                    return i;
                }
            }
            return -1;
        }

        private static ItemData CreateEmptyItemData()
        {
            return new ItemData
            {
                itemId = -1,
                mechanicData = new MechanicData
                {
                    mechanicType = MechanicType.Normal,
                    requirement = 0
                }
            };
        }

        private static bool LayerHasRealItem(GrillBuffer buffer, int layer)
        {
            int start = layer * ItemsPerLayer;
            for (int i = 0; i < ItemsPerLayer; i++)
            {
                if (buffer.Items[start + i].itemId != -1)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool TrySwapWithinLayer(GrillBuffer buffer, int layer)
        {
            int start = layer * ItemsPerLayer;
            var filledIndices = new List<int>();
            var emptyIndices = new List<int>();

            for (int i = 0; i < ItemsPerLayer; i++)
            {
                int index = start + i;
                if (buffer.Items[index].itemId == -1)
                {
                    emptyIndices.Add(index);
                }
                else
                {
                    filledIndices.Add(index);
                }
            }

            if (filledIndices.Count == 0 || emptyIndices.Count == 0) return false;

            int fromIndex = filledIndices[Random.Next(filledIndices.Count)];
            int toIndex = emptyIndices[Random.Next(emptyIndices.Count)];
            (buffer.Items[toIndex], buffer.Items[fromIndex]) = (buffer.Items[fromIndex], buffer.Items[toIndex]);
            return true;
        }

        private static void TrySwapFromLowerLayer(GrillBuffer buffer, int startLayer, int targetLayer)
        {
            int donorIndex = FindDonorIndex(buffer, startLayer);
            if (donorIndex < 0) return;
            int targetIndex = targetLayer * ItemsPerLayer;
            (buffer.Items[targetIndex], buffer.Items[donorIndex]) = (buffer.Items[donorIndex], buffer.Items[targetIndex]);
        }

        private static int FindDonorIndex(GrillBuffer buffer, int startLayer)
        {
            int startIndex = startLayer * ItemsPerLayer;
            for (int i = startIndex; i < buffer.Items.Length; i++)
            {
                if (buffer.Items[i].itemId != -1)
                {
                    return i;
                }
            }
            return -1;
        }

        private static LevelData BuildLevelData(List<GrillBuffer> grills, LevelGenerationRequest request)
        {
            var levelData = new LevelData
            {
                levelIndex = request.LevelIndex,
                levelType = request.LevelType,
                cooldown = request.Cooldown,
                grillRows = new List<GrillRowColumn>(),
                grillColumns = new List<GrillRowColumn>(),
                waitingList = CreateWaitingSlotList(),
                requirementList = CreateRequirementSlotList(request.Orders)
            };
            if (request.UseRows)
            {
                levelData.grillRows.AddRange(BuildRows(grills, request.GrillsPerRow));
            }
            else
            {
                levelData.grillColumns.AddRange(BuildColumns(grills, request.GrillsPerRow));
            }
            return levelData;
        }

        private static SlotList CreateWaitingSlotList()
        {
            var list = new List<SlotData>();
            for (int i = 0; i < 5; i++)
            {
                list.Add(new SlotData
                {
                    slotId = i,
                    matchItemId = -1,
                    mechanicData = new MechanicData
                    {
                        mechanicType = MechanicType.Normal,
                        requirement = 0
                    }
                });
            }

            return new SlotList
            {
                showedSlots = 5,
                listSlots = list,
                mechanicData = new MechanicData
                {
                    mechanicType = MechanicType.Normal,
                    requirement = 0
                }
            };
        }

        private static SlotList CreateRequirementSlotList(IReadOnlyList<int> orders)
        {
            var list = new List<SlotData>(orders.Count);
            for (int i = 0; i < orders.Count; i++)
            {
                list.Add(new SlotData
                {
                    slotId = i,
                    matchItemId = orders[i],
                    mechanicData = new MechanicData
                    {
                        mechanicType = MechanicType.Normal,
                        requirement = 0
                    }
                });
            }

            return new SlotList
            {
                showedSlots = Mathf.Clamp(2, 0, list.Count),
                listSlots = list,
                mechanicData = new MechanicData
                {
                    mechanicType = MechanicType.Normal,
                    requirement = 0
                }
            };
        }

        private static List<GrillRowColumn> BuildRows(List<GrillBuffer> grills, int grillsPerRow)
        {
            var rows = new List<GrillRowColumn>();
            int rcId = 0;
            var chunk = new List<GrillBuffer>();
            for (int i = 0; i < grills.Count; i++)
            {
                chunk.Add(grills[i]);
                if (chunk.Count == grillsPerRow || i == grills.Count - 1)
                {
                    rows.Add(CreateRow(chunk, rcId));
                    chunk.Clear();
                    rcId++;
                }
            }
            return rows;
        }

        private static GrillRowColumn CreateRow(List<GrillBuffer> buffers, int rcId)
        {
            var row = new GrillRowColumn
            {
                rcId = rcId,
                mechanicData = new MechanicData
                {
                    mechanicType = MechanicType.Normal,
                    requirement = 0
                },
                listGrill = new List<GrillData>(buffers.Count)
            };
            for (int i = 0; i < buffers.Count; i++)
            {
                row.listGrill.Add(CreateGrillData(buffers[i], new Vector2Int(i, rcId)));
            }
            return row;
        }

        private static List<GrillRowColumn> BuildColumns(List<GrillBuffer> grills, int grillsPerColumn)
        {
            var columns = new List<GrillRowColumn>();

            int index = 0;
            int rcId = 0;
            while (index < grills.Count)
            {
                var chunk = new List<GrillBuffer>();
                for (int layer = 0; layer < grillsPerColumn && index < grills.Count; layer++)
                {
                    chunk.Add(grills[index]);
                    index++;
                }

                columns.Add(CreateColumn(chunk, rcId));
                rcId++;
            }

            return columns;
        }

        private static GrillData CreateGrillData(GrillBuffer buffer, Vector2Int position)
        {
            return new GrillData
            {
                grillId = (int)MechanicType.Normal,
                mechanicData = new MechanicData
                {
                    mechanicType = MechanicType.Normal,
                    requirement = 0
                },
                listItems = buffer.Items.ToList(),
                position = position,
                orderInLayer = 0
            };
        }

        private static GrillRowColumn CreateColumn(List<GrillBuffer> buffers, int rcId)
        {
            var column = new GrillRowColumn
            {
                rcId = rcId,
                mechanicData = new MechanicData
                {
                    mechanicType = MechanicType.Normal,
                    requirement = 0
                },
                listGrill = new List<GrillData>(buffers.Count)
            };

            for (int i = 0; i < buffers.Count; i++)
            {
                column.listGrill.Add(CreateGrillData(buffers[i], new Vector2Int(rcId, i)));
            }

            return column;
        }

        private class GrillBuffer
        {
            public GrillBuffer(int waitDishCount)
            {
                LayerCount = waitDishCount + 1;
                Items = new ItemData[LayerCount * ItemsPerLayer];
                for (int i = 0; i < Items.Length; i++)
                {
                    Items[i] = new ItemData
                    {
                        itemId = -1,
                        mechanicData = new MechanicData
                        {
                            mechanicType = MechanicType.Normal,
                            requirement = 0
                        }
                    };
                }
            }

            public int LayerCount { get; }
            public ItemData[] Items { get; }
        }

        private class SlotRef
        {
            public int GrillIndex { get; set; }
            public int LayerIndex { get; set; }
            public int SlotIndex { get; set; }
            public bool Used { get; set; }
        }

        private class OrderAssignment
        {
            public int ItemId { get; set; }
            public int PhaseIndex { get; set; }
            public bool ShouldWait { get; set; }
        }

        private class SlotLocation
        {
            public GrillBuffer Buffer { get; set; }
            public int Index { get; set; }
        }
    }

    [Serializable]
    public class OrderGenerationConfig
    {
        public int grillCount = 3;
        public int maxDishPerGrill = 2;
        public int orderCount = 10;
        public int orderTypeCount = 5;
        public int levelIndex = 1;
        public LevelType levelType = LevelType.Normal;
        public float cooldown = 300f;
        public bool useRows = true;
        public int grillsPerRow = 3;
        public bool useSeed;
        public int seed;
        public int empty = 2;
    }

    public class LevelBlueprint
    {
        public LevelBlueprint(List<int> orders, List<GrillSetup> grills)
        {
            Orders = orders;
            Grills = grills;
        }

        public List<int> Orders { get; }
        public List<GrillSetup> Grills { get; }
    }

    public static class LevelGenerationPipeline
    {
        public static LevelData GenerateLevel(OrderGenerationConfig config)
        {
            ValidateConfig(config);
            const int maxAttempts = 5;
            var random = config.useSeed ? new System.Random(config.seed) : new System.Random();
            LevelData levelData;
            int attempt = 0;

            do
            {
                var blueprint = GenerateBlueprint(config, random);
                var request = new LevelGenerationRequest(blueprint.Orders, blueprint.Grills, config.levelIndex, config.levelType, config.cooldown, config.useRows, config.grillsPerRow, config.empty);
                levelData = GenerationTool.Generate(request);
                attempt++;
            }
            while (!config.useSeed && attempt < maxAttempts && !HasLayerZeroEmptySlots(levelData, config.empty));

            return levelData;
        }

        public static LevelBlueprint GenerateBlueprint(OrderGenerationConfig config, System.Random random)
        {
            ValidateConfig(config);
            var grills = BuildGrillSetups(config, random);
            var orders = BuildOrders(config, random);
            return new LevelBlueprint(orders, grills);
        }

        private static void ValidateConfig(OrderGenerationConfig config)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));
            if (config.grillCount <= 0) throw new ArgumentException("Invalid grill count");
            if (config.maxDishPerGrill < 0) throw new ArgumentException("Invalid max dish");
            if (config.orderCount <= 0) throw new ArgumentException("Invalid order count");
            if (config.orderTypeCount <= 0) throw new ArgumentException("Invalid order type count");
            if (config.grillsPerRow <= 0) throw new ArgumentException("Invalid grills per row");
            if (config.empty < 0) throw new ArgumentException("Invalid empty count");
        }

        private static List<GrillSetup> BuildGrillSetups(OrderGenerationConfig config, System.Random random)
        {
            var waitDishCounts = new int[config.grillCount];
            int currentLayers = config.grillCount;
            int neededEmptyGroups = Mathf.Max(1, Mathf.CeilToInt((float)config.empty / GenerationTool.ItemsPerLayer));
            int requiredLayers = config.orderCount + neededEmptyGroups;

            while (currentLayers < requiredLayers)
            {
                var candidates = Enumerable.Range(0, waitDishCounts.Length)
                    .Where(i => waitDishCounts[i] < config.maxDishPerGrill)
                    .ToList();

                if (candidates.Count == 0)
                {
                    throw new InvalidOperationException("Not enough grill capacity for requested orders");
                }

                int index = candidates[random.Next(candidates.Count)];
                waitDishCounts[index]++;
                currentLayers++;
            }

            var grills = new List<GrillSetup>(config.grillCount);
            for (int i = 0; i < waitDishCounts.Length; i++)
            {
                grills.Add(new GrillSetup(waitDishCounts[i]));
            }
            return grills;
        }

        private static List<int> BuildOrders(OrderGenerationConfig config, System.Random random)
        {
            var orders = new List<int>(config.orderCount);
            int minOrderId = 1;
            int maxOrderId = config.orderTypeCount;

            int uniqueNeeded = Mathf.Min(config.orderTypeCount, config.orderCount);
            var typeIds = Enumerable.Range(minOrderId, config.orderTypeCount).ToList();
            Shuffle(typeIds, random);

            for (int i = 0; i < uniqueNeeded; i++)
            {
                orders.Add(typeIds[i]);
            }

            for (int i = uniqueNeeded; i < config.orderCount; i++)
            {
                orders.Add(random.Next(minOrderId, maxOrderId + 1));
            }

            return orders;
        }

        private static void Shuffle(List<int> list, System.Random random)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int swapIndex = random.Next(0, i + 1);
                (list[i], list[swapIndex]) = (list[swapIndex], list[i]);
            }
        }

        private static bool HasLayerZeroEmptySlots(LevelData levelData, int empty)
        {
            if (levelData == null) return false;

            IEnumerable<GrillData> rows = levelData.grillRows?.SelectMany(r => r.listGrill) ?? Enumerable.Empty<GrillData>();
            IEnumerable<GrillData> columns = levelData.grillColumns?.SelectMany(c => c.listGrill) ?? Enumerable.Empty<GrillData>();
            IEnumerable<GrillData> allGrills = rows.Concat(columns);

            int emptySlots = 0;
            foreach (var grill in allGrills)
            {
                if (grill?.listItems == null) continue;

                int maxSlots = Mathf.Min(GenerationTool.ItemsPerLayer, grill.listItems.Count);
                for (int i = 0; i < maxSlots; i++)
                {
                    if (grill.listItems[i].itemId == -1)
                    {
                        emptySlots++;
                        if (emptySlots >= empty)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }
    }
}