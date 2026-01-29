using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Level;
using MapTool.Core;
using UnityEngine;

namespace Game.LevelGeneration
{
    public class PhaseStatistics
    {
        public int phaseIndex;
        public int originalPhaseIndex;
        public int totalObjects;
        public int emptySlots;
        public int match3Count;
        public int quota;
    }

    public class LevelGenerationController
    {
        private List<GrillData>    _grillDatas = new List<GrillData>();
        private List<MechanicType> _availableMechanicTypes;
        private bool               _isForceSpecificMechanic;
        private int                _mechanicInLevel;
        private int                _currentMechanicCount;
        public List<PhaseStatistics> PhaseStatisticsList { get; private set; } = new List<PhaseStatistics>();

        public LevelData GenerateLevel(GenerationConfig config, List<MechanicType> availableMechanicTypes, bool forceSpecificMechanic)
        {
            _availableMechanicTypes  = availableMechanicTypes;
            _isForceSpecificMechanic = forceSpecificMechanic;
            _mechanicInLevel         = Random.Range(config.blockerNumMin, config.blockerNumMax + 1);
            _currentMechanicCount    = 0;

            LevelData levelData = new LevelData()
            {
                waitingList = new SlotList()
                {
                    listSlots    = new List<SlotData>(),
                    mechanicData = new MechanicData(),
                },
                requirementList = new SlotList()
                {
                    listSlots    = new List<SlotData>(),
                    mechanicData = new MechanicData(),
                }
            };

            int       totalGrillCount = BuildLevelMap(config, levelData);
            List<int> orderList       = BuildLevelRequirement(config, levelData, totalGrillCount);
            var (dictGrillLayer, empty) = BuildLevelMapWaitingDish(config, levelData, orderList);
            BuildAssignObjectToLayer(config, dictGrillLayer, orderList, empty, levelData);
            EnsureFirstThreeGrillsHaveEmptySlots(levelData);
            BuildLevelMechanic(config, levelData, orderList);
            CleanupEmptyLayers(levelData);
            return levelData;
        }

