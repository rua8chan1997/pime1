/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-10-17
 */

using System;
using System.Collections.Generic;
using Falcon.Helpers.Devkit;
using UnityEngine.Scripting;

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
    [Serializable]
    public class FIoStatisticLog : AFalconLog
    {
        [FKey(Ignore = true)] public Dictionary<string, int> queuedCounts;
        [FKey(Ignore = true)] public Dictionary<string, int> sentCounts;

        [Preserve]
        public FIoStatisticLog()
        {
        }

        public FIoStatisticLog(Dictionary<string, int> queuedCounts, Dictionary<string, int> sentCounts)
        {
            this.queuedCounts = queuedCounts;
            this.sentCounts = sentCounts;
        }

        public override string Event => "f_sdk_io_statistic_data";

        public override Dictionary<string, object> ToDictionary()
        {
            var result = base.ToDictionary();
            
            foreach (var (key, value) in queuedCounts) 
                result.PutIfAbsent("logs_queued_of_" + key, value);
            
            foreach (var (key, value) in sentCounts) 
                result.PutIfAbsent("logs_sent_of_" + key, value);

            return result;
        }
    }
}