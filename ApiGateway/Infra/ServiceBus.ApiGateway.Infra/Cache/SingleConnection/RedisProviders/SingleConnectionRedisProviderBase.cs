using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using StackExchange.Redis;
using System;
using System.Linq;
using System.Threading;

namespace ServiceBus.ApiGateway.Infra.Cache.SingleConnection.RedisProviders
{
    public abstract class SingleConnectionRedisProviderBase<T> : ISingleConnectionRedisProvider<T> where T : ICacheType
    {
        private readonly ILogger _logger;
		private long _lastReconnectTicks = DateTimeOffset.MinValue.UtcTicks;
        private DateTimeOffset _firstError = DateTimeOffset.MinValue;
        private DateTimeOffset _previousError = DateTimeOffset.MinValue;
        private object _reconnectLock = new object();
        private ConfigurationOptions _redisConfig;
        private TimeSpan _reconnectMinFrequency;
        private TimeSpan _reconnectErrorThreshold;
        private IDatabase _database;
        private Lazy<ConnectionMultiplexer> _multiplexer;
        private ConnectionMultiplexer _connection;

        protected SingleConnectionRedisProviderBase(ILogger logger)
        {
            _logger = logger;
		}

        public TimeSpan ReconnectMinFrequency { set => _reconnectMinFrequency = value; }
        public TimeSpan ReconnectErrorThreshold { set => _reconnectErrorThreshold = value; }
        public IDatabase Database => _database;

        public void Initialize(string hosts, ConfigurationOptions config = null)
        {
            if (string.IsNullOrWhiteSpace(hosts))
            {
                _logger.LogError($@"Redis Hosts IsNullOrWhiteSpace in appSetting");
                throw new ArgumentNullException(nameof(hosts));
            }
            if (config == null)
                config = CreateConfigurationOptions();

            var endPoints = hosts.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            endPoints.ForEach(x => config.EndPoints.Add(x));
            _redisConfig = config;
            _multiplexer = CreateMultiplexer();
            _connection = _multiplexer.Value;
			ObservabilityHelper.AddRedisConnection(_connection);
			_database = _connection.GetDatabase();
            RefreshConnection();
        }

        protected abstract ConfigurationOptions CreateConfigurationOptions();

        public void RefreshConnection()
        {
            var utcNow = DateTimeOffset.UtcNow;
            var previousTicks = Interlocked.Read(ref _lastReconnectTicks);
            var previousReconnect = new DateTimeOffset(previousTicks, TimeSpan.Zero);
            var elapsedSinceLastReconnect = utcNow - previousReconnect;

            _logger.LogInformation($@"call Redis RefreshConnection previousTicks: {previousTicks} -- previousReconnect: {previousReconnect} -- elapsedSinceLastReconnect: {elapsedSinceLastReconnect}");

            if (elapsedSinceLastReconnect > _reconnectMinFrequency)
            {
                lock (_reconnectLock)
                {
                    utcNow = DateTimeOffset.UtcNow;
                    previousTicks = Interlocked.Read(ref _lastReconnectTicks);
                    previousReconnect = new DateTimeOffset(previousTicks, TimeSpan.Zero);                    
                    elapsedSinceLastReconnect = utcNow - previousReconnect;

                    if (_firstError == DateTimeOffset.MinValue)
                    {
                        _firstError = utcNow;
                        _previousError = utcNow;
                        return;
                    }

                    if (elapsedSinceLastReconnect < _reconnectMinFrequency)
                        return;

                    var elapsedSinceFirstError = utcNow - _firstError;
                    var elapsedSinceMostRecentError = utcNow - _previousError;
                    var shouldReconnect = elapsedSinceFirstError >= _reconnectErrorThreshold && elapsedSinceMostRecentError <= _reconnectErrorThreshold;

                    _logger.LogInformation($@"Redis shouldReconnect: {shouldReconnect}=({elapsedSinceFirstError >= _reconnectErrorThreshold} && {elapsedSinceMostRecentError <= _reconnectErrorThreshold}) -- reconnectErrorThreshold: {_reconnectErrorThreshold}-- elapsedSinceFirstError: {elapsedSinceFirstError} -- elapsedSinceMostRecentError: {elapsedSinceMostRecentError}");
                    _previousError = utcNow;

                    try
                    {
                        _logger.LogInformation("Start Reconnect To Redis");
                        CloseMultiplexer(_multiplexer);
                        _multiplexer = CreateMultiplexer();
						_connection = _multiplexer.Value;
						ObservabilityHelper.AddRedisConnection(_connection);
						_database = _connection.GetDatabase();
                        _firstError = DateTimeOffset.MinValue;
                        _previousError = DateTimeOffset.MinValue;
                        Interlocked.Exchange(ref _lastReconnectTicks, utcNow.UtcTicks);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Exception in Redis RefreshConnection. " + ex.Message);
                    }
                }
            }
            else
                _logger.LogInformation($@"No Reconnect ReconnectMinFrequency bigger than elapsedSinceLastReconnect");

        }

        private Lazy<ConnectionMultiplexer> CreateMultiplexer()
        {
            return new Lazy<ConnectionMultiplexer>(() => ConnectionMultiplexer.Connect(_redisConfig));
        }

        private void CloseMultiplexer(Lazy<ConnectionMultiplexer> oldMultiplexer)
        {
            if (oldMultiplexer != null)
            {
                try
                {
                    oldMultiplexer.Value.Close();
                    _logger.LogDebug("Redis oldMultiplexer Closed");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception in Redis CloseMultiplexer. " + ex.Message);
                }
            }
        }
    }
}
