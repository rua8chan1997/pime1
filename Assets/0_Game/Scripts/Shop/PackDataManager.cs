using System;
using Game.Gameplay.Booster;

namespace Game.Shop
{
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    public static class PackDataManager
    {
        private static Dictionary<string, PackData> packDataCache = new Dictionary<string, PackData>();
        private static bool isInitialized;
        private static List<string> suggestShopPackIds = new List<string>();

        private static void Initialize()
        {
            if (isInitialized)
            {
                return;
            }

            LoadPackDataFromRemoteConfig();
            isInitialized = true;
        }

        public static void Reload()
        {
            packDataCache.Clear();
            isInitialized = false;
            Initialize();
        }

        private static void LoadPackDataFromRemoteConfig()
        {
     
        }

        public static PackData GetPackDataById(string idPack)
        {
            if (!isInitialized)
            {
                Initialize();
            }

            return packDataCache.GetValueOrDefault(idPack);
        }
        
        public static PackData GetPackDataByProductId(string productId)
        {
            if (!isInitialized)
            {
                Initialize();
            }
            
            return packDataCache.Values.FirstOrDefault(x => x.productId == productId);
        }

        public static List<PackData> GetAllPackData()
        {
            if (!isInitialized)
            {
                Initialize();
            }

            return new List<PackData>(packDataCache.Values);
        }

        public static bool HasPackData(string idPack)
        {
            if (!isInitialized)
            {
                Initialize();
            }

            return packDataCache.ContainsKey(idPack);
        }

        public static List<string> GetSuggestShopPackIds(int amount, float purchaseAmount)
        {
            suggestShopPackIds ??= new List<string>();
            suggestShopPackIds.Clear();
            
            var tmp = packDataCache
                .Where(x => x.Value.productId.Contains("bundle") && !x.Value.productId.Contains("ads"))
                .OrderBy(x => Mathf.Abs(purchaseAmount - x.Value.defaultPrice))
                .Take(amount);

            foreach (var pack in tmp)
            {
                suggestShopPackIds.Add(pack.Key);
            }
            
            return suggestShopPackIds;
        }

        public static int GetCoinValueOfPack(PackData data)
        {
            if (data == null || data.rewards == null) return 0;
            int result = 0;
            foreach (var reward in data.rewards)
            {
                switch (reward.Key)
                {
                    case nameof(RewardType.Gold):
                        result += reward.Value;
                        break;

                    case nameof(RewardType.BoosterShovel):
                    case nameof(RewardType.BoosterShuffle):
                    case nameof(RewardType.BoosterFridge):
                    case nameof(RewardType.PreBoosterHammer):
                    case nameof(RewardType.PreBoosterMagicWand):

                        RewardType boosterType;
                        if (Enum.TryParse(reward.Key, out boosterType))
                        {
                            result += reward.Value * BoosterConfig.GetBoosterPrice(boosterType);
                        }
                        break;
                }
            }
            return result;
        }

        public static bool IsBestValuePack(PackData packData)
        {
            int valuePack = GetCoinValueOfPack(packData);
            int maxValuePack = 0;
            for (int i = 0; i < packDataCache.Count; i++)
            {
                var value = GetCoinValueOfPack(packDataCache.ElementAt(i).Value);
                if (value > maxValuePack)
                    maxValuePack = value;
            }
            
            return maxValuePack == valuePack;
        }
    } 
}