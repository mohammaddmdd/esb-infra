using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.DnsHelper;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace ServiceBus.ApiGateway.Core.Business.Options
{
    public class RedisCacheConfigurations
    {
        public string Hosts { get; set; }
        public string Password { get; set; }
        public bool UseConnectionPool { get; set; }
        public bool RejectRequestWhenRedisIsDown { get; set; }
        public bool InitReddisConnectioPoolAtStartup { get; set; }
        public int ConnectionPoolMaxSize { get; set; }
        public int HealthCheckPeriodTimeInSeconds { get; set; }
        public int HealthCheckStartTimeInSeconds { get; set; }
        public bool UseManualLoadBalancedConnectionPool { get; set; }

        public void Set(RedisCacheConfigurations redisCache, ILogger logger)
        {
            Set(redisCache);
            Hosts = DnsToIpConvertor.Convert(redisCache.Hosts, logger);
        }

        public void Set(RedisCacheConfigurations redisCache)
        {
            Hosts = redisCache.Hosts;
            Password = redisCache.Password;
            UseConnectionPool = redisCache.UseConnectionPool;
            RejectRequestWhenRedisIsDown = redisCache.RejectRequestWhenRedisIsDown;
            InitReddisConnectioPoolAtStartup = redisCache.InitReddisConnectioPoolAtStartup;
            ConnectionPoolMaxSize = redisCache.ConnectionPoolMaxSize;
            HealthCheckPeriodTimeInSeconds = redisCache.HealthCheckPeriodTimeInSeconds;
            HealthCheckStartTimeInSeconds = redisCache.HealthCheckStartTimeInSeconds;
            UseManualLoadBalancedConnectionPool = redisCache.UseManualLoadBalancedConnectionPool;
        }
    }
}