        private int BuildLevelMap(GenerationConfig config, LevelData levelData)
        {
            int totalGrillCount;
            _grillDatas.Clear();
            var grillRowMechanic = GetRandomGrillRowColum();
            if (grillRowMechanic != MechanicType.Normal)
            {
                _currentMechanicCount++;
                levelData.grillColumns = new List<GrillRowColumn>();
                MechanicType specialMechanicType = grillRowMechanic;

                int applyColumn = Random.Range(config.grillConfig.specialGrillConfig.minApply, config.grillConfig.specialGrillConfig.maxApply + 1);
                for (int i = 0; i < applyColumn; i++)
                {
                    levelData.grillColumns.Add(new GrillRowColumn
                    {
                        rcId      = i,
                        listGrill = new List<GrillData>(),
                        mechanicData = new MechanicData()
                        {
                            mechanicType = specialMechanicType,
                            requirement  = 0
                        }
                    });
                }

                int grillsPerSpecialColumn = specialMechanicType == MechanicType.MoveGrill ? 6 : 8;
                int minRequiredGrills = applyColumn * grillsPerSpecialColumn;
                int baseGrillCount = Random.Range(config.grillConfig.min, Mathf.Min(config.grillConfig.max + 1, 10));
                totalGrillCount = Mathf.Max(baseGrillCount + applyColumn * (specialMechanicType == MechanicType.MoveGrill ? 2 : 4), minRequiredGrills);
                
                for (int i = 0; i < totalGrillCount; i++)
                {
                    GrillData grillData = new GrillData()
                    {
                        grillId = i,
                        mechanicData = new MechanicData
                        {
                            mechanicType = MechanicType.Normal,
                            requirement  = 0
                        },
                        listItems = new List<ItemData>()
                    };
                    _grillDatas.Add(grillData);
                }

                for (int i = 0; i < applyColumn; i++)
                {
                    for (int j = 0; j < grillsPerSpecialColumn; j++)
                    {
                        int index = i * grillsPerSpecialColumn + j;
                        if (index >= _grillDatas.Count) break;
                        
                        var grillData = _grillDatas[index];
                        grillData.position = new Vector2Int(i, j);
                        levelData.grillColumns[i].listGrill.Add(grillData);
                    }
                }

                int remainingGrill  = totalGrillCount - applyColumn * grillsPerSpecialColumn;
                int remainingColumn = Mathf.CeilToInt(remainingGrill / 4f);
                int totalAdsGrill   = Mathf.Min(remainingColumn * 4 - remainingGrill, Random.Range(0, GameManagerLucNN.ins.maxAdsGrillInGame + 1));
                while (totalAdsGrill > 0)
                {
                    int randomIndex = Random.Range(_grillDatas.Count - remainingGrill, _grillDatas.Count);
                    if (_grillDatas[randomIndex].mechanicData.mechanicType != MechanicType.Normal)
                    {
                        continue;
                    }

                    _grillDatas[randomIndex].mechanicData.mechanicType = MechanicType.AdsGrill;
                    _grillDatas[randomIndex].mechanicData.requirement  = 0;
                    _grillDatas[randomIndex].listItems.Clear();
                    totalAdsGrill--;
                }

                int startIndexForNormalColumns = applyColumn * grillsPerSpecialColumn;
                for (int i = 0; i < remainingColumn; i++)
                {
                    List<GrillData> columnGrillDatas = new List<GrillData>();
                    for (int j = 0; j < 4; j++)
                    {
                        int grillIndex = startIndexForNormalColumns + (i * 4 + j);
                        if (grillIndex < _grillDatas.Count)
                        {
                            columnGrillDatas.Add(_grillDatas[grillIndex]);
                            _grillDatas[grillIndex].position = new Vector2Int(applyColumn + i, j);
                        }
                    }

                    levelData.grillColumns.Add(new GrillRowColumn
                    {
                        rcId      = applyColumn + i,
                        listGrill = columnGrillDatas,
                        mechanicData = new MechanicData()
                        {
                            mechanicType = MechanicType.Normal,
                            requirement  = 0
                        }
                    });
                }
            }
            else
            {
                var isUseConveyor = IsUseConveyor();
                levelData.grillRows = new List<GrillRowColumn>();
                if (isUseConveyor)
                {
                    _currentMechanicCount++;
                    totalGrillCount = Random.Range(Mathf.Min(config.grillConfig.min, 9), Mathf.Min(config.grillConfig.max + 1, 10));
                    for (int i = 0; i < totalGrillCount; i++)
                    {
                        GrillData grillData = new GrillData()
                        {
                            grillId = i,
                            mechanicData = new MechanicData
                            {
                                mechanicType = MechanicType.Normal,
                                requirement  = 0
                            },
                            listItems = new List<ItemData>()
                        };
                        _grillDatas.Add(grillData);
                    }

                    int totalRow      = Mathf.CeilToInt(totalGrillCount / 3f);
                    int totalAdsGrill = Mathf.Min(totalRow * 3 - totalGrillCount, Random.Range(0, GameManagerLucNN.ins.maxAdsGrillInGame + 1));

                    while (totalAdsGrill > 0)
                    {
                        int randomIndex = Random.Range(0, _grillDatas.Count);
                        if (_grillDatas[randomIndex].mechanicData.mechanicType != MechanicType.Normal)
                        {
                            continue;
                        }

                        _grillDatas[randomIndex].mechanicData.mechanicType = MechanicType.AdsGrill;
                        _grillDatas[randomIndex].mechanicData.requirement  = 0;
                        _grillDatas[randomIndex].listItems.Clear();
                        totalAdsGrill--;
                    }

                    for (int i = 0; i < totalRow; i++)
                    {
                        List<GrillData> rowGrillDatas = new List<GrillData>();
                        for (int j = 0; j < 3; j++)
                        {
                            int grillIndex = i * 3 + j;
                            if (grillIndex < totalGrillCount)
                            {
                                rowGrillDatas.Add(_grillDatas[grillIndex]);
                                _grillDatas[grillIndex].position = new Vector2Int(j, i);
                            }
                        }

                        levelData.grillRows.Add(new GrillRowColumn
                        {
                            rcId      = i,
                            listGrill = rowGrillDatas,
                            mechanicData = new MechanicData()
                            {
                                mechanicType = MechanicType.Normal,
                                requirement  = 0
                            }
                        });
                    }

                    levelData.grillRows.Add(new GrillRowColumn
                    {
                        rcId = totalRow + 1,
                        listGrill = new List<GrillData>()
                        {
                            new GrillData
                            {
                                grillId = totalGrillCount + 1,
                                mechanicData = new MechanicData
                                {
                                    mechanicType = MechanicType.Conveyor,
                                    requirement  = 0
                                },
                                position  = new Vector2Int(0, totalRow + 1),
                                listItems = new List<ItemData>()
                            }
                        },
                        mechanicData = new MechanicData()
                        {
                            mechanicType = MechanicType.Normal,
                            requirement  = 0
                        }
                    });
                }
                else
                {
                    totalGrillCount = Random.Range(config.grillConfig.min, config.grillConfig.max + 1);
                    for (int i = 0; i < totalGrillCount; i++)
                    {
                        GrillData grillData = new GrillData()
                        {
                            grillId = i,
                            mechanicData = new MechanicData
                            {
                                mechanicType = MechanicType.Normal,
                                requirement  = 0
                            },
                            listItems = new List<ItemData>()
                        };
                        _grillDatas.Add(grillData);
                    }

                    int totalRow      = Mathf.CeilToInt(totalGrillCount / 3f);
                    int totalAdsGrill = Mathf.Min(totalRow * 3 - totalGrillCount, Random.Range(0, GameManagerLucNN.ins.maxAdsGrillInGame + 1));

                    while (totalAdsGrill > 0)
                    {
                        int randomIndex = Random.Range(0, _grillDatas.Count);
                        if (_grillDatas[randomIndex].mechanicData.mechanicType != MechanicType.Normal)
                        {
                            continue;
                        }

                        _grillDatas[randomIndex].mechanicData.mechanicType = MechanicType.AdsGrill;
                        _grillDatas[randomIndex].mechanicData.requirement  = 0;
                        _grillDatas[randomIndex].listItems.Clear();
                        totalAdsGrill--;
                    }

                    for (int i = 0; i < totalRow; i++)
                    {
                        List<GrillData> rowGrillDatas = new List<GrillData>();
                        for (int j = 0; j < 3; j++)
                        {
                            int grillIndex = i * 3 + j;
                            if (grillIndex < totalGrillCount)
                            {
                                rowGrillDatas.Add(_grillDatas[grillIndex]);
                                _grillDatas[grillIndex].position = new Vector2Int(j, i);
                            }
                        }

                        levelData.grillRows.Add(new GrillRowColumn
                        {
                            rcId      = i,
                            listGrill = rowGrillDatas,
                            mechanicData = new MechanicData()
                            {
                                mechanicType = MechanicType.Normal,
                                requirement  = 0
                            }
                        });
                    }
                }
            }

            return totalGrillCount;
        }

