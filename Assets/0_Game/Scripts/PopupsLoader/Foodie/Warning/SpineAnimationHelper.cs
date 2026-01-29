using System.Collections.Generic;
using Spine;
using UnityEngine;
using Spine.Unity;
using UnityEngine.Events;

[RequireComponent(typeof(SkeletonGraphic))]
public class SpineAnimationHelper : MonoBehaviour
{
    [System.Serializable]
    public class AnimationWrapper
    {
        public string name;
        public bool loop = false;
        public float timeScale = 1f;
        public UnityEvent onComplete;
    }

    [Header("Animation Sequence")]
    public List<AnimationWrapper> animationList = new List<AnimationWrapper>();
    public UnityEvent onEnableEvent, onDisableEvent;

    private SkeletonGraphic skeletonGraphic;
    private Spine.AnimationState animationState;
    private int currentIndex = 0;

    private void Awake()
    {
        skeletonGraphic = GetComponent<SkeletonGraphic>();
        animationState = skeletonGraphic.AnimationState;
    }

    private void OnEnable()
    {
        onEnableEvent?.Invoke();
    }

    private void OnDisable()
    {
        onDisableEvent?.Invoke();
    }

    public void StartAnimation()
    {
        if (animationList == null || animationList.Count == 0)
            return;
        currentIndex = 0;
        PlayNextAnimation();
    }

    public void StopAnimation()
    {
        animationState?.ClearTracks();
    }

    private void PlayNextAnimation()
    {
        if (currentIndex >= animationList.Count)
            return;

        AnimationWrapper wrapper = animationList[currentIndex];
        Debug.Log($"Playing animation: {wrapper.name}");
        var entry = GetTrackEntryPlayAnimation(wrapper.name, wrapper.loop, wrapper.timeScale);
        
        if (wrapper.loop)
        {
            wrapper.onComplete?.Invoke();
            return;
        }
        
        entry.Complete += _ =>
        {
            wrapper.onComplete?.Invoke();
            currentIndex++;
            PlayNextAnimation();
        };
    }

    private TrackEntry GetTrackEntryPlayAnimation(string name, bool loop = false, float timeScale = 1f)
    {
        if (animationState == null) return null;
            
        var entry = animationState.SetAnimation(0, name, loop);
        entry.TimeScale = timeScale;
        return entry;
    }

    public void PlayAnimationWithoutLoop(string name)
    {
        var entry = GetTrackEntryPlayAnimation(name, loop: false, timeScale: 1f);
    }
    public void PlayAnimationWithLoop(string name)
    {
        var entry = GetTrackEntryPlayAnimation(name, loop: true, timeScale: 1f);
    }
    public void PlayAnimationFreezeAtFirst(string name)
    {
        var entry = GetTrackEntryPlayAnimation(name, loop: false, timeScale: 0f);
    }

}
