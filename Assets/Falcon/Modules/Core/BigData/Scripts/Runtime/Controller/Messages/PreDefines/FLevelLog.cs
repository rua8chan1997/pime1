/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-12
 */

using System;
using System.Collections.Generic;
using Falcon.Helpers.Devkit;
using UnityEngine.Scripting;
using UnityEngine.Serialization;

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
    [Serializable]
    public class FLevelLog : AFalconLog
    {
        public LevelParam param;
        public int failCount;
        public int playCount;

        [Preserve]
        public FLevelLog()
        {
        }

        public FLevelLog(LevelParam param)
        {
            this.param = param;
            //.Info($"{GetType().Name}:{this.param.ToJson()}");
            this.param.CorrectValues();
        }

        public FLevelLog(
            int currentLevel, string difficulty, LevelStatus status, TimeSpan duration,
            int? wave = null, FParam param = null
        )
        {
            if (param is LevelParam levelParam)
            {
                levelParam.currentLevel = currentLevel;
                levelParam.difficulty = difficulty;
                levelParam.status = status;
                levelParam.duration = duration;
                levelParam.wave = wave;
                this.param = levelParam;
            }
            else
            {
                this.param = new OldCodeSupportLevelParam
                {
                    currentLevel = currentLevel,
                    difficulty = difficulty,
                    status = status,
                    duration = duration,
                    wave = wave,
                    extraMeta = param?.ToDictionary()
                };
            }

            //.Info($"{GetType().Name}:{this.param.ToJson()}");
            this.param.CorrectValues();
        }

        public override string Event => "f_sdk_level_data";

        public override Dictionary<string, object> ToDictionary()
        {
            var result = base.ToDictionary();
            result.Remove(nameof(param));
            foreach (var (key, value) in param.ToDictionary())
                result.PutIfAbsentAndNotNull(key, value);
            return result;
        }
    }
}