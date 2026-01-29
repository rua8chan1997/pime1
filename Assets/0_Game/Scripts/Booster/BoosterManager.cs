namespace Game.Gameplay.Booster
{
    using System.Collections.Generic;
    using Falcon.Helpers.EventBus;
    using Falcon.Modules.Level.Core;
    using Game.Events;
    using Game.GameTracker;
    using Game.Manager;

    public class BoosterManager
    {
        private Dictionary<int, ABaseBoosterController> _boosters = new Dictionary<int, ABaseBoosterController>();
        private GameAlgorithm _gameAlgorithm;
        private LogicBoardManager _logicBoardManager;

        public BoosterManager(GameAlgorithm gameAlgorithm, LogicBoardManager logiManager)
        {
            _gameAlgorithm = gameAlgorithm;
            _logicBoardManager = logiManager;
            CreateBoosterList();
        }

        public void Dispose()
        {
            _gameAlgorithm     = null;
            _logicBoardManager = null;
            _boosters          = null;
            GameEvent<UseBoosterSignal>.Unregister(GameEventConst.USE_BOOSTER, OnUseBooster, null);
        }
        
        public void Active()
        {
            ActiveBooster();
            GameEvent<UseBoosterSignal>.Register(GameEventConst.USE_BOOSTER, OnUseBooster, null);
        }

        public void DeActive()
        {
            DeActiveBooster();
            GameEvent<UseBoosterSignal>.Unregister(GameEventConst.USE_BOOSTER, OnUseBooster, null);
        }

        public bool CanUseBooster(int boosterIndex)
        {
            return _boosters.TryGetValue(boosterIndex, out var booster) && booster.CanUseBooster();
        }

        private void CreateBoosterList()
        {
            _boosters?.Clear();

            if (_boosters != null)
            {
                _boosters.Add(1, GenerateBooster<ABaseInGameBooster>(1));
                _boosters.Add(2, GenerateBooster<ABaseInGameBooster>(2));
                _boosters.Add(3, GenerateBooster<ABaseInGameBooster>(3));
                _boosters.Add(4, GenerateBooster<ABasePreBooster>(4));
                _boosters.Add(5, GenerateBooster<ABasePreBooster>(5));
            }
        }

        private void ActiveBooster()
        {
            foreach (var kvp in _boosters)
            {
                kvp.Value?.ActiveBooster();
            }
        }

        private void DeActiveBooster()
        {
            foreach (var kvp in _boosters)
            {
                kvp.Value?.DeActiveBooster();
            }
        }

        private void ReleaseBoosterList()
        {
            foreach (var kvp in _boosters)
            {
                kvp.Value.ReleaseBooster();
            }

            _boosters.Clear();
        }


        private void OnUseBooster(UseBoosterSignal signal)
        {
      
        }

        private T GenerateBooster<T>(int index) where T : ABaseBoosterController
        {
            switch (index)
            {
                case 1:
                    return new ShovelBooster(_gameAlgorithm, _logicBoardManager) as T;
                case 2:
                    return new ShuffleBooster(_gameAlgorithm, _logicBoardManager) as T;
                case 3:
                    return new FridgeBooster(_gameAlgorithm, _logicBoardManager) as T;
                case 4:
                    return new MagicWandBooster(_gameAlgorithm, _logicBoardManager) as T;
                case 5:
                    return new HammerBooster(_gameAlgorithm, _logicBoardManager) as T;
                default:
                    throw new System.NotImplementedException();
            }
        }
    }
}