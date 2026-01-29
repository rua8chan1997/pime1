namespace Game.Gameplay.Combo
{
    using Falcon.Helpers.EventBus;
    using Events;
    using Timer;

    public class ComboLogic
    {
        private readonly ComboUI             _comboUI;
        private readonly TimeCooldownManager _timeCooldownManager;
        private readonly float               _comboCooldownTime;

        private TimerHandle _comboCooldownHandler;
        
        public ComboLogic(float cooldownTime, ComboUI comboUI, TimeCooldownManager timeCooldownManager)
        {
            _comboUI = comboUI;
            _comboUI.Init(cooldownTime);
            _comboCooldownTime   = cooldownTime;
            _timeCooldownManager = timeCooldownManager;
        }

        public void Active()
        {
            _comboUI.Active();
            _comboUI.HideComboUI(true); 
            GameEvent<ItemMatchedSignal>.Register(GameEventConst.ITEM_MATCHED, ReceiveCombo, _comboUI);
        }

        public void DeActive()
        {
            _comboCooldownHandler?.Cancel();
            GameEvent<ItemMatchedSignal>.Unregister(GameEventConst.ITEM_MATCHED, ReceiveCombo, _comboUI);
        }

        public void Pause()
        {
            _comboCooldownHandler?.Pause();
        }

        public void Resume()
        {
            _comboCooldownHandler?.Resume();
        }

        private void ReceiveCombo(ItemMatchedSignal signal)
        {
            _comboUI.ReceiveCombo(signal.Position, signal.RequireMatched);
            _comboCooldownHandler?.Cancel();

            _comboCooldownHandler = _timeCooldownManager.CreateTimer(
                duration: _comboCooldownTime,
                onUpdate: UpdateComboUI,
                onComplete: CooldownComplete);
        }

        private void UpdateComboUI(float remainingTime) { _comboUI.RemainingTime(remainingTime); }

        private void CooldownComplete() { _comboUI.HideComboUI(false); }
    }
}