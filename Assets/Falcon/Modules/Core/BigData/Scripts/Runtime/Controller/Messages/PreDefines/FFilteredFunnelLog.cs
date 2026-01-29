/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-12
 */

using System;
using Falcon.Helpers.Devkit;
using UnityEngine;
using UnityEngine.Scripting;

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
    [Serializable]
    public class FFilteredFunnelLog : AFunnelLog
    {

        [FKey(Ignore = true)]public bool logValid = true;

        [Preserve]
        public FFilteredFunnelLog()
        {
        }


        public override void Send()
        {
            if (logValid) base.Send();
        }
    }
}