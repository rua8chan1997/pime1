/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-12
 */

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Falcon.Helpers.Devkit;

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.RemoteConfig
{
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    public class FConfigController : MySingleton<FConfigController>
    {
        public string AbTestingString;
        public string RunningAbTesting;
        public Dictionary<string, object> Configs;
        public Dictionary<string, object> NonTestConfigs;
        public Dictionary<string, object> TestingConfigs;
        public Dictionary<string, bool> CampaignMeta;
        public Dictionary<string, object> ConfigEntries;
    }
}