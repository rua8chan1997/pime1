using System.Collections.Generic;
using UnityEngine;

namespace Game.TapFx
{
    public class TapFxSpawner : MonoBehaviour
    {
        [SerializeField] private TapFxConfig config;
        [SerializeField] private Transform fxParent;
        [SerializeField] private Camera uiCamera;

        private Queue<TapFx> availablePool;
        private List<TapFx> activePool;
        private RectTransform parentRectTransform;
        private Canvas parentCanvas;

        private void Awake()
        {
            availablePool = new Queue<TapFx>();
            activePool = new List<TapFx>();

            if (fxParent != null)
            {
                parentRectTransform = fxParent.GetComponent<RectTransform>();
                parentCanvas = fxParent.GetComponentInParent<Canvas>();
                
                if (uiCamera == null && parentCanvas != null && parentCanvas.renderMode == RenderMode.ScreenSpaceCamera)
                {
                    uiCamera = parentCanvas.worldCamera;
                }
            }

            InitializePool();
        }

        private void Update()
        {
            if (config == null || !config.IsEnabled)
            {
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                SpawnFxAtMousePosition();
            }
        }

        private void InitializePool()
        {
            if (config == null || config.FxPrefab == null)
            {
                return;
            }

            for (int i = 0; i < config.InitialPoolSize; i++)
            {
                CreateNewFx();
            }
        }

        private TapFx CreateNewFx()
        {
            GameObject fxObj = Instantiate(config.FxPrefab, fxParent);
            TapFx fx = fxObj.GetComponent<TapFx>();

            if (fx == null)
            {
                fx = fxObj.AddComponent<TapFx>();
            }

            fx.Init(ReturnToPool);
            fxObj.SetActive(false);
            availablePool.Enqueue(fx);

            return fx;
        }

        private void SpawnFxAtMousePosition()
        {
            if (parentRectTransform == null || config == null || config.FxPrefab == null)
            {
                return;
            }

            Vector2 localPoint;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRectTransform,
                Input.mousePosition,
                uiCamera,
                out localPoint))
            {
                TapFx fx = GetFxFromPool();
                if (fx != null)
                {
                    RectTransform fxRect = fx.GetComponent<RectTransform>();
                    if (fxRect != null)
                    {
                        fxRect.localPosition = localPoint + config.SpawnOffset;
                    }

                    fx.gameObject.SetActive(true);
                    fx.Play();
                    activePool.Add(fx);
                }
            }
        }

        private TapFx GetFxFromPool()
        {
            if (availablePool.Count == 0)
            {
                return CreateNewFx();
            }

            return availablePool.Dequeue();
        }

        private void ReturnToPool(TapFx fx)
        {
            if (fx == null)
            {
                return;
            }

            fx.gameObject.SetActive(false);
            activePool.Remove(fx);
            availablePool.Enqueue(fx);
        }
    }
}
