using System;
using UnityEngine;

[CreateAssetMenu(fileName = "DecorAnimationData", menuName = "Game/Decor/DecorAnimationData")]
public class DecorAnimationData : ScriptableObject
{
    [SerializeField] private AnimationConfig[] _animationConfigs;
    [SerializeField] private float _minRandomInterval = 2f;
    [SerializeField] private float _maxRandomInterval = 5f;
    [SerializeField] private float _defaultMixDuration = 0.2f;

    public AnimationConfig[] AnimationConfigs => _animationConfigs;
    public float MinRandomInterval => _minRandomInterval;
    public float MaxRandomInterval => _maxRandomInterval;
    public float DefaultMixDuration => _defaultMixDuration;
}

[Serializable]
public class AnimationConfig
{
    [SerializeField] private string _animationName;
    [SerializeField] private AnimationStep[] _animationSteps;
    [SerializeField] private bool _loop;

    public string AnimationName => _animationName;
    public AnimationStep[] AnimationSteps => _animationSteps;
    public bool Loop => _loop;
}

[Serializable]
public class AnimationStep
{
    [SerializeField] private StepType _stepType;
    [SerializeField] private AnimationSystemType _animationSystemType;
    [SerializeField] private bool _loop;
    [SerializeField] private string _singleAnimationName;
    [SerializeField] private string[] _blendAnimationNames;
    [SerializeField] private float _stepDuration = -1f;
    [SerializeField] private float _mixDuration = -1f;

    public StepType StepType => _stepType;
    public AnimationSystemType AnimationSystemType => _animationSystemType;
    public string SingleAnimationName => _singleAnimationName;
    public string[] BlendAnimationNames => _blendAnimationNames;
    public float StepDuration => _stepDuration;
    public float MixDuration => _mixDuration;
    public bool Loop => _loop;
}

public enum StepType
{
    Single,
    Blend
}

public enum AnimationSystemType
{
    Spine,
    UnityAnimator
}
