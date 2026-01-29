using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Shop
{
    public class GoldPack: ABaseShopPack
    {
        [SerializeField] private Image coinImage;
        [SerializeField] private TextMeshProUGUI extraTmp;
        
        private const string GoldKey = nameof(RewardType.Gold);
        private const string MinGoldPackId = "Coin_1_99";
        
        protected override void UpdateRewardUI()
        {
            if (_packData == null) return;

            if (_packData.rewards.Count > 0)
            {
                var rewardValue = _packData.rewards.ElementAt(0).Value;
                _rewardText.text = rewardValue >= 10000? rewardValue.ToSpaceSeparated(): rewardValue.ToString();
            }

            if (coinImage != null)
            {
                coinImage.sprite = ShopSO.GetSpriteByPackId(_packData.productId);
                coinImage.SetNativeSize();
            }

            if (extraTmp != null)
            {
                if (PackDataManager.HasPackData(MinGoldPackId))
                {
                    var minPackData = PackDataManager.GetPackDataById(MinGoldPackId);
                    var minCoinValue = minPackData.rewards.ElementAt(0).Value;
                    var minCoinPrice = minPackData.defaultPrice;
                    
                    var currentCoinValue = _packData.rewards.ElementAt(0).Value;
                    var currentCoinPrice = _packData.defaultPrice;
                    
                    float minValuePerPrice = (float)minCoinValue / minCoinPrice;
                    float currentValuePerPrice = (float)currentCoinValue / currentCoinPrice;

                    float extraPercent = (currentValuePerPrice / minValuePerPrice - 1f) * 100f;
                    
                    int extraRounded = Mathf.RoundToInt(extraPercent);
                    
                    extraRounded = Mathf.RoundToInt(extraRounded / 5f) * 5;

                    if (extraRounded > 0)
                    {
                        extraTmp.text = $"+{extraRounded}% extra";
                        extraTmp.gameObject.SetActive(true);
                    }
                    else
                    {
                        extraTmp.gameObject.SetActive(false);
                    }

                }
                else
                {
                    extraTmp.gameObject.SetActive(false);
                }
            }
        }
    }
}