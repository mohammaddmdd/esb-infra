using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.Cache;
using ServiceBus.ApiGateway.Business.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.ConnectionPools;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.Cache.CacheServices;
using ServiceBus.ApiGateway.Infra.Cache.MultipleConnection;
using ServiceBus.ApiGateway.Infra.Cache.SingleConnection;
using ServiceBus.ApiGateway.Infra.Cache.SingleConnection.RedisProviders;
using ServiceBus.ApiGateway.Infra.ConnectionPools;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;
using ServiceBus.ApiGateway.Infra.ConnectionPools.Factories;
using ServiceBus.ApiGateway.Infra.ConnectionPools.Multiplexers;
using StackExchange.Redis;
using System;
using System.Linq;

namespace ServiceBus.ApiGateway.Infra.Cache.Bootstrapper
{
    public class InfraAndDashboardCacheBootstrapper
    {
        public static void WireUp(IServiceCollection services, RedisConfigurations generalConfig)
        {
            services.AddScoped<IBackendCacheService, BackendCacheService>();

            if (!generalConfig.UseCache)
            {
                services.AddSingleton<IInfraCacheService, NullObjectCacheService>();
                return;
            }

            if (!generalConfig.UseConnectionPool)
            {
                services.AddSingleton <ISingleConnectionRedisProvider<IInfraCache>, InfraSingleConnectionRedisProvider>();
                services.AddSingleton<IInfraCacheService, InfraCacheServiceWithSingleConnecion>();
                return;
            }

            RegisterRedisConnectionPoolForInfra(services, generalConfig);
            services.AddSingleton<IInfraCacheService, InfraCacheServiceWithConnectionPool>();
        }

        #region private methods
        private static void RegisterRedisConnectionPoolForInfra(IServiceCollection services, RedisConfigurations generalConfig)
        {
            var config = GetConfigOprtionsForInfra(generalConfig);
            services.AddSingleton<IConnectionFactory<InfraConnectionMultiPlexer>>(sr =>
            {
                var logger = sr.GetService<ILogger<RedisConnectionFactory<InfraConnectionMultiPlexer>>>();
                return new RedisConnectionFactory<InfraConnectionMultiPlexer>(config, logger);
            });

            if (generalConfig.UseManualLoadBalancedConnectionPool)
                services.AddSingleton<ICustomLoadBalancer<InfraConnectionMultiPlexer>, NullObjectCustomLoadBalancer<InfraConnectionMultiPlexer>>();
            else
                services.AddSingleton<ICustomLoadBalancer<InfraConnectionMultiPlexer>, RedisCustomLoadBalancer<InfraConnectionMultiPlexer>>();

            ConnectionPoolConfig poolConfig = new ConnectionPoolConfig
            {
                PoolMaxSize = generalConfig.ConnectionPoolMaxSize,
                HealthCheckPeriodTimeInSeconds = generalConfig.HealthCheckPeriodTimeInSeconds,
                HealthCheckStartTimeInSeconds = generalConfig.HealthCheckStartTimeInSeconds
            };

            if (generalConfig.InitReddisConnectioPoolAtStartup)
            {
                services.AddSingleton<IConnectionPool<InfraConnectionMultiPlexer>>(sr =>
                {
                    var logger = sr.GetService<ILogger<LoadBalancedConnectionPoolWithInitAtStartup<InfraConnectionMultiPlexer>>>();
                    var factory = sr.GetService<IConnectionFactory<InfraConnectionMultiPlexer>>();
                    var loadBalanceer = sr.GetService<ICustomLoadBalancer<InfraConnectionMultiPlexer>>();

                    return new LoadBalancedConnectionPoolWithInitAtStartup<InfraConnectionMultiPlexer>
                        (poolConfig, factory, logger, loadBalanceer);
                });
            }
            else
            {
                services.AddSingleton<IConnectionPool<InfraConnectionMultiPlexer>>(sr =>
                {
                    var logger = sr.GetService<ILogger<LoadBalancedConnectionPoolWithInitWhenNeed<InfraConnectionMultiPlexer>>>();
                    var factory = sr.GetService<IConnectionFactory<InfraConnectionMultiPlexer>>();
                    var loadBalanceer = sr.GetService<ICustomLoadBalancer<InfraConnectionMultiPlexer>>();

                    return new LoadBalancedConnectionPoolWithInitWhenNeed<InfraConnectionMultiPlexer>
                        (poolConfig, factory, logger, loadBalanceer);
                });
            }
        }
        private static ConfigurationOptions GetConfigOprtionsForInfra(RedisConfigurations generalConfig)
        {
            if (string.IsNullOrWhiteSpace(generalConfig.Hosts))
            {
                throw new ArgumentNullException(nameof(generalConfig.Hosts));
            }

            var config = new ConfigurationOptions
            {
                KeepAlive = generalConfig.KeepAlive,
                AllowAdmin = true,
                AbortOnConnectFail = true,//true: to throw exception if can not connect to redis and specify if redis is down
                SyncTimeout = generalConfig.SyncTimeout,
                AsyncTimeout = generalConfig.AsyncTimeout,
                ConnectTimeout = generalConfig.ConnectTimeout,
                ConnectRetry = generalConfig.ConnectRetry,
                DefaultDatabase = generalConfig.Database,
                ConfigCheckSeconds = generalConfig.ConfigCheckInterval,
                Password = generalConfig.Password
            };

            var endPoints = generalConfig.Hosts.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            endPoints.ForEach(x => config.EndPoints.Add(x));

            return config;
        }
        #endregion
    }
}