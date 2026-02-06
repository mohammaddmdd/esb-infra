using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers
{
    public class CircuitBreakerConfigurations
    {
        public bool Active { get; set; }
        public int FailureTreshhold { get; set; }
        public int TimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds { get; set; }
        public List<int> FailureHttpStatusCodes { get; set; }
        public string FailureHttpStatusCodesStr { get; set; }
        public bool UseConnectionPool { get; set; }

        //public bool ActiveMediatorInAllApis { get; set; } = false;
        //public long RefreshFromCacheTime { get; set; }
        //public bool UseLocalCacheAsMainCache { get; set; }

        public void Set(CircuitBreakerConfigurations circuitBreakerConfigurations)
        {
            Active = circuitBreakerConfigurations.Active;
            FailureTreshhold = circuitBreakerConfigurations.FailureTreshhold;
            FailureHttpStatusCodes = circuitBreakerConfigurations.FailureHttpStatusCodes;
            FailureHttpStatusCodesStr = circuitBreakerConfigurations.FailureHttpStatusCodesStr;
            UseConnectionPool = circuitBreakerConfigurations.UseConnectionPool;
            TimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds = circuitBreakerConfigurations.TimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds;
        }
    }
}
