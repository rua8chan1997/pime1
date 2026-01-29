namespace Game.Manager
{
    using System.Collections;
    using System.Collections.Generic;
    using Falcon.Helpers.EventBus;
    using Falcon.Helpers.Singleton;
    using Events;
    using Gameplay.Booster;
    using Gameplay.Combo;
    using Gameplay.Hint;
    using Gameplay.Timer;
    using Game.Gameplay.Utilities;
    using GameplayUI;
    using Popup;
    using Falcon.Modules.Level.Core;
    using Newtonsoft.Json;
     
    using UnityEngine;
    using LevelData = Scripts.Level.LevelData;
    using Game.Gameplay.Manager;
    using Gameplay;
    using System.Linq;
    using Falcon.Modules.Lives.Runtime;
    using Gameplay.Collecting;
    using Gameplay.RequirementQueue;
    using LevelGeneration;
    using Tutorial;
    using LevelType = Game.Scripts.Level.LevelType;
    using Random = UnityEngine.Random;

    public class InGameManager : Singleton<InGameManager>
    {
        [Header("UI Parents")] [SerializeField]
        private Transform _rootParent;

        [SerializeField] private Transform _foodBoxLayer;

        [SerializeField] private FoodBox _foodBoxPrefab;

        [SerializeField] private Canvas _foodBoxCanvas;

        [SerializeField] private Transform _requirementSlotsParent;
        [SerializeField] private Transform _waitingSlotsParent;
        [SerializeField] private bool      _isTestMode;

        [Header("UI References")] [SerializeField]
        private GameplayCanvas _gameplayCanvas;

        [SerializeField] private RectTransform _normalGameplayRect;
        [SerializeField] private RectTransform _bannerGameplayRect;
        public                   RectTransform  GameplayRect => _normalGameplayRect;

        private LogicBoardManager      _logicBoardManager;
        private GameAlgorithm          _gameAlgorithm;
        private TimeCooldownManager    _timeCooldownManager;
        private HintLogic              _hintLogic;
        private ComboLogic             _comboLogic;
        private BoosterManager         _boosterManager;
        private SelectedItemManager    _selectedItemManager;
        private TimerHandle            _levelTimeHandle;
        private LevelData              _data;
        private LevelGenerationManager _levelGenerationManager;
        private bool                   _isLevelStart;
        private int                    _currentLevel;
        private bool                   _isResultReported;
        private int                    _starCollected;

        private string _cachedTestLevelJson;

        private WaitForSeconds _waitForHalfSeconds = new WaitForSeconds(0.5f);
        private Coroutine      _waitToWinCoroutine;

        public int LevelState { get; set; }

        public LevelType LevelType             => _data.levelType;
        public int       TotalRequirementCount => _data.requirementList.listSlots.Count;
        public int            StarCollected  => _starCollected;
        public BoosterManager BoosterManager => _boosterManager;

        protected override void Awake()
        {
            base.Awake();
            _timeCooldownManager = new TimeCooldownManager(this);
            _logicBoardManager   = new LogicBoardManager(_rootParent, _requirementSlotsParent, _waitingSlotsParent);
            _boosterManager      = new BoosterManager(_gameAlgorithm, _logicBoardManager);
            _gameAlgorithm       = new GameAlgorithm(_logicBoardManager);
            //_hintLogic           = new HintLogic(_gameAlgorithm, _timeCooldownManager);
            _comboLogic = new ComboLogic(10, _gameplayCanvas.ComboUI
                , _timeCooldownManager);
            _selectedItemManager    = new SelectedItemManager();
            _levelGenerationManager = new LevelGenerationManager();

            var spawnParent = _foodBoxLayer ?? _gameplayCanvas.transform;
            var canvas      = _foodBoxCanvas ?? _gameplayCanvas.GetComponentInParent<Canvas>();
            FoodBoxSpawnService.Instance.Setup(_foodBoxPrefab?.gameObject, spawnParent, canvas);

            GameEvent<StartLevelSignal>.Register(GameEventConst.START_GAME, OnStartLevel, this);
            GameEvent<WinGameSignal>.Register(GameEventConst.WIN_GAME, OnWinGame, this);
            GameEvent<LoseGameSignal>.Register(GameEventConst.LOSE_GAME, OnLoseGame, this);
            GameEvent<PlayerDragSignal>.Register(GameEventConst.PLAYER_DRAG, OnPlayerFirstDrag, this);

            GameEvent<ItemPlacedInLayeredGrillSignal>.Register(GameEventConst.ITEM_PLACED_IN_LAYERED_GRILL
                , OnItemPlacedInLayeredGrill, this);
            GameEvent<Match3CollectedSignal>.Register(GameEventConst.MATCH3_COLLECTED, OnMatch3Collected, this);

            GameEvent<StarCollectedSignal>.Register(GameEventConst.STAR_COLLECTED, OnStarCollected, this);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            HandleLevelStop();

            _selectedItemManager?.Dispose();
            _boosterManager.Dispose();

            GameEvent<StartLevelSignal>.Unregister(GameEventConst.START_GAME, OnStartLevel, this);
            GameEvent<WinGameSignal>.Unregister(GameEventConst.WIN_GAME, OnWinGame, this);
            GameEvent<LoseGameSignal>.Unregister(GameEventConst.LOSE_GAME, OnLoseGame, this);
            GameEvent<PlayerDragSignal>.Unregister(GameEventConst.PLAYER_DRAG, OnPlayerFirstDrag, this);

            GameEvent<ItemPlacedInLayeredGrillSignal>.Unregister(GameEventConst.ITEM_PLACED_IN_LAYERED_GRILL
                , OnItemPlacedInLayeredGrill, this);
            GameEvent<Match3CollectedSignal>.Unregister(GameEventConst.MATCH3_COLLECTED, OnMatch3Collected, this);
            GameEvent<StarCollectedSignal>.Unregister(GameEventConst.STAR_COLLECTED, OnStarCollected, this);
        }

        private void Update()
        {
            _logicBoardManager.Update(Time.deltaTime);
        }

        public void OnStartLevel(StartLevelSignal signal)
        {
        
                HandleLevelStop();
                _currentLevel     = signal.levelIndex;
                _isResultReported = false;
                _data = JsonConvert.DeserializeObject<LevelData>(GameManagerLucNN.ins.levelAsset.text);
                _logicBoardManager.CreateMap(_data);
                _logicBoardManager.ActiveMap();
                _gameplayCanvas.BindRequirementTracker(_logicBoardManager.RequirementSlotsInstance);
                _boosterManager.Active();
                _hintLogic.Active(_currentLevel);
                _comboLogic.Active();

                _gameplayCanvas.Init(_data.cooldown, signal.levelIndex);
                _starCollected = 0;

                LevelState = 1;

                GameEvent<OnLevelLoadedCompleteSignal>.Emit(GameEventConst.ON_LEVEL_LOADED_COMPLETE, new OnLevelLoadedCompleteSignal());
                FLevelManager.Instance.OnLevelReady();
                LevelState = 0;
        
        }

        private void OnWinGame(WinGameSignal signal)
        {
            HandleLevelPause();

            if (_isTestMode) return;

            if (!_isResultReported)
            {
                float timePlayed = _data.cooldown - (_levelTimeHandle?.GetRemainingTime() ?? _data.cooldown);
                var boostersUsed = new Dictionary<string, int>();
                FLevelManager.Instance.OnLevelResult(true, (int)timePlayed, boostersUsed, 0, 0, 0, 0, 0);
                OnLevelComplete();
                _isResultReported = true;
            }

            if (_waitToWinCoroutine != null)
            {
                StopCoroutine(_waitToWinCoroutine);
            }

            _waitToWinCoroutine = StartCoroutine(WaitToShowWinPopup());
        }

        private void OnLevelComplete()
        {
            StaminaManager.ReleaseCacheStamina();
        }

        private void OnLoseGame(LoseGameSignal signal)
        {
            HandleLevelPause();
            GameEvent<LoseGamePopupSignal>.Emit(LoseGamePopupSignal.LoseGamePopupKey,
                new LoseGamePopupSignal(signal.loseReason, _currentLevel));
        }

        private void OnPlayerFirstDrag(PlayerDragSignal signal)
        {
            if (_isLevelStart)
            {
                if (_levelTimeHandle == null || !_levelTimeHandle.IsActive())
                {
                    if (GameManagerLucNN.ins.isUseLevelTime && !TutorialManager.Instance.IsTutorialActive)
                        StartLevelCooldown(_data);
                }

                return;
            }

            _isLevelStart = true;
            FLevelManager.Instance.OnLevelStart();
            if (GameManagerLucNN.ins.isUseLevelTime && !TutorialManager.Instance.IsTutorialActive)
                StartLevelCooldown(_data);
        }

        private void StartLevelCooldown(LevelData data)
        {
            _levelTimeHandle?.Cancel();

            _levelTimeHandle = _timeCooldownManager.CreateTimer(
                duration: data.cooldown,
                onUpdate: (remainingTime) => { _gameplayCanvas.UpdateCooldownClock(remainingTime); },
                onComplete: () =>
                {
                    GameEvent<LoseGameSignal>.Emit(GameEventConst.LOSE_GAME
                        , new LoseGameSignal() { loseReason = "TIME_OUT" });
                });
        }

        private void HandleLevelPause()
        {
            LevelState = 1;
            _comboLogic?.Pause();
            _hintLogic?.Pause();
        }

        public void HandleLevelStop()
        {
            if (_isLevelStart && !_isResultReported)
            {
                float timePlayed = _data.cooldown - (_levelTimeHandle?.GetRemainingTime() ?? _data.cooldown);
                //TODO: Get real booster data from BoosterManager
                var boostersUsed = new Dictionary<string, int>();
                FLevelManager.Instance.OnLevelResult(false, (int)timePlayed, boostersUsed, 0, 0, 0, 0, 0);
                _isResultReported = true;
            }

            _isLevelStart = false;
            _gameplayCanvas?.BindRequirementTracker(null);
            _logicBoardManager?.ResetMap();
            _levelTimeHandle?.Cancel();
            _boosterManager?.DeActive();
            _comboLogic?.DeActive();
            _hintLogic?.DeActive();
        }

        private IEnumerator WaitToShowWinPopup()
        {
            yield return _waitForHalfSeconds;
            GameEvent<WinGamePopupSignal>.Emit(WinGamePopupSignal.WinGamePopupKey
                , new WinGamePopupSignal(levelData: _data, 50));
        }

         
        public void CheckOutOfGrills()
        {
            if (!_gameAlgorithm.CheckGrillBoardAvailable())
            {
                GameEvent<ContinueGameSignal>.Register(GameEventConst.CONTINUE_GAME, OnContinueGame, this);
            }
        }

        public bool ForceCollectOneMatch()
        {
            var activeItems = _logicBoardManager.ActiveItems;
            var itemGroups = activeItems.Where(x => x.CanCollect).GroupBy(item => item.ItemId)
                .Where(group => group.Count() >= 3)
                .ToDictionary(group => group.Key, group => group.ToList());

            if (!itemGroups.Any()) return false;

            var currentRequirementSlots = _logicBoardManager.RequirementQueueManager.CurrentSlot<RequirementSlot>();
            var availableSlots = currentRequirementSlots
                .Where(slot => slot != null && !slot.IsPopping && itemGroups.ContainsKey(slot.RequirementSlotData.itemId))
                .ToList();

            if (!availableSlots.Any())
            {
                return false;
            }

            var randomSlot   = availableSlots[Random.Range(0, availableSlots.Count)];
            var targetItemId = randomSlot.RequirementSlotData.itemId;

            var itemsToCollect = itemGroups[targetItemId].Take(3).ToList();

            foreach (var item in itemsToCollect)
            {
                item.ItemViewInstance?.gameObject.SetActive(true);
                item.Container?.ReleaseItem(item);
                _logicBoardManager.UnregisterItem(item);
            }

            CollectionManager.Instance.CollectItem(targetItemId, itemsToCollect);
            ForceUpdateLayerQueue();
            return true;
        }

        private void OnContinueGame(ContinueGameSignal signal)
        {
            LevelState = 0;
            _comboLogic?.Resume();
            _hintLogic?.Resume();
            if (signal.loseReasons.Contains("OUT_OF_GRILL"))
            {
                ForceCollectOneMatch();
                GameEvent<ContinueGameSignal>.Unregister(GameEventConst.CONTINUE_GAME, OnContinueGame, this);
            }
        }

        private void ForceUpdateLayerQueue()
        {
            foreach (var grillBoard in _logicBoardManager.GrillsContainers)
            {
                foreach (var grill in grillBoard.ListGrill)
                {
                    grill.ForceUpdateLayerQueue();
                }
            }
        }

        public void ClearResourceCache() { StaminaManager.ClearCacheStamina(); }

        public void HandleBannerAdsShow(bool isBannerShow) { }

        private void OnItemPlacedInLayeredGrill(ItemPlacedInLayeredGrillSignal signal) { CheckOutOfGrills(); }

        private void OnMatch3Collected(Match3CollectedSignal signal) { _logicBoardManager.TrackCollectMatch3(); }

        private void OnStarCollected(StarCollectedSignal signal) { _starCollected += signal.amount; }
    }
}