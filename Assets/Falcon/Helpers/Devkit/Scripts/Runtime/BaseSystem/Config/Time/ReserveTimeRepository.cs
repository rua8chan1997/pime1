/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-10-21
 */
using System;
using System.Threading;
using System.Threading.Tasks;

// ReSharper disable once CheckNamespace
namespace Falcon.Helpers.Devkit
{
    public class ReserveTimeRepository : ITimeRepository
    {
        public async Task Init(CancellationToken cancellationToken = default)
        {
        }

        public long CurrentTimeMillis => (DateTimeOffset.UtcNow + LocalDiffDelta).ToUnixTimeMilliseconds();
        public TimeSpan LocalDiffDelta { get; private set; } = TimeSpan.Zero;
    }
}