        private List<int> BuildLevelRequirement(GenerationConfig config, LevelData levelData, int totalGrillCount)
        {
            int       totalRequirementCount = Random.Range(config.minRequire, config.maxRequire);
            int       totalObjectType       = Random.Range(config.minObjectTypeByGrill, config.maxObjectTypeByGrill) + totalGrillCount;
            List<int> orderList             = new List<int>();
            for (int i = 1; i <= totalObjectType; i++)
            {
                orderList.Add(i);
            }

            for (int i = totalObjectType + 1; i <= totalRequirementCount; i++)
            {
                orderList.Add(Random.Range(1, totalObjectType + 1));
            }

            for (int i = 0; i < orderList.Count - 1; i++)
            {
                var randomNextIndex = Random.Range(i, orderList.Count);
                (orderList[i], orderList[randomNextIndex]) = (orderList[randomNextIndex], orderList[i]);
            }

            levelData.requirementList = new SlotList()
            {
                showedSlots = GameManagerLucNN.ins.defaultShowedRequirementSlotCount,
                listSlots   = new List<SlotData>(),
                mechanicData = new MechanicData()
                {
                    mechanicType = MechanicType.Normal,
                    requirement  = 0
                }
            };

            for (int i = 0; i < orderList.Count; i++)
            {
                levelData.requirementList.listSlots.Add(new SlotData
                {
                    slotId      = i,
                    matchItemId = orderList[i],
                    mechanicData = new MechanicData()
                    {
                        mechanicType = MechanicType.Normal,
                        requirement  = 0
                    }
                });
            }

            levelData.waitingList = new SlotList()
            {
                showedSlots = GameManagerLucNN.ins.defaultShowedSlotCount,
                listSlots   = new List<SlotData>(),
                mechanicData = new MechanicData()
                {
                    mechanicType = MechanicType.Normal,
                    requirement  = 0
                }
            };
            for (int i = 0; i < GameManagerLucNN.ins.defaultShowedSlotCount; i++)
            {
                levelData.waitingList.listSlots.Add(new SlotData
                {
                    slotId      = i,
                    matchItemId = -1,
                    mechanicData = new MechanicData()
                    {
                        mechanicType = MechanicType.Normal,
                        requirement  = 0
                    }
                });
            }

            return orderList;
        }

