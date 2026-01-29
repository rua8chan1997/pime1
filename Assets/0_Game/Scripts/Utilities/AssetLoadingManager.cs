namespace Game.Gameplay.Utilities
{
    using System.Collections.Generic;
    using Game.Scripts.Level;
    using Newtonsoft.Json;
    using UnityEngine;

    public class AssetLoadingManager
    {
        public static GameObject GetPrefab(string path) { return Resources.Load<GameObject>(path); }

        private static Dictionary<int, Sprite> spriteCache = new Dictionary<int, Sprite>();

        public static Sprite GetSprite(int itemId)
        {
            if (spriteCache.TryGetValue(itemId, out var sprite1))
                return sprite1;
            Sprite sprite = Resources.Load<Sprite>($"Items/item_{itemId}");
            spriteCache.Add(itemId, sprite);
            return sprite;
        }

        private static Dictionary<int, LevelData> levelDataCache = new Dictionary<int, LevelData>();

        public static LevelData GetLevelData(int levelId)
        {
            if (levelDataCache.TryGetValue(levelId, out var levelData))
                return levelData;
            var text = Resources.Load<TextAsset>("Levels/Level_" + levelId);
            levelData = JsonConvert.DeserializeObject<LevelData>(text.text);
            levelDataCache.Add(levelId, levelData);
            return levelData;
        }

        public static Sprite GetIconSprite(string iconName)
        {
            Sprite sprite = Resources.Load<Sprite>($"Icons/{iconName}");
            return sprite;
        }

        public static Sprite GetFeatureIconSprite(string featureName)
        {
            Sprite sprite = Resources.Load<Sprite>($"Features/{featureName}");
            return sprite;
        }

        public static Sprite GetFeatureTutSprite(string featureName)
        {
            Sprite sprite = Resources.Load<Sprite>($"FeatureTut/{featureName}");
            return sprite;
        }
    }
}