namespace Game.Gameplay.Hint
{
    using System.Collections.Generic;
    using Falcon.Helpers.EventBus;
    using Game.Events;
    using Game.Gameplay.Timer;
    using Game.Manager;
    using Game.Tutorial;

    public class HintLogic
    {
        private const char CONFIG_SEPARATOR = '|';
        private const char RANGE_SEPARATOR = ':';
        private const char LEVEL_SEPARATOR = '-';
        private const int DEFAULT_LEVEL_KEY = int.MaxValue;

        private class LevelRange
        {
            public int StartLevel;
            public int EndLevel;
            public int HintTime;
        }

        private readonly GameAlgorithm        _gameAlgorithm;
        private readonly TimeCooldownManager  _timeCooldownManager;
        private readonly List<LevelRange>      _levelRanges;
        private readonly int                  _defaultHintTime;

        private TimerHandle _waitToHintHandler;
        private int         _currentLevel;
        private int         _hintCooldownTime;
        private int         _maxHintTimes;
        private int         _currentHintTimes;

        public HintLogic(GameAlgorithm gameAlgorithm, TimeCooldownManager timeCooldownManager)
        {
            _gameAlgorithm       = gameAlgorithm;
            _timeCooldownManager = timeCooldownManager;
            _levelRanges         = new List<LevelRange>();
            _defaultHintTime     = 0;
            
        }

        public void Active(int level)
        {
            GameEvent<PlayerDragSignal>.Register(GameEventConst.PLAYER_DRAG, OnPlayerDrag, null);
            _currentLevel     = level;
            _currentHintTimes = 0;
            _maxHintTimes     = GetHintTime(_currentLevel);
            ResetTimer(_hintCooldownTime);
        }

        public void DeActive()
        {
            GameEvent<PlayerDragSignal>.Unregister(GameEventConst.PLAYER_DRAG, OnPlayerDrag, null);
            _waitToHintHandler?.Cancel();
        }

        public void Pause() { _waitToHintHandler?.Pause(); }

        public void Resume() { _waitToHintHandler?.Resume(); }

        private void OnPlayerDrag(PlayerDragSignal signal) { ResetTimer(_hintCooldownTime); }

        private void ResetTimer(int time)
        {
            if (_currentHintTimes >= _maxHintTimes) return;
            _waitToHintHandler?.Cancel();
            _waitToHintHandler = _timeCooldownManager.CreateTimer(time, null, Hint);
        }

        private void Hint()
        {
            if (TutorialManager.Instance.IsTutorialActive)
            {
                return;
            }
            var tmp = _gameAlgorithm.GetMatchItemsOnBoardToHint();
            if (tmp == null || tmp.Count == 0) return;

            foreach (var item in tmp)
            {
                item.HintShake();
            }

            _currentHintTimes++;
            ResetTimer(_hintCooldownTime);
        }

        private int GetHintTime(int level)
        {
            foreach (var range in _levelRanges)
            {
                if (level >= range.StartLevel && level <= range.EndLevel)
                {
                    return range.HintTime;
                }
            }

            return _defaultHintTime;
        }
    }
}