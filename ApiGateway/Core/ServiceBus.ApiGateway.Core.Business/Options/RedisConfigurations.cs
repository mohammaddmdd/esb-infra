using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.DnsHelper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Core.Business.Options
{
	public class RedisConfigurations
	{
		public int RefreshConnectionRetryCount { get; set; }
		public string Hosts { get; set; }
		public int ReconnectMinFrequency { get; set; }
		public int ReconnectErrorThreshold { get; set; }
		public bool UseCache { get; set; }
		public int SyncTimeout { get; set; }
		public int AsyncTimeout { get; set; }
		public int KeepAlive { get; set; }
		public int ConnectTimeout { get; set; }
		public int ConnectRetry { get; set; }
		public int Database { get; set; }
		public int ConfigCheckInterval { get; set; }
		public bool FillRedisOnInit { get; set; }
		public string Password { get; set; }
		public int LocalCacheExpiry { get; set; }
		public bool EnableLocalCache { get; set; }
		public bool UseConnectionPool { get; set; }
		public bool RejectRequestWhenRedisIsDown { get; set; }
		public bool InitReddisConnectioPoolAtStartup { get; set; }
		public int ConnectionPoolMaxSize { get; set; }
		public int HealthCheckPeriodTimeInSeconds { get; set; }
		public int HealthCheckStartTimeInSeconds { get; set; }
		public bool UseManualLoadBalancedConnectionPool { get; set; }
		public LogState LogState { get; set; } = LogState.Debug;

		public void Set(RedisConfigurations config, ILogger logger)
		{
			Set(config);
			Hosts = DnsToIpConvertor.Convert(config.Hosts, logger);
		}

		public void Set(RedisConfigurations redis)
		{
			RefreshConnectionRetryCount = redis.RefreshConnectionRetryCount;
			Hosts = redis.Hosts;
			ReconnectMinFrequency = redis.ReconnectMinFrequency;
			ReconnectErrorThreshold = redis.ReconnectErrorThreshold;
			UseCache = redis.UseCache;
			SyncTimeout = redis.SyncTimeout;
			AsyncTimeout = redis.AsyncTimeout;
			KeepAlive = redis.KeepAlive;
			ConnectTimeout = redis.ConnectTimeout;
			ConnectRetry = redis.ConnectRetry;
			Database = redis.Database;
			ConfigCheckInterval = redis.ConfigCheckInterval;
			FillRedisOnInit = redis.FillRedisOnInit;
			Password = redis.Password;
			LocalCacheExpiry = redis.LocalCacheExpiry;
			EnableLocalCache = redis.EnableLocalCache;
			UseConnectionPool = redis.UseConnectionPool;
			RejectRequestWhenRedisIsDown = redis.RejectRequestWhenRedisIsDown;
			InitReddisConnectioPoolAtStartup = redis.InitReddisConnectioPoolAtStartup;
			ConnectionPoolMaxSize = redis.ConnectionPoolMaxSize;
			HealthCheckPeriodTimeInSeconds = redis.HealthCheckPeriodTimeInSeconds;
			HealthCheckStartTimeInSeconds = redis.HealthCheckPeriodTimeInSeconds;
			UseManualLoadBalancedConnectionPool = redis.UseManualLoadBalancedConnectionPool;
			LogState = redis.LogState;
		}
	}
}
