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

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
    [Serializable]
    public class FAdLog : AFalconLog
    {
        public int typeCount;
        public AdParam param;
        public double? adLtv;

        [Preserve]
        public FAdLog()
        {
        }

        public FAdLog(AdParam param)
        {
            param.CorrectValues();
            this.param = param;
        }

        public FAdLog(AdType type, string adWhere, string adPrecision, string adCountry, double adRev,
            string adNetwork, string adMediation, int? currentLevel = null, FParam param = null)
        {
            if (param is AdParam adParam)
            {
                adParam.type = type;
                adParam.adWhere = adWhere;
                adParam.adPrecision = adPrecision;
                adParam.adCountry = adCountry;
                adParam.adRev = adRev;
                adParam.adNetwork = adNetwork;
                adParam.adMediation = adMediation;
                adParam.currentLevel = currentLevel;
                this.param = adParam;
            }
            else
            {
                this.param = new OldCodeSupportAdParam
                {
                    type = type,
                    adWhere = adWhere,
                    adPrecision = adPrecision,
                    adCountry = adCountry,
                    adRev = adRev,
                    adNetwork = adNetwork,
                    adMediation = adMediation,
                    currentLevel = currentLevel,
                    extraMeta = param?.ToDictionary()
                };
            }

            //.Info($"{GetType().Name}:{this.param.ToJson()}");
            this.param.CorrectValues();
        }

        public override string Event => "f_sdk_ads_data";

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