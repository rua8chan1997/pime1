/*
 * Author: quanph
 * Email: quanph@falcongames.com
 * Company: Falcon Games
 */
// 2025-06-11


using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Falcon.Helpers.Devkit;
using Falcon.Helpers.EventBus;
using Falcon.Modules.Core.BigData;
using UnityEditor;
using UnityEngine;

namespace Falcon.Modules.Level.Core
{
    public class FLevelManager : MySingleton<FLevelManager>
    {
        private const string SERVER_LEVEL_PATH = "/falcon/server_levels";
        private const string LEVEL_DATA_EXTENSION = ".data";
        private const string LEVEL_PARAM_EXTENSION = ".param";
        private const string LEVEL_DIFFICULTY_EXTENSION = ".difficulty";

        public const int LEVEL_DIFFICULTY_EASY = 0;
        public const int LEVEL_DIFFICULTY_HARD = 1;
        public const int LEVEL_DIFFICULTY_EXTREME = 2;

        public const string EVENT_BUS_LEVEL_START = "event_bus_level_start";
        public const string EVENT_BUS_LEVEL_READY  = "event_bus_level_ready";
        public const string EVENT_BUS_LEVEL_COMPLETE = "event_bus_level_complete";
        public const string EVENT_BUS_LEVEL_FAILED = "event_bus_level_failed";
        public const string EVENT_BUS_IAP_SUCCESS = "falcon.modules.iap.purchase_success";
        public const string EVENT_GET_LEVEL = "falcon.modules.core.gamedata.get_level";
        private IFLevelProvider _levelProvider;

        public FLevelManager(IFLevelProvider levelProvider)
        {
            _levelProvider = levelProvider;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void RegisterEventBus()
        {
        }

        public void SaveLevels(
            Dictionary<int, string> level2Data,
            Dictionary<int, string> level2Param,
            Dictionary<int, int> level2Difficulty)
        {
            if (level2Data != null)
            foreach (KeyValuePair<int, string> levelContent in level2Data)
            {
                
                int level = levelContent.Key;
                string content = levelContent.Value;
                Save(level, content, LEVEL_DATA_EXTENSION);
            }

            if (level2Param != null)
            foreach (KeyValuePair<int, string> param in level2Param)
            {
                int level = param.Key;
                string paramTxt = param.Value;
                Save(level, paramTxt, LEVEL_PARAM_EXTENSION);
            }

            if (level2Difficulty != null)
            foreach (KeyValuePair<int, int> difficulty in level2Difficulty)
            {
                int level = difficulty.Key;
                int levelDifficulty = difficulty.Value;
                Save(level, levelDifficulty, LEVEL_DIFFICULTY_EXTENSION);
            }
        }

        private void Save(int level, object content, string extension)
        {
            string folderPath = Application.persistentDataPath + SERVER_LEVEL_PATH;
            string fileName = level + extension;
            string fullPath = Path.Combine(folderPath, fileName);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            if (content is string && String.IsNullOrEmpty(content as string))
            {
                File.Delete(fullPath);
            }
            else
            {
                File.WriteAllText(fullPath, "" + content);
            }

        }

        public string GetLevelData(int level)
        {
            string filePath = GetFilePath(level, LEVEL_DATA_EXTENSION);
            if (File.Exists(filePath))
            {
                string levelData = File.ReadAllText(filePath);
                if (_levelProvider.IsValidLevelData(levelData))
                    return levelData;
            }

            try
            {
                return _levelProvider.GetLevelData(level);
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
                return "";
            }
            
        }

        public string GetLevelParam(int level)
        {
            string filePath = GetFilePath(level, LEVEL_PARAM_EXTENSION);
            if (File.Exists(filePath))
            {
                return File.ReadAllText(filePath);
            }
            else
            {
                try
                {
                    return _levelProvider.GetLevelParam(GetLevelData(level));
                }
                catch (Exception e)
                {
                    Debug.LogError(e);
                    return "";
                }
                  
            }
        }

        public int GetLevelDifficulty(int level)
        {
            string filePath = GetFilePath(level, LEVEL_DIFFICULTY_EXTENSION);
            if (File.Exists(filePath))
            {
                string content = File.ReadAllText(filePath);
                if (int.TryParse(content, out int difficulty))
                {
                    return difficulty;
                }
            }

            return LEVEL_DIFFICULTY_EASY;
        }

        private string GetFilePath(int level, string fileExtension)
        {
            string folderPath = Application.persistentDataPath + SERVER_LEVEL_PATH;
            string fileName = level + fileExtension;
            return Path.Combine(folderPath, fileName);
        }


        private string _currencyCode = "";
        private double _price = 0;
        public bool isTestingLevel = false;

        public void OnLevelReady()
        {
            //GameEvent<int>.Emit(EVENT_BUS_LEVEL_READY, level);
        }

        private String currentLevelParam = "";
        public void OnLevelStart(FParam param = null)
        {
            var level = 10;
            GameEvent<int>.Emit(EVENT_BUS_LEVEL_START, level);
            GameEvent<(string currencyCode, double price)>.Register(EVENT_BUS_IAP_SUCCESS, OnPurchaseSuccess, null);
            String levelData = GetLevelData(level);
        }

        public void OnLevelResult(bool win, int time, Dictionary<string, int> booster2Number, int score, int totalScore, int coinSpend, int numberBuyMoreTime, int numberMove, FParam param = null)
        {
            var level = 10;
            String levelData = GetLevelData(level);
            var numBooster = booster2Number != null ? booster2Number.Values.Sum() : 0;
            //event bus unregister
            GameEvent<(string currencyCode, double price)>.Unregister(EVENT_BUS_IAP_SUCCESS, OnPurchaseSuccess, null);
            if (String.IsNullOrEmpty(currentLevelParam))
                currentLevelParam = GetLevelParam(level);
        }
        
        
        private void OnPurchaseSuccess((string currencyCode, double price) obj)
        {
            _currencyCode = obj.currencyCode;
            _price += obj.price;
        }

        internal void ForcePlayLevel(string levelData)
        {
        }
        public int[] GetAllLevels()
        {
            string folderPath = Application.persistentDataPath + SERVER_LEVEL_PATH;
            if (!Directory.Exists(folderPath))
            {
                return new int[0];
            }

            var files = Directory.GetFiles(folderPath, "*" + LEVEL_DATA_EXTENSION);
            List<int> levels = new List<int>();
            foreach (var file in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(file);
                if (int.TryParse(fileName, out int level))
                {
                    levels.Add(level);
                }
            }
            return levels.OrderBy(l => l).ToArray();
        }
    }
}