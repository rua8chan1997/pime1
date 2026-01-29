using System.Collections.Generic;

namespace Game.Shop
{
    using System;
    using UnityEngine;

    public static class PackDataDecoder
    {
        public static List<PackData> Decode(string encodedString)
        {
            var packDataList = new List<PackData>();

            if (string.IsNullOrEmpty(encodedString))
            {
                return packDataList;
            }

            var entries = encodedString.Split('|');

            foreach (var entry in entries)
            {
                if (string.IsNullOrEmpty(entry))
                {
                    continue;
                }

                try
                {
                    var packData = DecodeSingle(entry);
                    if (packData != null)
                    {
                        packDataList.Add(packData);
                    }
                }
                catch (Exception e)
                {
                    Debug.Log(e);
                }
            }

            return packDataList;
        }

        private static PackData DecodeSingle(string entry)
        {
            var parts = entry.Split(':');
            if (parts.Length != 3)
            {
                return null;
            }
            
            var headerPart = parts[0].Split('/');
            var idPack     = headerPart[0];
            var productId   = headerPart[1];
            var priceString = parts[1];
            float price = float.Parse(priceString);
            var dataString = parts[2];
            
            var dataParts = dataString.Split(',');
            if (dataParts.Length <= 0)
            {
                return null;
            }

            var packData = new PackData()
            {
                idPack = idPack,
                productId = productId,
                defaultPrice = price
            };

            foreach (var dataPart in dataParts)
            {
                var rewardParts = dataPart.Split('_');
                if (rewardParts.Length != 2)
                {
                    continue;
                }

                var rewardId = ((RewardType)int.Parse(rewardParts[0])).ToString();
                if (int.TryParse(rewardParts[1], out var amount))
                {
                    if (rewardId.Equals("Gold") && amount > 5000)
                    {
                        packData.rewards["GoldBundle"] = amount;
                    }
                    else
                    {
                        packData.rewards[rewardId] = amount;
                    }
                }
            }

            return packData;
        }
    }
}