using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Gameplay.Booster
{
    using GrillBoard;
    using Item;
    using RequirementQueue;
    using Utilities;
    using Game.Manager;
    using Game.Manager.ItemStorage;
    using Game.Scripts.Level;
    
    public class ShuffleBooster : ABaseInGameBooster
    {
        private readonly List<ItemData> _cachedItemData = new List<ItemData>();
        private List<ItemData> _matchRequirementData = new List<ItemData>();
        private List<ItemData> _otherItemData = new List<ItemData>();
        private readonly Dictionary<string, int> _grillItemCounts = new Dictionary<string, int>();
        private readonly Dictionary<string, NotShuffleData> _grillItemNotShuffledCounts = new Dictionary<string, NotShuffleData>();

        private class  NotShuffleData
        {
            public int NotShuffleInLayer0 { get; set; }
            public int NotShuffleInLayer1 { get; set; }
            public int Total => NotShuffleInLayer0 + NotShuffleInLayer1;
        }
        
        protected override int BoosterIndex => 2;

        public ShuffleBooster(GameAlgorithm gameAlgorithm, LogicBoardManager logicManager) : base(gameAlgorithm
            , logicManager)
        {
        }

        public override void ApplyBooster()
        {
           
        }

        private bool CanAddToLayer(List<ItemData> layerItems, ItemData itemData)
        {
            if (itemData == null || itemData.itemId == -1) return true;

            int sameIdCount = layerItems.Count(item => item != null && item.itemId == itemData.itemId);
            return sameIdCount < 2;
        }

        private void AssignItemsToLayer(List<ItemData> sourceItems, List<ItemData> layer0Items, List<ItemData> layer1Items, 
            int maxLayer0, int maxLayer1, int totalNeeded, bool preferLayer0)
        {
            var shuffledSource = sourceItems.OrderBy(_ => Random.value).ToList();
            
            foreach (var itemData in shuffledSource)
            {
                if (layer0Items.Count + layer1Items.Count >= totalNeeded) break;

                if (itemData == null || itemData.itemId == -1)
                {
                    if (layer0Items.Count < maxLayer0)
                        layer0Items.Add(itemData);
                    else if (layer1Items.Count < maxLayer1)
                        layer1Items.Add(itemData);
                    continue;
                }

                bool added = false;

                if (preferLayer0)
                {
                    if (layer0Items.Count < maxLayer0 && CanAddToLayer(layer0Items, itemData))
                    {
                        layer0Items.Add(itemData);
                        added = true;
                    }
                    else if (layer1Items.Count < maxLayer1 && CanAddToLayer(layer1Items, itemData))
                    {
                        layer1Items.Add(itemData);
                        added = true;
                    }
                    else if (layer0Items.Count < maxLayer0)
                    {
                        layer0Items.Add(itemData);
                        added = true;
                    }
                    else if (layer1Items.Count < maxLayer1)
                    {
                        layer1Items.Add(itemData);
                        added = true;
                    }
                }
                else
                {
                    if (layer1Items.Count < maxLayer1 && CanAddToLayer(layer1Items, itemData))
                    {
                        layer1Items.Add(itemData);
                        added = true;
                    }
                    else if (layer0Items.Count < maxLayer0 && CanAddToLayer(layer0Items, itemData))
                    {
                        layer0Items.Add(itemData);
                        added = true;
                    }
                    else if (layer1Items.Count < maxLayer1)
                    {
                        layer1Items.Add(itemData);
                        added = true;
                    }
                    else if (layer0Items.Count < maxLayer0)
                    {
                        layer0Items.Add(itemData);
                        added = true;
                    }
                }

                if (added)
                {
                    sourceItems.Remove(itemData);
                }
            }
        }

        public override void ActiveBooster() { }

        public override void DeActiveBooster() { }

        public override void ReleaseBooster() { }
    }
}