using System;
using UnityEngine;

namespace Game.TapFx
{
    public class TapFx : MonoBehaviour
    {
        [SerializeField] private ParticleSystem particleSystem;

        private Action<TapFx> onCompleteCallback;

        private void Awake()
        {
            if (particleSystem == null)
            {
                particleSystem = GetComponent<ParticleSystem>();
            }

            if (particleSystem != null)
            {
                var main = particleSystem.main;
            }
        }

        public void Init(Action<TapFx> callback)
        {
            onCompleteCallback = callback;
        }

        public void Play()
        {
            if (particleSystem != null)
            {
                particleSystem.Play();
            }
        }

        private void OnParticleSystemStopped()
        {
            onCompleteCallback?.Invoke(this);
        }
    }
}
