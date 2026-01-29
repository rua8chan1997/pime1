/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-10-17
 */
using System;
using System.Threading;

// ReSharper disable once CheckNamespace
namespace Falcon.Helpers.Devkit
{
    public class MyLock
    {
        private readonly object _lockObj = new object();

    }

    public sealed class LockKey : IDisposable
    {
        private object _lockObj;

        internal LockKey(object lockObj)
        {
            _lockObj = lockObj;
        }

        public void Dispose()
        {
            if (_lockObj == null) return;
            Monitor.Exit(_lockObj);
            _lockObj = null;
        }
    }
}