/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-12
 */

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Falcon.Helpers.Devkit;

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
    [NoLazy]
    public class SessionCheckService : MySingleton<SessionCheckService>, IAppPauseLogGenerator, ISingletonServiceReady
    {
        private readonly IFPlayerSessionService _sessionService;
        private readonly ITimeRepository _timeRepository;

        public IEnumerable<IDataLog> GetLogsOnAppPause()
        {
            var currentSessionTime = _sessionService.TimeSinceLastPause;
            if (currentSessionTime.TotalSeconds < 5) yield break;
        }


        public void CheckRetention()
        {
        }

    }
}