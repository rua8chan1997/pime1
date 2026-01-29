using System;
using System.Collections;
 
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Falcon.Helpers.UI
{
    public class LoadPrefabFromScene : MonoBehaviour
    {
        public bool isStartOnAwake = true;
        public string sceneName;
        public UnityEvent onLoaded;

        private void Awake()
        {
            if (!isStartOnAwake)
            {
                return;
            }

            Load();
        }

        public void Load()
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                return;
            }

            LoadPrefabCoroutineManager.Start(IELoadPopupFromScene(sceneName));
        }

        IEnumerator IELoadPopupFromScene(string popupName)
        {
            var asyncLoad = SceneManager.LoadSceneAsync(popupName, LoadSceneMode.Additive);
            if (asyncLoad == null) yield break;

            while (!asyncLoad.isDone) yield return new WaitForEndOfFrame();

            try
            {
                var scenePopup = SceneManager.GetSceneByName(popupName);
                var rootObjects = scenePopup.GetRootGameObjects();
                if (rootObjects != null && rootObjects.Length > 0)
                {
                    var prefab = rootObjects[0].transform;
                    prefab.SetParent(transform);
                    prefab.localPosition = Vector3.zero;
                    prefab.localScale = Vector3.one;
                    onLoaded?.Invoke();
                }
            }
            catch
            {
                Debug.LogWarning($"Load prefab from scene {popupName} failed!");
            }

            yield return new WaitForEndOfFrame();

            try
            {
                SceneManager.UnloadSceneAsync(popupName);
            }
            catch
            {
                Debug.LogWarning($"Unload scene {popupName} failed!");
            }
        }
        
    }
}