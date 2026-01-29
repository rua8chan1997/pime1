using UnityEngine;

namespace Game.Gameplay.Utilities
{
    public class OnParticleComplete : MonoBehaviour
    {
        [SerializeField] private ParticleCompleteBehaviour _behaviour = ParticleCompleteBehaviour.Destroy;
        [SerializeField] private ParticleSystem _particleSystem;

        private void Awake()
        {
            if (_particleSystem == null)
            {
                _particleSystem = GetComponent<ParticleSystem>();
            }

            if (_particleSystem == null)
            {
                return;
            }

            var main = _particleSystem.main;
        }

        private void OnParticleSystemStopped()
        {
            if (_particleSystem == null)
            {
                return;
            }

            HandleStopped(_particleSystem);
        }

        private void HandleStopped(ParticleSystem system)
        {
            if (system != _particleSystem)
            {
                return;
            }

            if (_behaviour == ParticleCompleteBehaviour.ReturnToPool)
            {
                GameManagerLucNN.ins.Return(gameObject);
                return;
            }

            Destroy(gameObject);
        }
    }

    public enum ParticleCompleteBehaviour
    {
        Destroy,
        ReturnToPool
    }
}