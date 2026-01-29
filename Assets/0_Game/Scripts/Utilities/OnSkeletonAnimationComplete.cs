using Spine;
using Spine.Unity;
using UnityEngine;

public class OnSkeletonAnimationComplete : MonoBehaviour
{
    [SerializeField] private SkeletonAnimation _skeletonAnimation;
    [SerializeField] private string            _animationName;

    private TrackEntry _currentTrackEntry;
    private bool       _isReturned;

    public void PlayAnimation()
    {
        _isReturned = false;

        if (_currentTrackEntry != null)
        {
            _currentTrackEntry.Complete -= OnAnimationComplete;
            _currentTrackEntry.End -= OnAnimationEnd;
        }
        Debug.Log("_animationName: " + _animationName);
        _currentTrackEntry = _skeletonAnimation.AnimationState.SetAnimation(0, _animationName, false);
        _currentTrackEntry.Complete += OnAnimationComplete;
        _currentTrackEntry.End += OnAnimationEnd;
    }

    private void OnAnimationComplete(TrackEntry entry)
    {
        ReturnToPool();
    }

    private void OnAnimationEnd(TrackEntry entry)
    {
        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (_isReturned) return;

        _isReturned = true;
        Unsubscribe();
        GameManagerLucNN.ins.Return(this.gameObject);
    }

    private void Unsubscribe()
    {
        if (_currentTrackEntry != null)
        {
            _currentTrackEntry.Complete -= OnAnimationComplete;
            _currentTrackEntry.End -= OnAnimationEnd;
            _currentTrackEntry = null;
        }
    }

    private void OnDisable()
    {
        Unsubscribe();
    }
}