namespace Game.Effect.FloatingEffect
{
    using Falcon.Helpers.EventBus;
    using UnityEngine;

    public class FloatingEffectUI : MonoBehaviour
    {
        [SerializeField] private FloatingEffectItem prefab;
        [SerializeField] private GameObject prefab1;
        [SerializeField] private Transform parent;

        private void Awake()
        {
            GameEvent<FloatingEffectSignal>.Register(FloatingEffectSignal.OpenEffectKey, OnFloatingEffectOpen, this);
        }
        
        private void OnDestroy()
        {
            GameEvent<FloatingEffectSignal>.Unregister(FloatingEffectSignal.OpenEffectKey, OnFloatingEffectOpen, this);
        }

        private void OnFloatingEffectOpen(FloatingEffectSignal signal)
        {
            var item = GameManagerLucNN.ins.Rent(prefab1, parent).GetComponent<FloatingEffectItem>();
            item.StartMove(signal.position, signal.text, signal.icon);
        }
    }
}