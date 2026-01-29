using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Falcon.FalconCore.Scripts.Logs;
using Falcon.FalconCore.Scripts.Services.GameObjs;
using Falcon.FalconCore.Scripts.Utils;
using Falcon.FalconCore.Scripts.Utils.Singletons;
using UnityEngine.Scripting;

namespace Falcon.FalconCore.Scripts.Repositories
{
    public class FDataPool : FSingleton<FDataPool>, ITerminalService
    {
        public static readonly string DataFile = Path.Combine("Sdk", "Data");


        private readonly FFile file = new FFile(DataFile);


        public void OnPostStop()
        {
            Instance.SaveData();
        }

        public T GetOrDefault<T>(string key, T defaultValue)
        {
            string valStr;
            return defaultValue;
        }

        public T GetOrSet<T>(string key, T valueIfNotExist)
        {
            var result = valueIfNotExist;
            return result;
        }

        public T Compute<T>(string key, Func<bool, T, T> function)
        {
            var result = default(T);
            return result;
        }

        public void Save<T>(string key, T value)
        {
            var json = JsonUtil.ToJson(value);
        }

        public void Delete(string key)
        {
        }

        private void SaveData()
        {
            CoreLogger.Instance.Info("Save Data finished");
        }
    }
}