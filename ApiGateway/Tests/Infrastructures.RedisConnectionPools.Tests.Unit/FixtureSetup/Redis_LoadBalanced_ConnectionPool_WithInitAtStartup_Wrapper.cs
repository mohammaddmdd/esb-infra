using FakeItEasy;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Infra.Cache;
using ServiceBus.ApiGateway.Infra.ConnectionPools;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;
using ServiceBus.ApiGateway.Infra.ConnectionPools.Multiplexers;
using System;
using System.Data;
using System.Linq;

namespace Infrastructures.RedisConnectionPools.Tests.Unit.Redis_LoadBalanced_ConnectionPool_WithInitAtStartup
{
    internal class Redis_LoadBalanced_ConnectionPool_WithInitAtStartup_Wrapper<T>
        : LoadBalancedConnectionPoolWithInitAtStartup<T> where T : ConnectionMultiplexerWrapper
    {
        public Redis_LoadBalanced_ConnectionPool_WithInitAtStartup_Wrapper(ConnectionPoolConfig config, IConnectionFactory<T> connectionFactory,
            ILogger<LoadBalancedConnectionPoolWithInitAtStartup<T>> logger, ICustomLoadBalancer<T> customLoadBalancer)
            : base(config, connectionFactory, logger, customLoadBalancer) { }

        public int GetAvailableConnectionNumbers()
        {
            return Pool.Where(item => item != null).Count();
        }

        public int GetValidConnectionNumbers()
        {
            return Pool.Where(item => item != null && item.Multiplexer != null)
                       .Where(item => item.Multiplexer.IsConnected)
                       .Count();
        }

        public void CheckConnectionsHealthiness()
        {
            ConnectionHealthCheck(null);
        }

        public void CloseSomeConnection()
        {
            var connectionCount = GetAvailableConnectionNumbers();
            var numberOfConnectionsToDispose = new Random().Next(1, connectionCount);

            for (int i = 0; i < numberOfConnectionsToDispose; i++)
                Pool[i]?.Dispose();
        }

        public void ClearAllConnection()
        {
            var connectionCount = GetAvailableConnectionNumbers();
            for (int i = 0; i < connectionCount; i++)
            {
                Pool[i]?.Dispose();
                Pool[i] = default;
            }
        }

        public void SetFactory(IConnectionFactory<T> factory)
        {
            ConnectionFactory = factory;
        }
    }
}