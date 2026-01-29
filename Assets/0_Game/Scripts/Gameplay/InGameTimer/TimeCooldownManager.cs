namespace Game.Gameplay.Timer
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;

    public class TimeCooldownManager
    {
        private readonly MonoBehaviour _owner;
        private readonly Dictionary<string, Timer> _timers = new Dictionary<string, Timer>();
        private readonly WaitForSeconds _waitForSeconds = new WaitForSeconds(1f);

        public TimeCooldownManager(MonoBehaviour owner)
        {
            _owner = owner;
        }

        public TimerHandle CreateTimer(float duration, Action<float> onUpdate = null, Action onComplete = null, Action onCancel = null)
        {
            string id        = Guid.NewGuid().ToString();
            var    timer     = new Timer(id, duration, onUpdate, onComplete, onCancel);
            var    coroutine = _owner.StartCoroutine(TimerCoroutine(timer));
            timer.Coroutine = coroutine;
            
            _timers.Add(id, timer);

            return new TimerHandle(id, this);
        }

        private IEnumerator TimerCoroutine(Timer timer)
        {
            timer.OnTick();
            
            while (timer.RemainingTime > 0)
            {
                yield return _waitForSeconds;
                
                timer.OnTick();
            }
            
            timer.OnTick();
            
            timer.Complete();
            _timers.Remove(timer.Id);
        }

        public void CancelTimer(TimerHandle handler)
        {
            if (handler == null || !_timers.TryGetValue(handler.Id, out var timer)) return;
            
            _owner.StopCoroutine(timer.Coroutine);
            timer.Cancel();
            _timers.Remove(handler.Id);
        }
        
        internal void PauseTimer(TimerHandle handle)
        {
            if (handle != null && _timers.TryGetValue(handle.Id, out var timer))
            {
                timer.Pause();
            }
        }

        public void ResumeTimer(TimerHandle handler)
        {
            if (handler == null || !_timers.TryGetValue(handler.Id, out var timer)) return;
            timer.Resume();
        }

        public bool IsTimerActive(TimerHandle handler)
        {
            return handler != null && _timers.TryGetValue(handler.Id, out var timer) && timer.RemainingTime > 0 && !timer.IsPaused;
        }

        public void CancelAllTimers()
        {
            foreach (var timer in _timers.Values)
            {
                _owner.StopCoroutine(timer.Coroutine);
                timer.Cancel();
            }
            _timers.Clear();
        }

        public float GetRemainingTime(TimerHandle handler)
        {
            if (handler == null || !_timers.TryGetValue(handler.Id, out var timer)) return 0;
            return timer.RemainingTime;
        }
    }
}