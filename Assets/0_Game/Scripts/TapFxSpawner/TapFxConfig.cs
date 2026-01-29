using UnityEngine;

namespace Game.TapFx
{
    [CreateAssetMenu(fileName = "TapFxConfig", menuName = "Game/TapFx/Config")]
    public class TapFxConfig : ScriptableObject
    {
        [SerializeField] private bool isEnabled = true;
        [SerializeField] private GameObject fxPrefab;
        [SerializeField] private Vector2 spawnOffset = Vector2.zero;
        [SerializeField] private int initialPoolSize = 3;

        public bool IsEnabled => isEnabled;
        public GameObject FxPrefab => fxPrefab;
        public Vector2 SpawnOffset => spawnOffset;
        public int InitialPoolSize => initialPoolSize;
    }
}
