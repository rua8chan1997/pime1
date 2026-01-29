using System;
using System.Threading.Tasks;
 
using UnityEngine;

namespace Falcon.Helpers.UI
{
    public class LoadPrefabFromAddressable : MonoBehaviour
    {
        public bool loadOnAwake = false;
        public string path;

        public Vector2 anchorPos = Vector2.zero;
        public float localScale = 1f;

        public Action onLoadCompleted;
        public GameObject Prefab => _prefab;

        private GameObject _prefab;

        private void Awake()
        {
            if (loadOnAwake) Load();
        }

        private void OnDestroy()
        {
            Unload();
        }

        private async Task LoadPrefabAsync(string pathName)
        {
          
        }

        public void Load(string pathName)
        {
            if (_prefab != null || string.IsNullOrEmpty(pathName))
                return;

            path = pathName;

            _ = LoadPrefabAsync(pathName);
        }

        public void Load()
        {
            if (!string.IsNullOrEmpty(path)) Load(path);
        }

        public void Unload()
        {

            if (_prefab != null)
            {
                Debug.Log($"Released Addressable: {gameObject.name} + {_prefab.name}");
            }
            else
            {
                Debug.Log($"Released Addressable: {gameObject.name}");
            }

            if (_prefab != null)
            {
                Destroy(_prefab);
                _prefab = null;
            }
        }
    }
}
