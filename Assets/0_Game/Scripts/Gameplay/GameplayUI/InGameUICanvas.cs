namespace Game.Manager.GameplayUI
{
    using System;
    using Falcon.Helpers.EventBus;
    using Falcon.Modules.Level.Core;
    using Game.Events;
    using Game.Gameplay.Base;
    using Game.Gameplay.Booster;
    using Game.Gameplay.Manager;
    using Game.Manager.ItemStorage;
    using Game.Popup;
    using UnityEngine;
    using UnityEngine.UI;

    public class InGameUICanvas : MonoBehaviour, IBlockable
    {

        [SerializeField] private Button _autoWinButton;
        [SerializeField] private Button _logItemIdsButton;

        private void Awake()
        {
            _autoWinButton.onClick.RemoveAllListeners();
            _autoWinButton.onClick.AddListener(AutoWin);
            _logItemIdsButton.onClick.RemoveAllListeners();
            _logItemIdsButton.onClick.AddListener(LogIds);

        }

        private void OnDestroy() { }

        private void HandleSettingButtonClick()
        {
            if (!InteractionBlocker.Instance.CanInteract(this)) return;
            if (InGameManager.Instance.LevelState != 0) return;
            GameEvent<SettingPopupSignal>.Emit(SettingPopupSignal.SettingPopupKey, new SettingPopupSignal(isInGame: true));
        }


        public void ShowPreBoosterAnimation(bool useHammer, bool useWand, Action onComplete)
        {
         
                onComplete?.Invoke();
        }

        public void ShowInGameBoosterAnimation(int boosterIndex, Action onComplete)
        {
          
                onComplete?.Invoke();
        }


        private void AutoWin() { GameEvent<WinGameSignal>.Emit(GameEventConst.WIN_GAME); }
        private void LogIds()  { Debug.Log(ItemStorageService.Instance.StringBuilder.ToString()); }

        public bool IsBlocked { get; set; }
    }
}