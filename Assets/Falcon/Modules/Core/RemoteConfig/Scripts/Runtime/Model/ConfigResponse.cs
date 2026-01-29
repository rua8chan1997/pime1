using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Scripting;

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.RemoteConfig
{
    [Serializable]
    public class ConfigResponse
    {
        public string runningAbTesting;

        public string[] abTestingFields;

        public Dictionary<string, bool> campaignMeta;

        public Dictionary<string, object> configs;

        public Dictionary<string, bool> CampaignMeta => campaignMeta ??= new Dictionary<string, bool>();
        public Dictionary<string, object> Configs => configs ??= new Dictionary<string, object>();

        [Preserve]
        public ConfigResponse()
        {
        }

        public Dictionary<string, object> TestingConfigs()
        {
            var result = new Dictionary<string, object>();

            return result;
        }

        public Dictionary<string, object> NonTestConfigs()
        {
            var result = new Dictionary<string, object>();

            return result;
        }
    }
}