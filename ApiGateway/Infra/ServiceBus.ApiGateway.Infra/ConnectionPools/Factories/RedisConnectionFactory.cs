using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.Infra.ConnectionPools.Multiplexers;
using StackExchange.Redis;

namespace ServiceBus.ApiGateway.Infra.ConnectionPools.Factories
{
	public class RedisConnectionFactory<T> : IConnectionFactory<T> where T : ConnectionMultiplexerWrapper, new()
    {
        #region properties & constructors
        protected ConfigurationOptions RedisConfig;
        private readonly ILogger<RedisConnectionFactory<T>> _logger;

		public RedisConnectionFactory(ConfigurationOptions redisConfig, ILogger<RedisConnectionFactory<T>> logger)
        {
            RedisConfig = redisConfig;
            _logger = logger;
			//_healthCheck = healthCheck;
		}
        #endregion

        public T Create()
        {
            try
            {
                return CreateInstance();
            }
            catch (Exception ex) //when (ex is RedisTimeoutException || ex is RedisConnectionException)
            {
                _logger.LogError(ex, $"Error Create Redis Connection - {ex.Message}");
                return default;
            }
        }

        public T RenewIfNotInValidState(T pooledConnection)
        {
            if (pooledConnection == null || pooledConnection.Multiplexer == null)
                return Create();
            
            if (!pooledConnection.Multiplexer.IsConnected)
            {
                pooledConnection.Dispose();
                return Create();
            }

            return pooledConnection;
        }

        protected virtual T CreateInstance()
        {
            var multiplexer = ConnectionMultiplexer.Connect(RedisConfig);

			ObservabilityHelper.AddRedisConnection(multiplexer);

			return new T() { Multiplexer = multiplexer };
        }

    }
}