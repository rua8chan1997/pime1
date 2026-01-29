using System;
using Falcon.Modules.Core.RemoteConfig;

namespace Game.Gameplay.Booster
{
    using System.Collections.Generic;
    using System.Linq;
    using Falcon.Helpers.EventBus;
    using Falcon.Modules.Level.Core;
    using Falcon.Modules.UI.Toast.Runtime;
    using Events;
    using Popup;
    using Shop;
    using UnityEngine;

    public class BoosterUIContainer : MonoBehaviour
    {
        private static readonly Dictionary<int, RewardType> _boosterMapping = new Dictionary<int, RewardType>()
        {
            { 1, RewardType.BoosterShovel },
            { 2, RewardType.BoosterShuffle },
            { 3, RewardType.BoosterFridge }
        };

        private bool _isRegistered;

        [SerializeField] private Transform container;

        private readonly List<BoosterButtonController> _boosterButtonControllers = new List<BoosterButtonController>();

        private void OnEnable()
        {
            //InitializeBoosterButtons();
        }

        private void OnDisable()
        {
            if (_isRegistered)
            {
                GameEvent<CompleteUseBoosterSignal>.Unregister(GameEventConst.COMPLETE_USE_BOOSTER,
                    OnBoosterUsedComplete, this);
                _isRegistered = false;
            }

            _boosterButtonControllers.Clear();
        }

        public void UpdateOnNewLevel()
        {
            if (_isRegistered)
            {
                GameEvent<CompleteUseBoosterSignal>.Unregister(GameEventConst.COMPLETE_USE_BOOSTER,
                    OnBoosterUsedComplete, this);
                _isRegistered = false;
            }

            InitializeBoosterButtons();
        }

        private void InitializeBoosterButtons()
        {
            if (_isRegistered)
            {
                GameEvent<CompleteUseBoosterSignal>.Unregister(GameEventConst.COMPLETE_USE_BOOSTER,
                    OnBoosterUsedComplete, this);
                _isRegistered = false;
            }

            _boosterButtonControllers.Clear();
            _boosterButtonControllers.AddRange(container.GetComponentsInChildren<BoosterButtonController>(true));

            foreach (var controller in _boosterButtonControllers)
            {
                int currentQuantity = GetBoosterQuantityFromUserData(controller.BoosterIndex);
                bool isLocked = IsBoosterLocked(controller.BoosterIndex);

                Debug.Log("BoosterButtonController: " + controller.BoosterIndex + " currentQuantity: " + currentQuantity + " isLocked: " + isLocked);       
                controller.Initialize(currentQuantity, isLocked);
                controller.OnBoosterUsed -= OnBoosterUsed;
                controller.OnBoosterUsed += OnBoosterUsed;
                controller.OnNeedMoreBooster -= OpenBuyBooster;
                controller.OnNeedMoreBooster += OpenBuyBooster;
            }
        }

        private int GetBoosterQuantityFromUserData(int boosterIndex)
        {
            return 1;
        }

        private bool IsBoosterLocked(int boosterIndex)
        {
            return false;
        }

        private void OnBoosterUsed(int boosterIndex)
        {
            if (_isRegistered)
            {
                return;
            }

            GameEvent<CompleteUseBoosterSignal>.Register(GameEventConst.COMPLETE_USE_BOOSTER, OnBoosterUsedComplete,
                this);
            _isRegistered = true;
        }

        private void OnBoosterUsedComplete(CompleteUseBoosterSignal signal)
        {
            GameEvent<CompleteUseBoosterSignal>.Unregister(GameEventConst.COMPLETE_USE_BOOSTER, OnBoosterUsedComplete,
                this);
            _isRegistered = false;
        }

        private void OpenBuyBooster(int boosterIndex)
        {
            var boosterType = _boosterMapping[boosterIndex];
            GameEvent<BuyBoosterPopupSignal>.Emit(BuyBoosterPopupSignal.BuyBoosterPopupKey,
                new BuyBoosterPopupSignal(boosterType,BoosterConfig.BuyBoosterQuantity, BoosterConfig.GetBoosterPrice(boosterType)));
        }
    }

    public static class BoosterConfig
    {
        public static int BuyBoosterQuantity => 5;
        
        private static bool _initializedRemoteBoosterPriceDic = false;
        private static Dictionary<RewardType, int> _cachedRemoteBoosterPriceDic;
        public static Dictionary<RewardType, int> BoosterPriceDic;
        private static Dictionary<RewardType, int> DefaultBoosterPriceDic()
        {
            return 
                new Dictionary<RewardType, int>()
                {
                    {RewardType.BoosterShovel, 120},
                    {RewardType.BoosterShuffle, 240},
                    {RewardType.BoosterFridge, 300},
                    {RewardType.PreBoosterHammer, 120},
                    {RewardType.PreBoosterMagicWand, 120}
                };
        }
        private static void RefreshBoosterPriceDicOnGetConfigSuccess()
        {
            InitBoosterPriceDic();
        }
        private static void InitBoosterPriceDic()
        {
            Dictionary<RewardType, int>
                result = DefaultBoosterPriceDic();
        
            var configStr = 50;
            _cachedRemoteBoosterPriceDic = result;
        }
        public static int GetBoosterPrice(RewardType boosterPowerUpType)
        {
            if (BoosterPriceDic.ContainsKey(boosterPowerUpType)) 
                return BoosterPriceDic[boosterPowerUpType];
            return 200;
        }
    }
}