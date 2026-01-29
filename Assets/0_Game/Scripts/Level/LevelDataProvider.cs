using Falcon.Helpers.Devkit;
using Falcon.Modules.Level.Core;
using Game.Scripts.Level;
using Newtonsoft.Json;
using UnityEngine;
using LevelData = Game.Scripts.Level.LevelData;

namespace Game.Gameplay.Level
{
    [Primary]
    public class LevelDataProvider : IFLevelProvider
    {
        public string GetLevelData(int level)
        {
            var textAsset = Resources.Load<TextAsset>($"Level/Level_{level}");
            if (textAsset != null)
            {
                return textAsset.text;
            }

            return "{}";
        }

        public string GetLevelParam(string levelData)
        {
            try
            {
                var data = JsonConvert.DeserializeObject<LevelData>(levelData);
                var levelParams = new
                {
                    li = data.levelIndex,
                    t = data.levelType,
                    c = data.cooldown
                };
                return JsonConvert.SerializeObject(levelParams);
            }
            catch (System.Exception)
            {
                return "{}";
            }
        }

        public bool IsValidLevelData(string levelData)
        {
            if (string.IsNullOrEmpty(levelData))
                return false;
            
            try
            {
                JsonConvert.DeserializeObject<LevelData>(levelData);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
