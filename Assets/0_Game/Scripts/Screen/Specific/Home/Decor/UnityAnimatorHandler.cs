using System.Linq;
using UnityEngine;

public class UnityAnimatorHandler : IAnimationHandler
{
    private readonly Animator _animator;
    private bool _isPaused;
    private float _savedSpeed;

    public UnityAnimatorHandler(Animator animator)
    {
        _animator = animator;
        _isPaused = false;
        _savedSpeed = 1f;
    }

    public void PlayAnimation(string animationName, bool loop)
    {
        PlayAnimation(animationName, loop, 0f);
    }

    public void PlayAnimation(string animationName, bool loop, float mixDuration)
    {
        if (_animator == null || !_animator.enabled) return;

        if (!HasAnimation(animationName))
        {
            Debug.LogWarning($"Unity Animator animation not found: {animationName}");
            return;
        }

        if (mixDuration > 0f)
        {
            _animator.CrossFade(animationName, mixDuration, 0);
        }
        else
        {
            _animator.Play(animationName, 0, 0f);
        }
        _animator.speed = _isPaused ? 0f : 1f;
    }

    public void PlayBlendAnimations(string[] animationNames, bool loop)
    {
        PlayBlendAnimations(animationNames, loop, 0f);
    }

    public void PlayBlendAnimations(string[] animationNames, bool loop, float mixDuration)
    {
        if (_animator == null) return;
        if (animationNames == null || animationNames.Length == 0) return;

        if (animationNames.Length == 1)
        {
            PlayAnimation(animationNames[0], loop, mixDuration);
            return;
        }

        Debug.LogWarning("Unity Animator does not support true blending of multiple animations simultaneously. Playing first animation only.");
        PlayAnimation(animationNames[0], loop, mixDuration);
    }

    public void Pause()
    {
        if (_animator != null)
        {
            _savedSpeed = _animator.speed;
            _animator.speed = 0f;
            _isPaused = true;
        }
    }

    public void Resume()
    {
        if (_animator != null)
        {
            _animator.speed = _savedSpeed;
            _isPaused = false;
        }
    }

    public void Stop()
    {
        if (_animator != null)
        {
            _animator.enabled = false;
            _animator.enabled = true;
        }
    }

    public bool IsPlaying()
    {
        if (_animator == null) return false;

        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
        return stateInfo.length > 0 && !_isPaused;
    }

    public float GetAnimationDuration(string animationName)
    {
        if (_animator == null) return 0f;

        if (!HasAnimation(animationName)) return 0f;

        RuntimeAnimatorController controller = _animator.runtimeAnimatorController;
        if (controller == null) return 0f;

        AnimationClip clip = controller.animationClips.FirstOrDefault(c => c.name == animationName);
        return clip != null ? clip.length : 0f;
    }

    private bool HasAnimation(string animationName)
    {
        if (_animator == null || _animator.runtimeAnimatorController == null) return false;

        RuntimeAnimatorController controller = _animator.runtimeAnimatorController;
        return controller.animationClips.Any(c => c.name == animationName);
    }
}
