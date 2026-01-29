using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;
using Random = UnityEngine.Random;

public class DecorAnimationController : MonoBehaviour
{
    [SerializeField] private DecorAnimationData _animationData;

    private List<IAnimationHandler> _animationHandlers;
    private Coroutine               _randomAnimationCoroutine;
    private bool                    _isPaused;
    private AnimationStep           _currentStep;

    private void Awake()
    {
        InitializeHandlers();
    }

    private void OnEnable()
    {
        if (_animationData == null)
        {
            Debug.LogWarning("DecorAnimationData is not assigned!");
            return;
        }

        if (_animationHandlers == null || _animationHandlers.Count == 0)
        {
            Debug.LogWarning("No animation handlers found!");
            return;
        }

        ClearAndResetAllAnimations();
        StartRandomAnimation();
    }

    private void InitializeHandlers()
    {
        _animationHandlers = new List<IAnimationHandler>();

        SkeletonGraphic skeletonGraphic = GetComponentInChildren<SkeletonGraphic>();
        if (skeletonGraphic != null)
        {
            _animationHandlers.Add(new SpineAnimationHandler(skeletonGraphic));
        }

        Animator animator = GetComponentInChildren<Animator>();
        if (animator != null)
        {
            _animationHandlers.Add(new UnityAnimatorHandler(animator));
        }
    }

    private void StartRandomAnimation()
    {
        if (_randomAnimationCoroutine != null)
        {
            StopCoroutine(_randomAnimationCoroutine);
        }

        _randomAnimationCoroutine = StartCoroutine(RandomAnimationCoroutine());
    }

    private IEnumerator RandomAnimationCoroutine()
    {
        while (true)
        {
            if (_isPaused)
            {
                yield return null;
                continue;
            }

            AnimationConfig selectedConfig = GetRandomAnimationConfig();
            if (selectedConfig == null)
            {
                yield return new WaitForSeconds(1f);
                continue;
            }

            yield return StartCoroutine(PlayAnimationSequence(selectedConfig));

            float randomInterval = Random.Range(
                _animationData.MinRandomInterval,
                _animationData.MaxRandomInterval
            );
            yield return new WaitForSeconds(randomInterval);
        }
    }

    private AnimationConfig GetRandomAnimationConfig()
    {
        if (_animationData.AnimationConfigs == null || _animationData.AnimationConfigs.Length == 0)
            return null;

        int randomIndex = Random.Range(0, _animationData.AnimationConfigs.Length);
        return _animationData.AnimationConfigs[randomIndex];
    }

    private IEnumerator PlayAnimationSequence(AnimationConfig config)
    {
        do
        {
            foreach (AnimationStep step in config.AnimationSteps)
            {
                if (_currentStep == step)
                {
                    continue;
                }

                _currentStep = step;
                
                if (_isPaused)
                {
                    yield return null;
                }

                IAnimationHandler handler = GetHandlerForSystemType(step.AnimationSystemType);
                if (handler == null)
                {
                    Debug.LogWarning($"No handler found for animation system type: {step.AnimationSystemType}");
                    continue;
                }

                yield return StartCoroutine(PlayStep(handler, step));
            }
        } while (config.Loop);
    }

    private IEnumerator PlayStep(IAnimationHandler handler, AnimationStep step)
    {
        float mixDuration = step.MixDuration;
        if (mixDuration < 0f)
        {
            mixDuration = _animationData.DefaultMixDuration;
        }

        if (step.StepType == StepType.Single)
        {
            handler.PlayAnimation(step.SingleAnimationName, step.Loop, mixDuration);
        }
        else if (step.StepType == StepType.Blend)
        {
            handler.PlayBlendAnimations(step.BlendAnimationNames, step.Loop, mixDuration);
        }

        yield return null;

        if (step.AnimationSystemType == AnimationSystemType.UnityAnimator)
        {
            yield return new WaitForEndOfFrame();
        }

        float duration = step.StepDuration;
        if (duration < 0f)
        {
            if (step.StepType == StepType.Single)
            {
                duration = handler.GetAnimationDuration(step.SingleAnimationName);
            }
            else if (step.BlendAnimationNames != null && step.BlendAnimationNames.Length > 0)
            {
                var maxDuration = 0f;
                foreach (var animName in step.BlendAnimationNames)
                {
                    float animDuration = handler.GetAnimationDuration(animName);
                    if (animDuration > maxDuration)
                        maxDuration = animDuration;
                }
                duration = maxDuration;
            }
        }

        if (step.Loop)
        {
            if (duration > 0f)
            {
                yield return new WaitForSeconds(duration);
            }
            else
            {
                yield return new WaitForSeconds(0.1f);
            }
        }
        else
        {
            if (duration > 0f)
            {
                yield return new WaitForSeconds(duration);
            }
            else
            {
                yield return new WaitForSeconds(0.1f);
            }
        }
    }

    private IAnimationHandler GetHandlerForSystemType(AnimationSystemType systemType)
    {
        if (_animationHandlers == null || _animationHandlers.Count == 0)
            return null;

        if (systemType == AnimationSystemType.Spine)
        {
            foreach (IAnimationHandler handler in _animationHandlers)
            {
                if (handler is SpineAnimationHandler)
                    return handler;
            }
        }
        else if (systemType == AnimationSystemType.UnityAnimator)
        {
            foreach (IAnimationHandler handler in _animationHandlers)
            {
                if (handler is UnityAnimatorHandler)
                    return handler;
            }
        }

        return null;
    }

    public void PauseAllAnimations()
    {
        _isPaused = true;
        if (_animationHandlers == null) return;

        foreach (IAnimationHandler handler in _animationHandlers)
        {
            handler.Pause();
        }
    }

    public void ResumeAllAnimations()
    {
        _isPaused = false;
        if (_animationHandlers == null) return;

        foreach (IAnimationHandler handler in _animationHandlers)
        {
            handler.Resume();
        }
    }

    public void ClearAndResetAllAnimations()
    {
        if (_randomAnimationCoroutine != null)
        {
            StopCoroutine(_randomAnimationCoroutine);
            _randomAnimationCoroutine = null;
        }

        if (_animationHandlers != null)
        {
            foreach (IAnimationHandler handler in _animationHandlers)
            {
                handler.Stop();
            }
        }

        _isPaused = false;
        _currentStep = null;
    }

    private void OnDestroy()
    {
        if (_randomAnimationCoroutine != null)
        {
            StopCoroutine(_randomAnimationCoroutine);
        }
    }
}
