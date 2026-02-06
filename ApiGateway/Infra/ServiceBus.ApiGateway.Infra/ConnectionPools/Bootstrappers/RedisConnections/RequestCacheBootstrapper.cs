using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.Cache;
using ServiceBus.ApiGateway.Business.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;
using ServiceBus.ApiGateway.Core.Business.ConnectionPools;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.Cache.MultipleConnection;
using ServiceBus.ApiGateway.Infra.Cache.SingleConnection;
using ServiceBus.ApiGateway.Infra.Cache.SingleConnection.RedisProviders;
using ServiceBus.ApiGateway.Infra.ConnectionPools;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;
using ServiceBus.ApiGateway.Infra.ConnectionPools.Factories;
using ServiceBus.ApiGateway.Infra.ConnectionPools.Multiplexers;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using StackExchange.Redis;
using System;
using System.Linq;

namespace ServiceBus.ApiGateway.Infra.Cache.Bootstrapper
{
    public class RequestCacheBootstrapper
    {
        public static void WireUp(IServiceCollection services, RedisConfigurations generalConfig, RedisCacheConfigurations serviceConfig, bool fromDashboard = false)
        {
            if (!fromDashboard)
            {
                if (!SystemSettings.RequestManagerOptions.EsbEnableCaching)
                {
                    services.AddSingleton<ISingleConnectionRedisProvider<IRequestCache>, NullObjectRedisProvider<IRequestCache>>();
                    RegisterRequestCache(services, generalConfig, serviceConfig, fromDashboard);
                    return;
                }
            }
            else
            {
                services.AddSingleton<ISingleConnectionRedisProvider<IRequestCache>, RequestSingleConnectionRedisProvider>();
                RegisterRequestCache(services, generalConfig, serviceConfig, fromDashboard);
                return;
            }

            var sr = services.BuildServiceProvider();
            var logger = sr.GetService<ILogger<RequestCacheBootstrapper>>();
            logger.LogInformation($"Request Redis - useConnection : {serviceConfig.UseConnectionPool}");

            if (!serviceConfig.UseConnectionPool)
            {
                services.AddSingleton<ISingleConnectionRedisProvider<IRequestCache>, RequestSingleConnectionRedisProvider>();
                services.AddSingleton<RequestCacheServiceWithSingleConnection>();
                services.AddScoped<IRequestCacheService, RequestCacheServiceWith_WithSingleConnection_Decorator>();
                services.AddScoped<IRequestCacheServiceTimeCalculator, RequestCacheServiceTimeCalculator>();
                logger.LogInformation($"Request Redis - RequestCacheServiceWithSingleConnection");

                return;
            }

            RegisterRedisConnectionPoolForInServices(services, generalConfig, serviceConfig);
            services.AddSingleton<RequestCacheServiceWithConnectionPool>();
            services.AddScoped<IRequestCacheService, RequestCacheService_WithConnectionPool_Decorator>();
            services.AddScoped<IRequestCacheServiceTimeCalculator, RequestCacheServiceTimeCalculator>();
            logger.LogInformation($"Request Redis - RequestCacheServiceWithConnectionPool");
        }

        private static void RegisterRequestCache(IServiceCollection services, RedisConfigurations generalConfig, RedisCacheConfigurations serviceConfig, bool fromDashboard = false)
        {
            //services.AddSingleton<IRequestCacheService, RequestCacheServiceWithSingleConnection>();
            services.AddSingleton<RequestCacheServiceWithSingleConnection>(sr =>
            {
                var logger = sr.GetService<ILogger<RequestCacheServiceWithSingleConnection>>();
                var redisCacheProvider = sr.GetService<ISingleConnectionRedisProvider<IRequestCache>>();

                var nodeControlManager = sr.GetService<NodeControlManager>();
                return new RequestCacheServiceWithSingleConnection(logger, serviceConfig, generalConfig, redisCacheProvider, nodeControlManager, fromDashboard);
            });

            services.AddScoped<IRequestCacheService, RequestCacheServiceWith_WithSingleConnection_Decorator>();
            services.AddScoped<IRequestCacheServiceTimeCalculator, RequestCacheServiceTimeCalculator>();
        }

