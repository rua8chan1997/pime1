using Spine;
using Spine.Unity;
using UnityEngine;
using AnimationState = Spine.AnimationState;
using SpineAnimation = Spine.Animation;

public class SpineAnimationHandler : IAnimationHandler
{
    private readonly SkeletonGraphic _skeletonGraphic;
    private readonly AnimationState _animationState;
    private readonly SkeletonData _skeletonData;
    private bool _isPaused;

    public SpineAnimationHandler(SkeletonGraphic skeletonGraphic)
    {
        _skeletonGraphic = skeletonGraphic;
        _animationState = skeletonGraphic.AnimationState;
        _skeletonData = skeletonGraphic.SkeletonData;
        _isPaused = false;
    }

    public void PlayAnimation(string animationName, bool loop)
    {
        PlayAnimation(animationName, loop, 0f);
    }

    public void PlayAnimation(string animationName, bool loop, float mixDuration)
    {
        if (_skeletonData == null || _animationState == null) return;

        SpineAnimation animation = _skeletonData.FindAnimation(animationName);
        if (animation == null)
        {
            Debug.LogWarning($"Spine animation not found: {animationName}");
            return;
        }

        TrackEntry currentTrack = _animationState.GetCurrent(0);
        if (currentTrack != null && mixDuration > 0f)
        {
            TrackEntry newTrack = _animationState.AddAnimation(0, animation, loop, 0f);
            if (newTrack != null)
            {
                newTrack.MixDuration = mixDuration;
            }
        }
        else
        {
            if (mixDuration <= 0f)
            {
                _animationState.ClearTrack(0);
            }
            _animationState.SetAnimation(0, animation, loop);
        }
    }

    public void PlayBlendAnimations(string[] animationNames, bool loop)
    {
        PlayBlendAnimations(animationNames, loop, 0f);
    }

    public void PlayBlendAnimations(string[] animationNames, bool loop, float mixDuration)
    {
        if (_skeletonData == null || _animationState == null) return;
        if (animationNames == null || animationNames.Length == 0) return;

        bool hasCurrentAnimation = false;
        int maxTrackIndex = 0;
        for (int i = 0; i < animationNames.Length; i++)
        {
            TrackEntry currentTrack = _animationState.GetCurrent(i);
            if (currentTrack != null)
            {
                hasCurrentAnimation = true;
            }
            maxTrackIndex = Mathf.Max(maxTrackIndex, i);
        }

        if (!hasCurrentAnimation || mixDuration <= 0f)
        {
            for (int i = 0; i <= maxTrackIndex; i++)
            {
                _animationState.ClearTrack(i);
            }
        }

        for (int i = 0; i < animationNames.Length; i++)
        {
            SpineAnimation animation = _skeletonData.FindAnimation(animationNames[i]);
            if (animation == null)
            {
                Debug.LogWarning($"Spine animation not found: {animationNames[i]}");
                continue;
            }

            TrackEntry currentTrack = _animationState.GetCurrent(i);
            if (currentTrack != null && mixDuration > 0f)
            {
                TrackEntry newTrack = _animationState.AddAnimation(i, animation, loop, 0f);
                if (newTrack != null)
                {
                    newTrack.MixDuration = mixDuration;
                }
            }
            else
            {
                _animationState.SetAnimation(i, animation, loop);
            }
        }
    }

    public void Pause()
    {
        if (_animationState != null)
        {
            _animationState.TimeScale = 0f;
            _isPaused = true;
        }
    }

    public void Resume()
    {
        if (_animationState != null)
        {
            _animationState.TimeScale = 1f;
            _isPaused = false;
        }
    }

    public void Stop()
    {
        if (_animationState != null)
        {
            _animationState.ClearTracks();
        }

        if (_skeletonGraphic != null && _skeletonGraphic.Skeleton != null)
        {
            _skeletonGraphic.Skeleton.SetToSetupPose();
            _skeletonGraphic.Update(0f);
        }
    }

    public bool IsPlaying()
    {
        if (_animationState == null) return false;

        TrackEntry currentTrack = _animationState.GetCurrent(0);
        return currentTrack != null && !_isPaused;
    }

    public float GetAnimationDuration(string animationName)
    {
        if (_skeletonData == null) return 0f;

        SpineAnimation animation = _skeletonData.FindAnimation(animationName);
        return animation != null ? animation.Duration : 0f;
    }
}
