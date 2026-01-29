namespace Game.Gameplay.Timer
{
    using System;
    using UnityEngine;

    public class Timer
    {
        public string    Id            { get; }
        public float     Duration      { get; }
        public float     RemainingTime { get; private set; }
        public bool      IsPaused      { get; private set; }
        public Coroutine Coroutine     { get; set; }

        private readonly Action<float> _onUpdate;
        private readonly Action        _onComplete;
        private readonly Action        _onCancel;

        public Timer(string id, float duration, Action<float> onUpdate, Action onComplete, Action onCancel)
        {
            Id            = id;
            Duration      = duration;
            RemainingTime = duration;
            IsPaused      = false;

            _onUpdate   = onUpdate;
            _onComplete = onComplete;
            _onCancel   = onCancel;
        }

        public void OnTick()
        {
            if (IsPaused) return;
            RemainingTime -= 1;
            _onUpdate?.Invoke(RemainingTime);
        }

        public void Complete() { _onComplete?.Invoke(); }

        public void Cancel()
        {
            IsPaused = true;
            _onCancel?.Invoke();
        }

        public void Pause()  => IsPaused = true;
        public void Resume() => IsPaused = false;
    }
}