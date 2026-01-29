using System;

public interface IAnimationHandler
{
    void PlayAnimation(string animationName, bool loop);
    void PlayAnimation(string animationName, bool loop, float mixDuration);
    void PlayBlendAnimations(string[] animationNames, bool loop);
    void PlayBlendAnimations(string[] animationNames, bool loop, float mixDuration);
    void Pause();
    void Resume();
    void Stop();
    bool IsPlaying();
    float GetAnimationDuration(string animationName);
}
