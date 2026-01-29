namespace Game.Gameplay.Timer
{
    public class TimerHandle
    {
        public           string              Id { get; }
        private readonly TimeCooldownManager _manager;

        public TimerHandle(string id, TimeCooldownManager manager)
        {
            Id = id;
            _manager = manager;
        }

        public void Cancel()
        {
            _manager?.CancelTimer(this);
        }

        public void Pause()
        {
            _manager?.PauseTimer(this);
        }

        public void Resume()
        {
            _manager?.ResumeTimer(this);
        }

        public bool IsActive()
        {
            return _manager != null && _manager.IsTimerActive(this);
        }

        public float GetRemainingTime()
        {
            return _manager?.GetRemainingTime(this) ?? 0;
        }
    }
}