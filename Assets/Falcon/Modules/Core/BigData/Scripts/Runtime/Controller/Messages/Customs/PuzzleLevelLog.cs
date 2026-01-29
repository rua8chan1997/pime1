/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-11-26
 */
using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
    [Serializable]
    public class PuzzleLevelLog : FLevelLog
    {
        public int? score;
        public int? elo;
        public int? movesUsed;
        public Dictionary<string, int> boostersUsed;

        [Preserve]
        public PuzzleLevelLog()
        {
        }

        public PuzzleLevelLog(LevelParam param) : base(param)
        {
        }


        public PuzzleLevelLog(
            int currentLevel, string currentLevelId, string difficulty, 
            LevelStatus status, TimeSpan duration, Dictionary<string, int> boostersUsed = null, 
            int? score = null, int? elo = null, int? movesUsed = null, FParam param = null
        )
        {
            if (param is LevelParam @params)
            {
                @params.currentLevel = currentLevel;
                @params.difficulty = difficulty;
                @params.status = status;
                @params.duration = duration;
                @params.currentLevelId = currentLevelId;
                @params.wave = null;
                @params.boostersUsed = boostersUsed;
                @params.score = score;
                @params.elo = elo;
                @params.movesUsed = movesUsed;
                this.param = @params;
            }
            else
            {
                this.param = new OldCodeSupportLevelParam
                {
                    currentLevel = currentLevel,
                    difficulty = difficulty,
                    status = status,
                    duration = duration,
                    currentLevelId = currentLevelId,
                    wave = null,
                    boostersUsed = boostersUsed,
                    score = score,
                    elo = elo,
                    movesUsed = movesUsed,
                    extraMeta = param?.ToDictionary()
                };
            }
        }
    }
}