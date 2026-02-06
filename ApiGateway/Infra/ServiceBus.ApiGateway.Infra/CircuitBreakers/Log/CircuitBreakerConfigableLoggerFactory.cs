using Infrastructures.CircuitBreaker.Infra.Configs;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider.DependencyInjection;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;

namespace ServiceBus.ApiGateway.Infra.CircuitBreakers.Log
{
    public enum ConfigableLoggerType
    {
        Esb,
        Dashoard
    }

    public class CircuitBreakerConfigableLoggerFactory : ICircuitBreakerConfigableLoggerFactory
    {
        #region properties & constructors
        private readonly IScopedInstanceFactory _scopedInstanceFactory;
        private readonly NullObjectCircuitBreakerConfigableLogger _nullObjectInstance = new NullObjectCircuitBreakerConfigableLogger();
        private readonly ConfigableLoggerType _type;
        public CircuitBreakerConfigableLoggerFactory(IScopedInstanceFactory scopedInstanceFactory, ConfigableLoggerType type )
        {
            _scopedInstanceFactory = scopedInstanceFactory;
            _type = type;
        }
        #endregion

        public ICircuitBreakerConfigableLogger GetInstance<TLogger, T>() where TLogger : ICircuitBreakerConfigableLogger<T>
        {
            if(_type == ConfigableLoggerType.Dashoard)
                return _scopedInstanceFactory.Create<ICircuitBreakerConfigableLogger<T>>();

            if (SystemSettings.RequestManagerOptions.CircuitBreakerLogInfoActivation)
                return _scopedInstanceFactory.Create<ICircuitBreakerConfigableLogger<T>>();

            return _nullObjectInstance;
        }

    }
}
