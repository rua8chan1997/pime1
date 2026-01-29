using Falcon.Helpers.Devkit;
using Falcon.Modules.Core.RemoteConfig;

// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
    public class AnalyticConfigService : MySingleton<AnalyticConfigService>, IConfigUpdatedReact
    {
        private readonly LazyVal<AnalyticConfig> _config;

        public bool ShouldNotSendLogToServer => _config.Value.fCoreAnalyticShouldNotSendLogToServer;
        public bool Testing => _config.Value.fCoreAnalyticTesting;
        public string TestingSingleUrl => _config.Value.fCoreAnalyticTestingSingleUrl;
        public string TestingBatchUrl => _config.Value.fCoreAnalyticTestingBatchUrl;
        public float BatchLogSendSec => _config.Value.fBatchLogSendSec;
        

        public void OnConfigUpdated()
        {
            _config.Reset();
        }
    }
}