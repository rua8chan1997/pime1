namespace Game.Gameplay.Utilities
{
    using System;
    using UnityEngine;

    public class FoodBoxSpawnService
    {
        public static FoodBoxSpawnService Instance { get; } = new FoodBoxSpawnService();

        private GameObject _foodBoxPrefab;
        private Transform _spawnRoot;
        private Canvas _canvas;

        public void Setup(GameObject foodBoxPrefab, Transform spawnRoot, Canvas canvas)
        {
            _foodBoxPrefab = foodBoxPrefab;
            _spawnRoot = spawnRoot;
            _canvas = canvas;
        }
        
        public FoodBox SpawnAtWorldPosition(Vector3 worldPosition, bool isAdsSlot = false, float duration = 0f, float delay = 0f, Action onComplete = null)
        {
            if (_spawnRoot == null || _foodBoxPrefab == null) return null;
            var pooled = GameManagerLucNN.ins.Rent(_foodBoxPrefab, _spawnRoot);
            if (pooled == null) return null;
            var foodBox = pooled.GetComponent<FoodBox>();
            if (foodBox == null) return null;
            foodBox.transform.SetParent(_spawnRoot);
            var localPosition = ConvertWorldToLocal(worldPosition);
            foodBox.transform.localPosition = localPosition;
            foodBox.transform.localScale = Vector3.one;
            foodBox.Reset();
            foodBox.ShowOnSpawnNew(localPosition, isAdsSlot: isAdsSlot, duration: duration, delay: delay, onComplete: onComplete);
            return foodBox;
        }

        private Vector3 ConvertWorldToLocal(Vector3 worldPosition)
        {
            if (_spawnRoot == null) return worldPosition;
            if (_spawnRoot is RectTransform rectTransform)
            {
                var camera = _canvas?.worldCamera ?? Camera.main;
                var screenPoint = camera != null
                    ? camera.WorldToScreenPoint(worldPosition)
                    : worldPosition;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, camera, out var localPoint))
                {
                    return localPoint;
                }
            }

            return _spawnRoot.InverseTransformPoint(worldPosition);
        }

        public void Return(FoodBox foodBox)
        {
            if (foodBox == null || foodBox.gameObject == null) return;
            foodBox.transform.SetParent(null);
            
            try
            {
                GameManagerLucNN.ins.Return(foodBox.gameObject);
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogWarning($"Failed to return food box to pool: {foodBox.gameObject.name}. Error: {e.Message}");
            }
        }
    }
}