        private (Dictionary<int, List<GrillData>>, int) BuildLevelMapWaitingDish(GenerationConfig config, LevelData levelData, List<int> orderList)
        {
            int totalObject        = orderList.Count * 3;
            int emptyObject        = Mathf.CeilToInt((3 / (Random.Range(GenerationConstants.minEmptyRandRatio, GenerationConstants.maxEmptyRandRatio)) - 1) * totalObject);
            int totalSlot          = totalObject + emptyObject;
            var listGrillContainer = levelData.grillRows != null && levelData.grillRows.Count > 0 ? levelData.grillRows : levelData.grillColumns;

            int fixedSlots       = 0;
            int normalGrillCount = 0;

            foreach (var container in listGrillContainer)
            {
                if (container.mechanicData.mechanicType == MechanicType.DropGrill)
                {
                    foreach (var _ in container.listGrill)
                    {
                        fixedSlots += 3;
                    }
                }
                else
                {
                    foreach (var grill in container.listGrill)
                    {
                        if (grill.mechanicData.mechanicType == MechanicType.Conveyor)
                        {
                            // Skip
                        }
                        else if (grill.mechanicData.mechanicType != MechanicType.AdsGrill)
                        {
                            normalGrillCount++;
                        }
                    }
                }
            }

            int remainingSlotsForNormal    = totalSlot - fixedSlots;
            int averageLayerPerNormalGrill = (normalGrillCount > 0) ? (remainingSlotsForNormal / 3 / normalGrillCount) : 1;
            averageLayerPerNormalGrill = Mathf.Max(1, averageLayerPerNormalGrill);

            Dictionary<int, List<GrillData>> dictGrillLayer = new Dictionary<int, List<GrillData>>();

            foreach (var container in listGrillContainer)
            {
                if (container.mechanicData.mechanicType == MechanicType.DropGrill)
                {
                    foreach (var grill in container.listGrill)
                    {
                        if (dictGrillLayer.TryGetValue(0, out var listGrill)) listGrill.Add(grill);
                        else dictGrillLayer.Add(0, new List<GrillData>() { grill });
                    }

                    continue;
                }

                foreach (var grill in container.listGrill)
                {
                    if (grill.mechanicData.mechanicType == MechanicType.Conveyor)
                    {
                        int randomConveyorLayer = Random.Range(config.grillConfig.specialGrillConfig.minBonus + 3, config.grillConfig.specialGrillConfig.maxBonus + 3);
                        for (int i = 0; i < randomConveyorLayer; i++)
                        {
                            if (dictGrillLayer.TryGetValue(0, out var listGrill)) listGrill.Add(grill);
                            else dictGrillLayer.Add(0, new List<GrillData>() { grill });
                        }
                    }
                    else if (grill.mechanicData.mechanicType != MechanicType.AdsGrill)
                    {
                        int layer = Random.Range(averageLayerPerNormalGrill - 1, averageLayerPerNormalGrill + 1);
                        layer = Mathf.Max(1, layer);

                        for (int i = 0; i < layer; i++)
                        {
                            if (dictGrillLayer.TryGetValue(i, out var listGrill)) listGrill.Add(grill);
                            else dictGrillLayer.Add(i, new List<GrillData>() { grill });
                        }
                    }
                }
            }

            return (dictGrillLayer, emptyObject);
        }

        private void BuildAssignObjectToLayer(GenerationConfig config, Dictionary<int, List<GrillData>> layeredGrills, List<int> orderedList, int emptyObject, LevelData levelData)
        {
            PhaseStatisticsList.Clear();
            List<int> objectList = ShuffleObjectList(config, orderedList, emptyObject, layeredGrills);

            int index = 0;

            foreach (var kvp in layeredGrills)
            {
                var grillDatas = kvp.Value;
                foreach (var grillData in grillDatas)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        if (index >= objectList.Count)
                        {
                            break;
                        }

                        grillData.listItems.Add(new ItemData()
                        {
                            itemId = objectList[index++],
                            mechanicData = new MechanicData()
                            {
                                mechanicType = MechanicType.Normal,
                                requirement  = 0
                            }
                        });
                    }
                }
            }

            var listGrill = layeredGrills[0];

            List<GrillData> overflowCandidates = new List<GrillData>();
            HashSet<int>    restrictedGrillIds = new HashSet<int>();

            var containers = levelData.grillRows != null && levelData.grillRows.Count > 0 ? levelData.grillRows : levelData.grillColumns;
            if (containers != null)
            {
                foreach (var container in containers)
                {
                    if (container.mechanicData.mechanicType == MechanicType.DropGrill)
                    {
                        foreach (var g in container.listGrill)
                        {
                            restrictedGrillIds.Add(g.grillId);
                        }
                    }
                }
            }

            foreach (var g in listGrill)
            {
                if (!restrictedGrillIds.Contains(g.grillId))
                {
                    overflowCandidates.Add(g);
                }
            }

            if (overflowCandidates.Count == 0 && listGrill.Count > 0)
            {
                overflowCandidates = listGrill;
            }

            if (overflowCandidates.Count > 0)
            {
                for (int i = index; i < objectList.Count; i++)
                {
                    var rand = Random.Range(0, overflowCandidates.Count);
                    overflowCandidates[rand].listItems.Add(new ItemData()
                    {
                        itemId = objectList[i],
                        mechanicData = new MechanicData()
                        {
                            mechanicType = MechanicType.Normal,
                            requirement  = 0
                        }
                    });
                }
            }

