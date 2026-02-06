//using Microsoft.Extensions.Logging;
//using ServiceBus.ApiGateway.Core.Business.Options;
//using ServiceBus.ApiGateway.Core.Infra.Cache;
//using StackExchange.Redis;
//using System;
//using System.Linq;
//using System.Threading;

//namespace ServiceBus.ApiGateway.Infra.Cache
//{
//    public class RedisCacheProvider : IRedisCacheProvider
//    {
//        private readonly ILogger<RedisCacheProvider> _logger;
//        private readonly RedisCacheConfigurations _redisCacheConfigurations;
//        private readonly RedisConfigurations _redisConfigurations;
//        private long _lastReconnectTicks = DateTimeOffset.MinValue.UtcTicks;
//        private DateTimeOffset _firstError = DateTimeOffset.MinValue;
//        private DateTimeOffset _previousError = DateTimeOffset.MinValue;
//        private object _reconnectLock = new object();
//        private ConfigurationOptions _redisConfig;
//        private TimeSpan _reconnectMinFrequency;
//        private TimeSpan _reconnectErrorThreshold;
//        private IDatabase _database;
//        private Lazy<ConnectionMultiplexer> _multiplexer;
//        private ConnectionMultiplexer _connection;

//        public RedisCacheProvider(ILogger<RedisCacheProvider> logger,  RedisConfigurations redisConfigurations, RedisCacheConfigurations redisCacheConfigurations = null)
//        {
//            _redisCacheConfigurations = redisCacheConfigurations;
//            _redisConfigurations = redisConfigurations;
//            _logger = logger;
//        }

//        public TimeSpan ReconnectMinFrequency { set => _reconnectMinFrequency = value; }
//        public TimeSpan ReconnectErrorThreshold { set => _reconnectErrorThreshold = value; }
//        public IDatabase Database => _database;

//        public void Initialize(string hosts, ConfigurationOptions config = null)
//        {
//            if (string.IsNullOrWhiteSpace(hosts))
//            {
//                _logger.LogError($@"RedisCache Hosts IsNullOrWhiteSpace in appSetting");
//                throw new ArgumentNullException(nameof(hosts));
//            }
//            if (config == null)
//            {
//                config = new ConfigurationOptions
//                {
//                    KeepAlive = _redisConfigurations.KeepAlive,
//                    AllowAdmin = true,
//                    AbortOnConnectFail = false,
//                    SyncTimeout = _redisConfigurations.SyncTimeout,
//                    AsyncTimeout = _redisConfigurations.AsyncTimeout,
//                    ConnectTimeout = _redisConfigurations.ConnectTimeout,
//                    ConnectRetry = _redisConfigurations.ConnectRetry,
//                    DefaultDatabase = _redisConfigurations.Database,
//                    ConfigCheckSeconds = _redisConfigurations.ConfigCheckInterval,
//                    Password = _redisCacheConfigurations.Password
//                };
//            }

//            var endPoints = hosts.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
//            endPoints.ForEach(x => config.EndPoints.Add(x));
//            _redisConfig = config;

//            _multiplexer = CreateMultiplexer();
//            _connection = _multiplexer.Value;
//            _database = _connection.GetDatabase();
//        }

//        public void RefreshConnection()
//        {
//            var utcNow = DateTimeOffset.UtcNow;
//            var previousTicks = Interlocked.Read(ref _lastReconnectTicks);
//            var previousReconnect = new DateTimeOffset(previousTicks, TimeSpan.Zero);
//            var elapsedSinceLastReconnect = utcNow - previousReconnect;

//            _logger.LogInformation($@"call RedisCache RefreshConnection previousTicks: {previousTicks} -- previousReconnect: {previousReconnect} -- elapsedSinceLastReconnect: {elapsedSinceLastReconnect}");

//            if (elapsedSinceLastReconnect > _reconnectMinFrequency)
//            {
//                lock (_reconnectLock)
//                {
//                    utcNow = DateTimeOffset.UtcNow;
//                    elapsedSinceLastReconnect = utcNow - previousReconnect;

//                    if (_firstError == DateTimeOffset.MinValue)
//                    {
//                        _firstError = utcNow;
//                        _previousError = utcNow;
//                        return;
//                    }

//                    if (elapsedSinceLastReconnect < _reconnectMinFrequency)
//                        return;

//                    var elapsedSinceFirstError = utcNow - _firstError;
//                    var elapsedSinceMostRecentError = utcNow - _previousError;
//                    var shouldReconnect = elapsedSinceFirstError >= _reconnectErrorThreshold && elapsedSinceMostRecentError <= _reconnectErrorThreshold;

//                    _logger.LogInformation($@"RedisCache shouldReconnect: {shouldReconnect} -- elapsedSinceFirstError: {elapsedSinceFirstError} -- elapsedSinceMostRecentError: {elapsedSinceMostRecentError} ");
//                    _previousError = utcNow;

//                    if (shouldReconnect)
//                    {
//                        _logger.LogDebug("Start Reconnect To RedisCache");
//                        try
//                        {
//                            CloseMultiplexer(_multiplexer);
//                            _multiplexer = CreateMultiplexer();
//                            _connection = _multiplexer.Value;
//                            _database = _connection.GetDatabase();
//                            _firstError = DateTimeOffset.MinValue;
//                            _previousError = DateTimeOffset.MinValue;
//                            Interlocked.Exchange(ref _lastReconnectTicks, utcNow.UtcTicks);
//                        }
//                        catch (Exception ex)
//                        {
//                            _logger.LogError(ex, "Exception in RedisCache RefreshConnection. " + ex.Message);
//                        }
//                    }
//                }
//            }
//            else
//                _logger.LogInformation($@"No Reconnect ReconnectMinFrequency bigger than elapsedSinceLastReconnect");

//        }

//        private Lazy<ConnectionMultiplexer> CreateMultiplexer()
//        {
//            return new Lazy<ConnectionMultiplexer>(() => ConnectionMultiplexer.Connect(_redisConfig));
//        }

//        private void CloseMultiplexer(Lazy<ConnectionMultiplexer> oldMultiplexer)
//        {
//            if (oldMultiplexer != null)
//            {
//                try
//                {
//                    oldMultiplexer.Value.Close();
//                    _logger.LogDebug("RedisCache oldMultiplexer Closed");
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "Exception in RedisCache CloseMultiplexer. " + ex.Message);
//                }
//            }
//        }
//    }
//}
