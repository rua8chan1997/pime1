using System;
using System.Collections.Generic;
using UnityEngine;
namespace _1_An_Assets.Script.Utilities.Popup
{
    public class PopupsLoader : MonoBehaviour
    {
        private const string Prefix = "Popups/";

        private Dictionary<string, PopupBase> _cacheMappingPopup = new Dictionary<string, PopupBase>();
        
        #region Singleton

        private static event Action OnDestroyInstanceEvent;

        private static PopupsLoader instance;

        public static PopupsLoader Instance;

        public static bool IsNull => instance == null;

        public static int PopupShowing { get; set; } = 0;

        private void Awake()
        {
            if (IsNull)
            {
                instance = this;
            }
            else
            {
                if (this != instance)
                {
                    Destroy(this);
                }
            }
        }

        private void OnDestroy()
        {
            if (this == instance)
            {
                instance = null;
                OnDestroyInstanceEvent?.Invoke();
            }
        }

        #endregion

        public T LoadPopup<T>(string popupName) where T : PopupBase
        {
            if (_cacheMappingPopup.TryGetValue(popupName, out var value)) return value as T;

            var popupAsset = Resources.Load<T>(Prefix + popupName);

            if (popupAsset != null)
            {
                bool popupAssetActive = popupAsset.gameObject.activeSelf;
                if (popupAssetActive) popupAsset.gameObject.SetActive(false);

                var popup = Instantiate(popupAsset, transform);
                _cacheMappingPopup.Add(popupName, popup);

                if (popupAssetActive) popupAsset.gameObject.SetActive(true);

                Debug.Log($"<color=orange>[PopupsLoader]</color> Loaded {typeof(T)} \"{popupName}\" success!");

                return popup;
            }

            Debug.LogError($"Cannot load popup <color=#d9ff00>{popupName}</color>");
            return null;
        } 
    }
}
