namespace Game.Manager
{
    using System.Collections.Generic;
    using System.Linq;
    using Falcon.Helpers.EventBus;
    using Game.Events;
    using Game.Gameplay.Item;
    
    public class GameAlgorithm
    {
        private readonly LogicBoardManager _logicManager;
        private readonly Dictionary<int, List<ABaseItemController>> _matchingItems;

        public GameAlgorithm(LogicBoardManager logicManager)
        {
            _logicManager = logicManager;
            _matchingItems = new Dictionary<int, List<ABaseItemController>>();
        }

        public List<ABaseItemController> GetMatchItemsOnBoardToHint()
        {
            foreach (var matching in _matchingItems)
            {
                matching.Value.Clear();
            }

            var listRequirement = _logicManager.RequirementSlotsInstance.CurrentSlots.Select(x => x.RequirementSlotData.itemId).ToList();
            
            foreach (var container in _logicManager.GrillsContainers)
            {
                foreach (var grill in container.ListGrill)
                {
                    foreach (var item in grill.Items)
                    {
                        if (item is null) continue;
                        if (!item.ItemViewInstance.gameObject.activeSelf) continue;
                        if (_matchingItems.TryGetValue(item.ItemId, out var list))
                        {
                            list.Add(item);

                            if (list.Count == 3 && listRequirement.Contains(item.ItemId))
                            {
                                return list;
                            }
                        }
                        else
                        {
                            _matchingItems[item.ItemId] = new List<ABaseItemController> { item };
                        }
                    }
                }
            }

            foreach (var container in _logicManager.GrillsContainers)
            {
                foreach (var grill in container.ListGrill)
                {
                    if (grill.FirstLayerItems is null) continue;
                    foreach (var item in grill.FirstLayerItems)
                    {
                        if (item is null) continue;
                        if (!item.ItemViewInstance.gameObject.activeSelf) continue;
                        if (_matchingItems.TryGetValue(item.ItemId, out var list))
                        {
                            list.Add(item);

                            if (list.Count == 3)
                            {
                                return list;
                            }
                        }
                        else
                        {
                            _matchingItems[item.ItemId] = new List<ABaseItemController> { item };
                        }
                    }
                }
            }

            foreach (var container in _logicManager.GrillsContainers)
            {
                foreach (var grill in container.ListGrill)
                {
                    if (grill.FirstLayerItems is null) continue;
                    
                    var itemsByLayers = grill.GetItemByLayers();
                    var layeredLayers = itemsByLayers.Where(kv => kv.Key > 0).OrderBy(kv => kv.Key).ToList();
                    if (layeredLayers.Count < 2) continue;
                    
                    var secondLayerItems = layeredLayers[1].Value;
                    if (secondLayerItems is null) continue;
                    
                    foreach (var item in secondLayerItems)
                    {
                        if (item is null) continue;
                        if (!item.ItemViewInstance.gameObject.activeSelf) continue;
                        if (_matchingItems.TryGetValue(item.ItemId, out var list))
                        {
                            list.Add(item);

                            if (list.Count == 3)
                            {
                                return list;
                            }
                        }
                        else
                        {
                            _matchingItems[item.ItemId] = new List<ABaseItemController> { item };
                        }
                    }
                }
            }
            return null;
        }

        public bool CheckGrillBoardAvailable()
        {
            foreach (var grillBoard in _logicManager.GrillsContainers)
            {
                if (grillBoard.CheckAvailableGrills())
                {
                    return true;
                }
            }
            
            GameEvent<LoseGameSignal>.Emit(GameEventConst.LOSE_GAME, new LoseGameSignal() { loseReason = "OUT_OF_GRILL" });
            return false;
        }
    }
}