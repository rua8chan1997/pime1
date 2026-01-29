namespace Game.Shop
{
    using Game.Gameplay.Utilities;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class RewardItem : MonoBehaviour
    {
        [SerializeField] private Image           _icon;
        [SerializeField] private TextMeshProUGUI _amountText;

        public void SetUp(string rewardName, int amount)
        {
            _icon.sprite = AssetLoadingManager.GetIconSprite(rewardName);
            _amountText.text = $"x{amount}";
        }
    }
}