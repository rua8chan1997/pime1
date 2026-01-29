/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2026-01-08
 */
using System;
using System.Collections.Generic;
using System.Linq;
using Falcon.Helpers.Devkit;
using JetBrains.Annotations;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
    [Serializable]
    public class LevelParam : FParam
    {
        public int currentLevel;
        [NotNull]public string difficulty = UNKNOWN;
        public LevelStatus status;
        public TimeSpan duration;

        [FKey(RemoveIfNull = true)] [CanBeNull]
        public string currentLevelId;
        [FKey(RemoveIfNull = true)] public int? elo;
        [FKey(RemoveIfNull = true)] public int? movesUsed;
        [FKey(RemoveIfNull = true)] public int? score;
        [FKey(RemoveIfNull = true)] public int? wave;
        [FKey(RemoveIfNull = true)] [CanBeNull]
        public Dictionary<string, int> boostersUsed;
        
        [FKey(Ignore = true)] public bool autoCorrectStatus;

        public override void CorrectValues()
        {
            currentLevel = CheckNumberNonNegative(currentLevel, "currentLevel");
            difficulty = CheckNonBlank(difficulty, "difficulty");
            duration = CheckTimeSpanNonNegative(duration, "duration");
            wave = CheckNumberNonNegative(wave, "wave");
            score = CheckNumberNonNegative(score, "score");
            elo = CheckNumberNonNegative(elo, "elo");
            movesUsed = CheckNumberNonNegative(movesUsed, "movesUsed");

            if(autoCorrectStatus)
            {
                switch (status)
                {
                    case LevelStatus.ReplayStart:
                        status = LevelStatus.Start;
                        break;
                    case LevelStatus.ReplayPass:
                        status = LevelStatus.Pass;
                        break;
                    case LevelStatus.ReplayFail:
                        status = LevelStatus.Fail;
                        break;
                    default:
                        break;
                }
            }

            if (boostersUsed == null) return;
            foreach (var (key, value) in boostersUsed.ToList().Where(e => e.Value < 0))
            {
                Debug.LogError(
                    $"Dwh Log invalid field: the value of booster {key} of {GetType().Name.Substring(3)} must be non-negative, input value '{value}'");
                boostersUsed.Remove(key);
            }
        }

        public override Dictionary<string, object> ToDictionary()
        {
            return base.ToDictionary().Put(nameof(duration), (long)duration.TotalSeconds);
        }
        
        
        public virtual string LevelId => currentLevel + "_Difficulty_" + difficulty;
    }

    [Serializable]
    public class OldCodeSupportLevelParam : LevelParam
    {
        [FKey(RemoveIfNull = true)] [CanBeNull]
        public Dictionary<string, object> extraMeta = null;

        public override Dictionary<string, object> ToDictionary()
        {
            var dictionary = base.ToDictionary();
            dictionary.Remove(nameof(extraMeta));
            if (extraMeta == null) return dictionary;

            foreach (var (key, value) in extraMeta) dictionary.PutIfAbsentAndNotNull(key, value);
            return dictionary;
        }
    }
}