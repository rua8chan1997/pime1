using System;

namespace Game.Shop
{
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class SizeBundlePack : BaseBundlePack
    {
        [SerializeField] private Image _coinHeapImage;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private GameObject _bestValueTag;
        // [SerializeField] private Sprite _normalCoinHeap;
        // [SerializeField] private Sprite _maxCoinHeap;

        protected override void UpdateRewardUI()
        {
            base.UpdateRewardUI();

            string packName = _packData.idPack.Replace('_', ' ');
            packName        = packName.Replace("Bundle", "");
            _titleText.text = packName;
            
            bool isBestValue = PackDataManager.IsBestValuePack(_packData);
            _bestValueTag.gameObject.SetActive(isBestValue);
            _coinHeapImage.sprite = ShopSO.GetSpriteByPackId(_packData.productId);
            _coinHeapImage.SetNativeSize();

        }
    }
}