        #region private methods
        private static void RegisterRedisConnectionPoolForInServices(IServiceCollection services, RedisConfigurations generalConfig, RedisCacheConfigurations serviceConfig)
        {
            var config = GetConfig(generalConfig, serviceConfig);
            services.AddSingleton<IConnectionFactory<ServiceConnectionMultiPlexer>>(sr =>
            {
                var logger = sr.GetService<ILogger<RedisConnectionFactory<ServiceConnectionMultiPlexer>>>();
				return new RedisConnectionFactory<ServiceConnectionMultiPlexer>(config, logger);
            });

            if (serviceConfig.UseManualLoadBalancedConnectionPool)
                services.AddSingleton<ICustomLoadBalancer<ServiceConnectionMultiPlexer>, NullObjectCustomLoadBalancer<ServiceConnectionMultiPlexer>>();

            else
                services.AddSingleton<ICustomLoadBalancer<ServiceConnectionMultiPlexer>, RedisCustomLoadBalancer<ServiceConnectionMultiPlexer>>();

            ConnectionPoolConfig poolConfig = new ConnectionPoolConfig
            {
                PoolMaxSize = serviceConfig.ConnectionPoolMaxSize,
                HealthCheckPeriodTimeInSeconds = serviceConfig.HealthCheckPeriodTimeInSeconds,
                HealthCheckStartTimeInSeconds = serviceConfig.HealthCheckStartTimeInSeconds
            };

            if (serviceConfig.InitReddisConnectioPoolAtStartup)
            {
                services.AddSingleton<IConnectionPool<ServiceConnectionMultiPlexer>>(sr =>
                {
                    var logger = sr.GetService<ILogger<LoadBalancedConnectionPoolWithInitAtStartup<ServiceConnectionMultiPlexer>>>();
                    var factory = sr.GetService<IConnectionFactory<ServiceConnectionMultiPlexer>>();
                    var loadBalancer = sr.GetService<ICustomLoadBalancer<ServiceConnectionMultiPlexer>>();

                    return new LoadBalancedConnectionPoolWithInitAtStartup<ServiceConnectionMultiPlexer>
                        (poolConfig, factory, logger, loadBalancer);
                });
            }
            else
            {
                services.AddSingleton<IConnectionPool<ServiceConnectionMultiPlexer>>(sr =>
                {
                    var logger = sr.GetService<ILogger<LoadBalancedConnectionPoolWithInitWhenNeed<ServiceConnectionMultiPlexer>>>();
                    var factory = sr.GetService<IConnectionFactory<ServiceConnectionMultiPlexer>>();
                    var loadBalancer = sr.GetService<ICustomLoadBalancer<ServiceConnectionMultiPlexer>>();

                    return new LoadBalancedConnectionPoolWithInitWhenNeed<ServiceConnectionMultiPlexer>
                    (poolConfig, factory, logger, loadBalancer);
                });
            }
        }

        private static ConfigurationOptions GetConfig(RedisConfigurations generalConfig, RedisCacheConfigurations serviceConfig)
        {
            if (string.IsNullOrWhiteSpace(serviceConfig.Hosts))
                throw new ArgumentNullException(nameof(generalConfig.Hosts));

            var config = new ConfigurationOptions
            {
                KeepAlive = generalConfig.KeepAlive,
                AllowAdmin = true,
                AbortOnConnectFail = true,//true: to throw exception if can not connect to redis. it specifies that redis is down
                SyncTimeout = generalConfig.SyncTimeout,
                AsyncTimeout = generalConfig.AsyncTimeout,
                ConnectTimeout = generalConfig.ConnectTimeout,
                ConnectRetry = generalConfig.ConnectRetry,
                DefaultDatabase = generalConfig.Database,
                ConfigCheckSeconds = generalConfig.ConfigCheckInterval,
                Password = serviceConfig.Password
            };

            var endPoints = serviceConfig.Hosts.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            endPoints.ForEach(x => config.EndPoints.Add(x));

            return config;
        }

        #endregion
    }
}