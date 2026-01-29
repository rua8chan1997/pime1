namespace Game.Shop
{
    using System.Collections.Generic;
    using System.Linq;
    using Falcon.Modules.UI.Reward.Runtime;
    using TMPro;
    using UnityEngine;
    using System.Text;
    public class BaseBundlePack : ABaseShopPack
    {
        [SerializeField] private GameObject      _boosterRewardPrefab;
        [SerializeField] private TextMeshProUGUI _unlimitedLives;
        [SerializeField] private Transform       _boosterRewardParent;
        [SerializeField] private float           _rewardLocalScale = 1;

        private const string GoldKey       = nameof(RewardType.Gold);
        private const string LivesKey      = nameof(RewardType.unlimited_live);
        private const string BoosterPrefix = "Booster";

        private List<GameObject> _boosterRewards = new List<GameObject>();

        protected override void UpdateRewardUI()
        {
            foreach (var booster in _boosterRewards)
            {
                booster.transform.SetParent(null);
                if (booster.gameObject.activeSelf)
                {
                    GameManagerLucNN.ins.Return(booster);
                }
            }

            if (_packData == null) return;

            if (_packData.rewards.TryGetValue(GoldKey, out var reward) || _packData.rewards.TryGetValue($"{GoldKey}Bundle", out reward))
            {
                _rewardText.text = reward >= 10000? reward.ToSpaceSeparated(): reward.ToString();
            }

            if (_packData.rewards.TryGetValue(LivesKey, out reward))
            {
                _unlimitedLives.text = UIReward.FormatDurationFromMilliseconds(reward);
            }

            var listBoosterRewards = _packData.rewards.Where(x => IsBoosterReward(x.Key)).ToList();

            if (listBoosterRewards != null && listBoosterRewards.Count > 0)
            {
                foreach (var boosterReward in listBoosterRewards)
                {
                    var go = GameManagerLucNN.ins.Rent(_boosterRewardPrefab, _boosterRewardParent);
                    go.transform.localScale = Vector3.one * _rewardLocalScale;
                    go.GetComponent<RewardItem>().SetUp(boosterReward.Key, boosterReward.Value);
                    _boosterRewards.Add(go);
                }
            }
        }

        private bool IsBoosterReward(string rewardType)
        {
            bool check = rewardType.Contains(BoosterPrefix);
            return check;
        }
    }

    public static class NumberFormatExtensions
    {
        public static string ToSpaceSeparated(this int value)
        {
            return ToSpaceSeparated((long)value);
        }

        public static string ToSpaceSeparated(this long value)
        {
            bool negative = value < 0;
            if (negative) value = -value;

            string s = value.ToString();
            int len = s.Length;

            if (len <= 3)
                return negative ? "-" + s : s;

            var sb = new StringBuilder(len + len / 3);

            int firstGroupLen = len % 3;
            if (firstGroupLen == 0) firstGroupLen = 3;

            int index = 0;

            // group đầu
            sb.Append(s, 0, firstGroupLen);
            index += firstGroupLen;

            // các group sau
            while (index < len)
            {
                sb.Append(' ');
                sb.Append(s, index, 3);
                index += 3;
            }

            if (negative)
                sb.Insert(0, '-');

            return sb.ToString();
        }
    }

}