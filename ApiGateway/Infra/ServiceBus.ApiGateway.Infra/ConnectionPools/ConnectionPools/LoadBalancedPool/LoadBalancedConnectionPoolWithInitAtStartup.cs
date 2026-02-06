using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Infra.Cache;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;
using System;

namespace ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool
{
    public class LoadBalancedConnectionPoolWithInitAtStartup<T> : LoadBalancedConnectionPool<T> where T : IDisposable
    {
        public LoadBalancedConnectionPoolWithInitAtStartup(ConnectionPoolConfig config, IConnectionFactory<T> connectionFactory,
            ILogger<LoadBalancedConnectionPoolWithInitAtStartup<T>> logger, ICustomLoadBalancer<T> customLoadBalancer)
            : base(config, connectionFactory, logger, customLoadBalancer) { }

        protected override void CheckValidationState()
        {
            for (int i = 0; i < Pool.Length; i++)
                Pool[i] = ConnectionFactory.RenewIfNotInValidState(Pool[i]);
        }

        protected override void InitPool()
        {
            for (int i = 0; i < Config.PoolMaxSize; i++)
            {
                Pool[i] = ConnectionFactory.Create();
            }
        }
    }

}