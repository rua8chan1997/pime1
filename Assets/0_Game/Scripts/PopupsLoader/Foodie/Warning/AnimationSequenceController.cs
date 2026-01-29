using System;
using System.Collections.Generic;
using DG.Tweening;
 
using UnityEngine;
using UnityEngine.Events;

public class AnimationSequenceController : MonoBehaviour
{
    [SerializeField] private PlayType playType;
        [SerializeField] private List<RectTransform> animationRoots = new List<RectTransform>();
        [SerializeField] private List<SequenceCallbackWarper> animationCallbacks = new List<SequenceCallbackWarper>();

        private readonly List<DOTweenAnimation> _collectedAnimations = new List<DOTweenAnimation>();
        private Sequence _sequence;
        private bool _isPlaying;

        private void Awake()
        {
            CollectAnimations();
        }

        private void Start()
        {
            if (playType == PlayType.PlayOnStart)
                Play();
        }

        private void OnEnable()
        {
            if (playType == PlayType.PlayOnEnable)
                Play();
        }
        private void OnDisable()
        {
            Stop();
        }
        private void CollectAnimations()
        {
            _collectedAnimations.Clear();

            for (int i = 0; i < animationRoots.Count; i++)
            {
                var root = animationRoots[i];
                if (root == null) continue;

                var tweens = root.GetComponentsInChildren<DOTweenAnimation>(true);
                if (tweens == null || tweens.Length == 0) continue;

                for (int j = 0; j < tweens.Length; j++)
                    _collectedAnimations.Add(tweens[j]);
            }

            for (int i = 0; i < animationCallbacks.Count; i++)
            {
                var callback = animationCallbacks[i];
                if (callback == null) continue;
                callback.CacheDelegate();
            }
        }

        public void ForceRewind()
        {
            Stop();
            for (int i = 0; i < _collectedAnimations.Count; i++)
            {
                var anim = _collectedAnimations[i];
                if (anim != null) anim.DORewind();
            }

            for (int i = 0; i < animationCallbacks.Count; i++)
            {
                var callback = animationCallbacks[i];
                if (callback != null && callback.rewindEvent != null)
                    callback.rewindEvent.Invoke();
            }
        }

        public void Play()
        {
            if (_isPlaying)
                return;

            _isPlaying = true;
            _sequence?.Kill(true);
            _sequence = DOTween.Sequence();

            // Play từng animation tuần tự
            for (int i = 0; i < _collectedAnimations.Count; i++)
            {
                var anim = _collectedAnimations[i];
                if (anim == null) continue;

                anim.DORewind();
                int cachedIndex = i;
                _sequence.AppendCallback(() => _collectedAnimations[cachedIndex].DORestart());
            }

            // Gắn callback tại delay
            for (int i = 0; i < animationCallbacks.Count; i++)
            {
                var cb = animationCallbacks[i];
                if (cb == null) continue;
                if (cb.rewindEvent != null)
                    cb.rewindEvent.Invoke();

                if (cb.callBackEvent != null)
                    _sequence.InsertCallback(cb.delay, cb.cachedCallback);
            }

            _sequence.SetUpdate(true);
            _sequence.OnComplete(OnSequenceComplete);
            _sequence.Play();
        }

        private void OnSequenceComplete()
        {
            _isPlaying = false;
        }

        public void ForceComplete()
        {
            _sequence?.Complete(true);
            Stop();
        }

        public void Stop()
        {
            _sequence?.Kill();
            _isPlaying = false;
        }

        private enum PlayType
        {
            None = 0,
            PlayOnStart = 1,
            PlayOnEnable = 2,
        }

}
[Serializable]
public class SequenceCallbackWarper
{
    public float delay;
    public UnityEvent rewindEvent;
    public UnityEvent callBackEvent;

    // Cache sẵn delegate callback để không tạo rác mỗi lần InsertCallback
    [NonSerialized] public TweenCallback cachedCallback;

    public void CacheDelegate()
    {
        if (callBackEvent != null)
            cachedCallback = callBackEvent.Invoke;
    }
}