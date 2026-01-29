using System;
using UnityEngine;

public class DesFx : MonoBehaviour
{
    [SerializeField] private ParticleSystem fx;

    private Action<DesFx> onCompleteFxCallback;
    public Action OnCompleteCallback { get; set; }

    public void Init(Action<DesFx> enqueueFxAction)
    {
        var mainModule = fx.main;
        onCompleteFxCallback = enqueueFxAction;
    }
    
    public void Play()
    {
        fx.Play();
    }

    public void Stop()
    {
        fx.Stop();
    }

    private void OnDisable()
    {
        Stop();
        OnParticleSystemStopped();
    }

    private void OnParticleSystemStopped()
    {
        onCompleteFxCallback?.Invoke(this);
        OnCompleteCallback?.Invoke();
    }
}
