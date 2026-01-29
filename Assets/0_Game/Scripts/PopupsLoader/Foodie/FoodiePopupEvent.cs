namespace Game.Popup
{
    using System;
    using System.Collections.Generic;
    using Game.Scripts.Level;
    using Game.Shop;

    public class LoadingPopupSignal
    {
        public static readonly string LoadingPopupKey = "foodie.loading_popup";

        public string     LoadingText           { get; }
        public bool       AutoEnd               { get; }
        public bool       ShowLoading           { get; }
        public Action     OnCoverAction         { get; }
        public Action     OnCoverCompleteAction { get; }
        public Action     OnBeforeCoverAction   { get; }
        public Func<bool> AutoHideCondition     { get; }

        public LoadingPopupSignal(string loadingText = "Loading", bool autoEnd = true, bool showLoading = true,
            Action onCoverAction = null, Action onCoverCompleteAction = null, Action onBeforeCoverAction = null,
            Func<bool> autoHideCondition = null)
        {
            LoadingText           = loadingText;
            AutoEnd               = autoEnd;
            ShowLoading           = showLoading;
            OnCoverAction         = onCoverAction;
            OnCoverCompleteAction = onCoverCompleteAction;
            OnBeforeCoverAction   = onBeforeCoverAction;
            AutoHideCondition     = autoHideCondition;
        }
    }

    public class WinGamePopupSignal
    {
        public static readonly string WinGamePopupKey = "foodie.win_game_popup";

        public LevelData LevelData { get; }
        public int       Coin      { get; }

        public WinGamePopupSignal(LevelData levelData, int coin)
        {
            LevelData = levelData;
            Coin      = coin;
        }
    }

    public class RetryPopupSignal
    {
        public static readonly string RetryPopupKey = "foodie.retry_popup";

        public int Level { get; }

        public RetryPopupSignal(int level) { Level = level; }
    }

    public class QuitPopupSignal
    {
        public static readonly string QuitPopupKey = "foodie.quit_popup";
    }

    public class FailPopupSignal
    {
        public static readonly string FailPopupKey = "foodie.fail_popup";

        /// <summary>
        /// failMode = 1=> return home force
        /// failMode = 2 => return home no force
        /// failMode = 3 => retry
        /// </summary>
        public int FailMode { get; }

        public int                     Level     { get; }
        public Dictionary<string, int> Resources { get; }

        /// <summary>
        /// failMode = 1=> return home force
        /// failMode = 2 => return home no force
        /// failMode = 3 => retry
        /// </summary>
        /// <param name="failMode"></param>
        /// <param name="level"></param>
        /// <param name="resources"></param>
        public FailPopupSignal(int failMode, int level, Dictionary<string, int> resources)
        {
            FailMode  = failMode;
            Level     = level;
            Resources = resources;
        }
    }

    public class LoseGamePopupSignal
    {
        public static readonly string LoseGamePopupKey = "foodie.lose_game_popup";

        public string LoseReason { get; }
        public int    Level      { get; }

        public LoseGamePopupSignal(string loseReason, int level)
        {
            LoseReason = loseReason;
            Level      = level;
        }
    }

    public class RefillHeartPopupSignal
    {
        public static readonly string RefillHeartPopupKey = "foodie.refill_heart_popup";

        public string PopupTitle            { get; }
        public bool   IsClosePopupOnSuccess { get; }
        public bool   IsClosePopupOnFailure { get; }
        public int    CoinPrice             { get; }
        public int    HeartQuantityByCoin   { get; }
        public int    HeartQuantityByAds    { get; }
        public Action OnRefillSuccess       { get; }
        public Action OnRefillFailed        { get; }

        public RefillHeartPopupSignal(string popupTitle, int coinPrice, int heartQuantityByCoin, int heartQuantityByAds, bool isClosePopupOnFailure, bool isClosePopupOnSuccess,
            Action onRefillSuccess = null, Action onRefillFailed = null)
        {
            PopupTitle            = popupTitle;
            CoinPrice             = coinPrice;
            HeartQuantityByCoin   = heartQuantityByCoin;
            HeartQuantityByAds    = heartQuantityByAds;
            OnRefillSuccess       = onRefillSuccess;
            OnRefillFailed        = onRefillFailed;
            IsClosePopupOnSuccess = isClosePopupOnSuccess;
            IsClosePopupOnFailure = isClosePopupOnFailure;
        }
    }

    public class SettingPopupSignal
    {
        public static readonly string SettingPopupKey = "foodie.setting_popup";

        public bool IsInGame { get; }

        public SettingPopupSignal(bool isInGame = false) { IsInGame = isInGame; }
    }

    public class BuyBoosterPopupSignal
    {
        public static readonly string BuyBoosterPopupKey = "foodie.buy_booster_popup";

        public RewardType BoosterType { get; }
        public int        Amount      { get; }
        public int        Price       { get; }

        public BuyBoosterPopupSignal(RewardType boosterType, int amount, int price)
        {
            BoosterType = boosterType;
            Amount      = amount;
            Price       = price;
        }
    }

    public class MiniShopPopupSignal
    {
        public static readonly string MiniShopPopupKey = "foodie.mini_shop_popup";
    }

    public class IntroPopupSignal
    {
        public static readonly string IntroPopupKey = "foodie.intro_popup";
    }

    public class FeatureIntroPopupSignal
    {
        public static readonly string FeatureIntroPopupKey = "foodie.feature_intro_popup";

        public string Title        { get; }
        public string Description  { get; }
        public Action OnClosePopup { get; }

        public FeatureIntroPopupSignal(string title, string description, Action onClosePopup)
        {
            Title        = title;
            Description  = description;
            OnClosePopup = onClosePopup;
        }
    }
    public class WarningPopupSignal
    {
        public static readonly string WarningPopupKey = "foodie.warning_popup";
        public int WarningLevel { get; }
        public Action OnClosePopup { get; }

        public WarningPopupSignal(int warningLevel, Action onClosePopup)
        {
            WarningLevel = warningLevel;
            OnClosePopup = onClosePopup;
        }
    }
    
    public class EditInfoPopupSignal
    {
        public static readonly string EditInfoPopupKey = "foodie.edit_info_popup";
        public EditInfoPopupSignal() { }
    }

    public class RemoveAdsBundlePopupSignal
    {
        public static readonly string RemoveAdsBundlePopupKey = "foodie.remove_ads_bundle_popup";
        
        public UnityEngine.UI.Button RemoveAdsBundleButton { get; }

        public RemoveAdsBundlePopupSignal(UnityEngine.UI.Button removeAdsBundleButton = null)
        {
            RemoveAdsBundleButton = removeAdsBundleButton;
        }
    }
}