            foreach (var grill in listGrill)
            {
                while (grill.listItems.Count % 3 == 0)
                {
                    grill.listItems.Add(new ItemData()
                    {
                        itemId = -1,
                        mechanicData = new MechanicData()
                        {
                            mechanicType = MechanicType.Normal,
                            requirement  = 0
                        }
                    });
                }
            }
        }


        private List<int> ShuffleObjectList(GenerationConfig config, List<int> orderList, int emptyObject, Dictionary<int, List<GrillData>> dictGrillLayer)
        {
            int totalRealItems = orderList.Count * 3;
            int totalSlots     = totalRealItems + emptyObject;

            int realMaxLayer = 0;
            foreach (var key in dictGrillLayer.Keys)
            {
                if (key > realMaxLayer)
                {
                    realMaxLayer = key;
                }
            }

            PhaseData phase1Data = config.phase1;
            int accumulatedMatch3Count = Mathf.FloorToInt(orderList.Count * phase1Data.accumulatedMatch3);
            int phase1ObjectCount = 0;
            if (phase1Data.satisfiedRequirement > 0)
            {
                phase1ObjectCount = Mathf.FloorToInt((3f * accumulatedMatch3Count) / phase1Data.satisfiedRequirement);
            }
            
            float phase1Ratio      = totalRealItems > 0 ? (float)phase1ObjectCount / totalRealItems : 0f;
            int   phase1EmptySlots = Mathf.FloorToInt(emptyObject * phase1Ratio);
            var   quotaPhase1      = phase1ObjectCount + phase1EmptySlots;

            int quotaPhase5 = 0;
            int phase1LimitLayer = Mathf.Min(config.maxLayerInPhase1, realMaxLayer);
            if (realMaxLayer >= phase1LimitLayer)
            {
                if (dictGrillLayer.TryGetValue(realMaxLayer, out var grills))
                {
                    quotaPhase5 = grills.Count * 3;
                }
            }

            int usedSlots = quotaPhase1 + quotaPhase5;
            int remainingSlots = Mathf.Max(0, totalSlots - usedSlots);
            int quotaPhase2 = remainingSlots / 3;
            int quotaPhase3 = remainingSlots / 3;
            int quotaPhase4 = remainingSlots - (quotaPhase2 + quotaPhase3);

            int[] quotaPhases = new int[5];
            quotaPhases[0] = quotaPhase1;
            quotaPhases[1] = quotaPhase2;
            quotaPhases[2] = quotaPhase3;
            quotaPhases[3] = quotaPhase4;
            quotaPhases[4] = quotaPhase5;

            var phases = new (int quota, PhaseData data, int originalIndex)[]
            {
                (quotaPhases[0], config.phase1, 1),
                (quotaPhases[1], config.phase2, 2),
                (quotaPhases[2], config.phase3, 3),
                (quotaPhases[3], config.phase4, 4),
                (quotaPhases[4], config.phase5, 5)
            };

            List<int>  resultList        = new List<int>(totalSlots);
            Queue<int> debtItems         = new Queue<int>();
            int        currentOrderIndex = 0;
            int        currentEmptyCount = 0;
            List<int>  accumulatedItems  = new List<int>();
            int        actualPhaseIndex  = 0;

            for (int i = 0; i < phases.Length; i++)
            {
                int       quota = phases[i].quota;
                PhaseData data  = phases[i].data;
                int       originalIndex = phases[i].originalIndex;
                
                if (quota <= 0)
                {
                    continue;
                }
                
                actualPhaseIndex++;

                List<int> currentPhaseItems = new List<int>();

                float ratio = (float)quota / totalSlots;
                int targetEmpty = (i == phases.Length - 1)
                    ? (emptyObject - currentEmptyCount)
                    : Mathf.FloorToInt(emptyObject * ratio);

                int actualEmpty = Mathf.Min(targetEmpty, emptyObject - currentEmptyCount);
                currentEmptyCount += actualEmpty;

                int availableForItem = quota - actualEmpty;

                while (debtItems.Count > 0 && currentPhaseItems.Count < availableForItem)
                {
                    currentPhaseItems.Add(debtItems.Dequeue());
                }

                int maxAllowedIndex = Mathf.FloorToInt(orderList.Count * data.accumulatedMatch3);
                maxAllowedIndex = Mathf.Clamp(maxAllowedIndex, 0, orderList.Count - 1);

                while (currentPhaseItems.Count + 3 <= availableForItem && currentOrderIndex <= maxAllowedIndex)
                {
                    int itemId = orderList[currentOrderIndex];
                    currentPhaseItems.Add(itemId);
                    currentPhaseItems.Add(itemId);
                    currentPhaseItems.Add(itemId);
                    currentOrderIndex++;
                }

                while (currentPhaseItems.Count < availableForItem && currentOrderIndex < orderList.Count)
                {
                    int itemId      = orderList[currentOrderIndex];
                    int partsToTake = Random.Range(1, 3);
                    partsToTake = Mathf.Min(partsToTake, availableForItem - currentPhaseItems.Count);

                    for (int k = 0; k < partsToTake; k++)
                    {
                        currentPhaseItems.Add(itemId);
                    }

                    int partsRemaining = 3 - partsToTake;
                    for (int k = 0; k < partsRemaining; k++)
                    {
                        debtItems.Enqueue(itemId);
                    }

                    currentOrderIndex++;
                }

                for (int e = 0; e < actualEmpty; e++)
                {
                    currentPhaseItems.Add(-1);
                }

                while (currentPhaseItems.Count < quota)
                {
                    if (debtItems.Count > 0)
                    {
                        currentPhaseItems.Add(debtItems.Dequeue());
                    }
                    else
                    {
                        currentPhaseItems.Add(-1);
                    }
                }

                ShuffleList(currentPhaseItems);
                
                accumulatedItems.AddRange(currentPhaseItems);
                int match3Count = CountMatch3(accumulatedItems);
                int objectCount = currentPhaseItems.Count(item => item != -1);
                
                PhaseStatisticsList.Add(new PhaseStatistics
                {
                    phaseIndex = actualPhaseIndex,
                    originalPhaseIndex = originalIndex,
                    totalObjects = objectCount,
                    emptySlots = actualEmpty,
                    match3Count = match3Count,
                    quota = quota
                });
                
                resultList.AddRange(currentPhaseItems);
            }

            while (debtItems.Count > 0)
            {
                resultList.Add(debtItems.Dequeue());
            }

            while (currentOrderIndex < orderList.Count)
            {
                int id = orderList[currentOrderIndex++];
                resultList.Add(id);
                resultList.Add(id);
                resultList.Add(id);
            }

            while (resultList.Count < totalSlots)
            {
                resultList.Add(-1);
            }

            FixPreMatches(resultList);

            return resultList;
        }

        private void ShuffleList(List<int> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                int randomIndex = Random.Range(i, list.Count);
                (list[i], list[randomIndex]) = (list[randomIndex], list[i]);
            }
        }

        private int CountMatch3(List<int> items)
        {
            Dictionary<int, int> itemCounts = new Dictionary<int, int>();
            
            foreach (int itemId in items)
            {
                if (itemId != -1)
                {
                    if (!itemCounts.TryAdd(itemId, 1))
                    {
                        itemCounts[itemId]++;
                    }
                }
            }
            
            int match3Count = 0;
            foreach (var count in itemCounts.Values)
            {
                match3Count += count / 3;
            }
            
            return match3Count;
        }

        private void FixPreMatches(List<int> resultList)
        {
            int totalSlots  = resultList.Count;
            int totalGroups = Mathf.CeilToInt(totalSlots / 3f);

            for (int groupIndex = 0; groupIndex < totalGroups; groupIndex++)
            {
                int start = groupIndex * 3;
                if (start + 2 >= totalSlots)
                {
                    break;
                }

                int a = resultList[start];
                int b = resultList[start + 1];
                int c = resultList[start + 2];

                if (a == -1 || !(a == b && b == c))
                {
                    continue;
                }

                int originalValue = c;

                for (int j = start + 3; j < totalSlots; j++)
                {
                    int swapValue = resultList[j];
                    if (swapValue == originalValue || swapValue == -1)
                    {
                        continue;
                    }

                    int otherGroupIndex = j / 3;
                    int otherStart      = otherGroupIndex * 3;
                    int otherEnd        = Mathf.Min(otherStart + 3, totalSlots);

                    int oldGroupValue = resultList[j];
                    resultList[start + 2] = swapValue;
                    resultList[j]         = originalValue;

                    bool groupValid = true;
                    int  na         = resultList[start];
                    int  nb         = resultList[start + 1];
                    int  nc         = resultList[start + 2];
                    if (na == nb && nb == nc)
                    {
                        groupValid = false;
                    }

                    if (groupValid && otherEnd - otherStart == 3)
                    {
                        int oa = resultList[otherStart];
                        int ob = resultList[otherStart + 1];
                        int oc = resultList[otherStart + 2];
                        if (oa == ob && ob == oc)
                        {
                            groupValid = false;
                        }
                    }

                    if (groupValid)
                    {
                        break;
                    }

                    resultList[start + 2] = originalValue;
                    resultList[j]         = oldGroupValue;
                }
            }
        }

        private MechanicType GetRandomGrillRowColum()
        {
            if (_currentMechanicCount >= _mechanicInLevel)
            {
                return MechanicType.Normal;
            }
            
            var availableGrillRowMechanics = _rowMechanics.Where(x => _availableMechanicTypes.Contains(x)).ToList();
            if (availableGrillRowMechanics.Count == 0)
            {
                return MechanicType.Normal;
            }
            int rand = Random.Range(0, availableGrillRowMechanics.Count);
            return availableGrillRowMechanics[rand];
        }

        private bool IsUseConveyor()
        {
            if (_currentMechanicCount >= _mechanicInLevel)
            {
                return false;
            }
            
            if (!_availableMechanicTypes.Contains(MechanicType.Conveyor)) return false;
            if (_isForceSpecificMechanic) return true;
            return Random.Range(0, 10) < 3;
        }

        private void BuildLevelMechanic(GenerationConfig config, LevelData levelData, List<int> orderList)
        {
            HashSet<MechanicType> mechanicTypes       = new HashSet<MechanicType>();
            var                   listGrillContainers = levelData.grillRows != null && levelData.grillRows.Count > 0 ? levelData.grillRows : levelData.grillColumns;
            foreach (var container in listGrillContainers)
            {
                if (container.mechanicData.mechanicType != MechanicType.Normal)
                {
                    mechanicTypes.Add(container.mechanicData.mechanicType);
                }
            }

            var listGrill = listGrillContainers.Select(container => container.listGrill).SelectMany(grill => grill).ToList();
            foreach (var grill in listGrill)
            {
                if (grill.mechanicData.mechanicType != MechanicType.Normal && grill.mechanicData.mechanicType != MechanicType.AdsGrill)
                {
                    mechanicTypes.Add(grill.mechanicData.mechanicType);
                }
            }

            var availableMechanicTypes = new List<MechanicType>(_availableMechanicTypes);
            var isUnlockLevel          = _isForceSpecificMechanic;

            availableMechanicTypes.RemoveAll(mechanicType => mechanicTypes.Contains(mechanicType));

            if (!isUnlockLevel)
            {
                availableMechanicTypes.Remove(MechanicType.Conveyor);
                availableMechanicTypes.Remove(MechanicType.DropGrill);
                availableMechanicTypes.Remove(MechanicType.MoveGrill);
                
            }

            if (availableMechanicTypes.Count == 0) return;

            var mechanicsToApply = isUnlockLevel ? new List<MechanicType> { availableMechanicTypes[0] } : new List<MechanicType>(availableMechanicTypes);

            var availableGrillMechanics = _grillMechanics.Where(mechanic => mechanicsToApply.Contains(mechanic)).ToList();
            var availableItemMechanics  = _itemMechanics.Where(mechanic => mechanicsToApply.Contains(mechanic)).ToList();

            HashSet<MechanicType>                 appliedGrillMechanics = new HashSet<MechanicType>();
            Dictionary<GrillData, GrillRowColumn> grillToContainerMap   = new Dictionary<GrillData, GrillRowColumn>();
            foreach (var container in listGrillContainers)
            {
                foreach (var grill in container.listGrill)
                {
                    grillToContainerMap[grill] = container;
                }
            }

            List<GrillData> eligibleGrills = listGrill
                .Where(grill => grill.mechanicData.mechanicType == MechanicType.Normal
                                && grillToContainerMap[grill].mechanicData.mechanicType == MechanicType.Normal)
                .ToList();

            if (availableGrillMechanics.Contains(MechanicType.SingleGrill) && !appliedGrillMechanics.Contains(MechanicType.SingleGrill) && mechanicTypes.Count < _mechanicInLevel)
            {
                GrillData grillWithLeastItems = eligibleGrills
                    .OrderBy(grill => grill.listItems.Count)
                    .FirstOrDefault();

                if (grillWithLeastItems != null)
                {
                    grillWithLeastItems.mechanicData.mechanicType = MechanicType.SingleGrill;
                    appliedGrillMechanics.Add(MechanicType.SingleGrill);
                    mechanicTypes.Add(MechanicType.SingleGrill);
                }
            }

            foreach (var grill in eligibleGrills)
            {
                if (availableGrillMechanics.Count == 0) break;
                if (mechanicTypes.Count >= _mechanicInLevel) break;
                if (grill.mechanicData.mechanicType != MechanicType.Normal) continue;

                List<MechanicType> candidateMechanics = availableGrillMechanics
                    .Where(mechanic => !appliedGrillMechanics.Contains(mechanic))
                    .ToList();

                if (candidateMechanics.Count == 0) continue;

                var selectedMechanic = isUnlockLevel ? candidateMechanics[0] : candidateMechanics[Random.Range(0, candidateMechanics.Count)];

                grill.mechanicData.mechanicType = selectedMechanic;
                appliedGrillMechanics.Add(selectedMechanic);

                if (selectedMechanic == MechanicType.UnlockGrill)
                {
                    int firstItemId = orderList[0];
                    grill.mechanicData.requirement = 1000 + firstItemId;
                }

                mechanicTypes.Add(selectedMechanic);
            }

            List<GrillData> eligibleGrillsForItems = listGrill
                .Where(grill => grill.mechanicData.mechanicType == MechanicType.Normal)
                .ToList();

            foreach (var grill in eligibleGrillsForItems)
            {
                if (availableItemMechanics.Count == 0) break;
                if (mechanicTypes.Count >= _mechanicInLevel) break;

                for (int i = 0; i < grill.listItems.Count; i++)
                {
                    if (grill.listItems[i].mechanicData.mechanicType != MechanicType.Normal) continue;
                    if (mechanicTypes.Count >= _mechanicInLevel) break;

                    bool shouldApplyMechanic = Random.Range(0, 100) < 30;
                    if (!shouldApplyMechanic) continue;

                    var selectedMechanic = isUnlockLevel ? availableItemMechanics[0] : availableItemMechanics[Random.Range(0, availableItemMechanics.Count)];

                    if (selectedMechanic == MechanicType.HiddenItem && i < 3)
                    {
                        continue;
                    }

                    if (grill.listItems[i].itemId == -1)
                    {
                        continue;
                    }

                    grill.listItems[i].mechanicData.mechanicType = selectedMechanic;
                    mechanicTypes.Add(selectedMechanic);
                }
            }
        }

        private void EnsureFirstThreeGrillsHaveEmptySlots(LevelData levelData)
        {
            var listGrillContainers = levelData.grillRows != null && levelData.grillRows.Count > 0 ? levelData.grillRows : levelData.grillColumns;
            if (listGrillContainers == null) return;

            List<GrillData> allGrills = new List<GrillData>();
            foreach (var container in listGrillContainers)
            {
                if (container.listGrill != null)
                {
                    allGrills.AddRange(container.listGrill);
                }
            }

            if (allGrills.Count < 3) return;

            List<GrillData> firstThreeGrills = allGrills.Take(3).ToList();
            const int requiredEmptySlots = 2;
            const int itemsPerLayer = 3;

            int currentEmptySlots = 0;
            foreach (var grill in firstThreeGrills)
            {
                if (grill.listItems == null) continue;
                for (int i = 0; i < Mathf.Min(itemsPerLayer, grill.listItems.Count); i++)
                {
                    if (grill.listItems[i].itemId == -1)
                    {
                        currentEmptySlots++;
                    }
                }
            }

            if (currentEmptySlots >= requiredEmptySlots) return;

            int neededEmptySlots = requiredEmptySlots - currentEmptySlots;
            List<GrillData> targetGrills = allGrills.Skip(3).Where(g => g.listItems != null && g.listItems.Count > 0).ToList();

            if (targetGrills.Count == 0) return;

            foreach (var grill in firstThreeGrills)
            {
                if (neededEmptySlots <= 0) break;
                if (grill.listItems == null || grill.listItems.Count < itemsPerLayer) continue;

                for (int i = 0; i < itemsPerLayer && neededEmptySlots > 0; i++)
                {
                    if (grill.listItems[i].itemId == -1) continue;

                    int targetGrillIndex = Random.Range(0, targetGrills.Count);
                    var targetGrill = targetGrills[targetGrillIndex];

                    if (targetGrill.listItems == null)
                    {
                        targetGrill.listItems = new List<ItemData>();
                    }

                    int targetIndex = targetGrill.listItems.Count;
                    targetGrill.listItems.Add(grill.listItems[i]);
                    grill.listItems[i] = new ItemData()
                    {
                        itemId = -1,
                        mechanicData = new MechanicData()
                        {
                            mechanicType = MechanicType.Normal,
                            requirement = 0
                        }
                    };

                    neededEmptySlots--;
                }
            }
        }

        private void CleanupEmptyLayers(LevelData levelData)
        {
            var listGrillContainers = levelData.grillRows != null && levelData.grillRows.Count > 0 ? levelData.grillRows : levelData.grillColumns;
            if (listGrillContainers == null) return;

            foreach (var container in listGrillContainers)
            {
                if (container.listGrill == null) continue;

                foreach (var grill in container.listGrill)
                {
                    if (grill.listItems == null || grill.listItems.Count == 0) continue;

                    int itemsPerLayer = MechanicLayerHelper.GetMaxItemsPerLayer(grill.mechanicData?.mechanicType ?? MechanicType.Normal);
                    if (itemsPerLayer <= 0) continue;

                    bool hasRemoved;
                    do
                    {
                        hasRemoved = false;
                        int currentItemCount = grill.listItems.Count;
                        if (currentItemCount == 0) break;

                        int totalLayers = Mathf.CeilToInt(currentItemCount / (float)itemsPerLayer);
                        if (totalLayers == 0) break;

                        for (int layerIndex = totalLayers - 1; layerIndex >= 0; layerIndex--)
                        {
                            int layerStart = layerIndex * itemsPerLayer;
                            int layerEnd = Mathf.Min(layerStart + itemsPerLayer, currentItemCount);

                            bool isLayerAllEmpty = true;
                            for (int i = layerStart; i < layerEnd; i++)
                            {
                                if (i >= grill.listItems.Count) break;
                                if (grill.listItems[i] != null && grill.listItems[i].itemId != -1)
                                {
                                    isLayerAllEmpty = false;
                                    break;
                                }
                            }

                            if (isLayerAllEmpty)
                            {
                                for (int i = layerEnd - 1; i >= layerStart; i--)
                                {
                                    if (i < grill.listItems.Count)
                                    {
                                        grill.listItems.RemoveAt(i);
                                        hasRemoved = true;
                                    }
                                }
                            }
                        }
                    } while (hasRemoved);
                }
            }
        }
        
        private List<MechanicType> _rowMechanics   = new List<MechanicType>() { MechanicType.Normal, MechanicType.DropGrill, MechanicType.MoveGrill };
        private List<MechanicType> _grillMechanics = new List<MechanicType>() { MechanicType.Normal, MechanicType.CountdownGrill, MechanicType.AutoGrill, MechanicType.SingleGrill, MechanicType.WoodenTray, MechanicType.UnlockGrill };
        private List<MechanicType> _itemMechanics  = new List<MechanicType>() { MechanicType.Normal, MechanicType.HiddenItem, MechanicType.Frozen, MechanicType.Pestle };
    }
}