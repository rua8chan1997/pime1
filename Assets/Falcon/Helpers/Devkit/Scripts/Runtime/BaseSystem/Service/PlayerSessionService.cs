/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-12
 */

using System;
using System.Threading;
using System.Threading.Tasks;

// ReSharper disable once CheckNamespace
namespace Falcon.Helpers.Devkit
{
    public class PlayerSessionService : ITerminal, IPioneer
    {
        public const string TOTAL_TIME_MODE = "USER_TOTAL_TIME";

        private readonly ITimeRepository _timeRepository;
        private DateTime _lastPause;

        public DateTime SessionStartTime { get; private set; }

        public TimeSpan TotalPlayTime ;

        public long FirstLogInMillis;

        public int ActiveDays;

        public int SessionId;

        public string SessionUid { get; } = Guid.NewGuid().ToString();


        public bool RetentionChanged;
        public TimeSpan TimeSinceLastPause => _timeRepository.UtcNow() - _lastPause;
        public TimeSpan SessionTime => _timeRepository.UtcNow() - SessionStartTime;

        public void OnPreContinue()
        {
            _lastPause = _timeRepository.UtcNow();
        }

        public void OnPostStop()
        {
            var currentSessionTime = TimeSinceLastPause;
        }
     
    }
}