namespace Game.Manager
{
    using Falcon.Helpers.EventBus;
    using Falcon.Modules.Lives.Runtime;
    using Events;
    using Falcon.Modules.Level.Core;
    using Game.GameTracker;
    using UnityEngine;

    public class PlaySceneContext : MonoBehaviour
    {
        public static PlaySceneContext Instance { get; private set; }

        [SerializeField] private InGameManager _inGameManager;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }

        }

        private void OnEnable()
        {
            _inGameManager.gameObject.SetActive(false);
                StartGame(10, false, false);
        }

        private void OnDestroy()
        {
            StaminaManager.ClearCacheStamina();
        }

        public void StartGame(int levelIndex, bool useWand, bool useHammer)
        {
            _inGameManager.gameObject.SetActive(true);

            int levelPlayTimes =GameManagerLucNN.ins.playTimes;
            if (levelPlayTimes > 0)
            {
                GameTrackerWrapper.Instance.OnLevelRetry();
            }
            else
            {
                GameTrackerWrapper.Instance.OnMatchStart(levelIndex);
            }

            GameEvent<StartLevelSignal>.Emit(GameEventConst.START_GAME, new StartLevelSignal()
            {
                levelIndex = levelIndex,
                useWand = useWand,
                useHammer = useHammer
            });
        }

    }
}