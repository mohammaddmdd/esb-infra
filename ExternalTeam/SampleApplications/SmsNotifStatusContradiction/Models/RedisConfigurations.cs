using Microsoft.Extensions.Configuration;
using System.Net.Security;

namespace SmsNotifStatusContradiction.Models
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

        public static RedisConfigurations Create(IConfigurationSection redisConfiguration)
        {
            var data = new RedisConfigurations
            {
                AsyncTimeout = int.Parse(redisConfiguration.GetSection("AsyncTimeout").Value),
                UseCache = Convert.ToBoolean(redisConfiguration.GetSection("UseCache").Value),
                FillRedisOnInit = Convert.ToBoolean(redisConfiguration.GetSection("FillRedisOnInit").Value),
                RefreshConnectionRetryCount = int.Parse(redisConfiguration.GetSection("RefreshConnectionRetryCount").Value),
                Hosts = redisConfiguration.GetSection("Hosts").Value,
                ReconnectMinFrequency = int.Parse(redisConfiguration.GetSection("ReconnectMinFrequency").Value),
                ReconnectErrorThreshold = int.Parse(redisConfiguration.GetSection("ReconnectErrorThreshold").Value),
                SyncTimeout = int.Parse(redisConfiguration.GetSection("SyncTimeout").Value),
                KeepAlive = int.Parse(redisConfiguration.GetSection("KeepAlive").Value),
                ConnectTimeout = int.Parse(redisConfiguration.GetSection("ConnectTimeout").Value),
                ConnectRetry = int.Parse(redisConfiguration.GetSection("ConnectRetry").Value),
                Database = int.Parse(redisConfiguration.GetSection("Database").Value),
                ConfigCheckInterval = int.Parse(redisConfiguration.GetSection("ConfigCheckInterval").Value),
                Password = redisConfiguration.GetSection("Password").Value,
                LocalCacheExpiry = int.Parse(redisConfiguration.GetSection("LocalCacheExpiry").Value),
                EnableLocalCache = Convert.ToBoolean(redisConfiguration.GetSection("EnableLocalCache").Value),
                UseConnectionPool = Convert.ToBoolean(redisConfiguration.GetSection("UseConnectionPool").Value),
                RejectRequestWhenRedisIsDown = Convert.ToBoolean(redisConfiguration.GetSection("RejectRequestWhenRedisIsDown").Value),
                InitReddisConnectioPoolAtStartup = Convert.ToBoolean(redisConfiguration.GetSection("InitReddisConnectioPoolAtStartup").Value),
                ConnectionPoolMaxSize = int.Parse(redisConfiguration.GetSection("ConnectionPoolMaxSize").Value),
                HealthCheckStartTimeInSeconds = int.Parse(redisConfiguration.GetSection("HealthCheckStartTimeInSeconds").Value),
                HealthCheckPeriodTimeInSeconds = int.Parse(redisConfiguration.GetSection("HealthCheckPeriodTimeInSeconds").Value),
                UseManualLoadBalancedConnectionPool = Convert.ToBoolean(redisConfiguration.GetSection("UseManualLoadBalancedConnectionPool").Value)
            };
            return data;
        }
    }
}
