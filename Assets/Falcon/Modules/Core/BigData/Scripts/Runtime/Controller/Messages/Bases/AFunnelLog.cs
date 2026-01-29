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
    public class AFunnelLog : AFalconLog
    {
        public FunnelParam param;
        public string funnelDay;

        [Preserve]
        protected AFunnelLog()
        {
        }

        public AFunnelLog(FunnelParam param)
        {
            this.param = param;
        }

        protected AFunnelLog(
            string funnelName, string action, int priority,
            int? currentLevel = null, FParam logParams = null
        )
        {
            if (logParams is FunnelParam funnelParam)
            {
                funnelParam.funnelName = funnelName;
                funnelParam.action = action;
                funnelParam.priority = priority;
                funnelParam.currentLevel = currentLevel;
                param = funnelParam;
            }
            else
            {
                param = new OldCodeSupportFunnelParam()
                {
                    funnelName = funnelName,
                    action = action,
                    priority = priority,
                    currentLevel = currentLevel,
                    extraMeta = logParams?.ToDictionary()
                };
            }

            //.Info($"{GetType().Name}:{param.ToJson()}");
            param.CorrectValues();
        }

        public override string Event => "f_sdk_funnel_data";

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