/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-12
 */

using System;
using Falcon.Modules.Core.RemoteConfig;

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
    [Serializable]
    public class AnalyticConfig : IFalconConfig
    {
        public bool fCoreAnalyticShouldNotSendLogToServer;
        public bool fCoreAnalyticTesting;
        public string fCoreAnalyticTestingSingleUrl = "https://dwhapi-v2.data4game.com/fake/event-log-v2";
        public string fCoreAnalyticTestingBatchUrl = "https://dwhapi-v2.data4game.com/batch/fake/event-log-v2";
        public float fBatchLogSendSec = 15;
    }
}