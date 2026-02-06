using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Infra.Cache;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;
using System;

namespace ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool
{
    public class LoadBalancedConnectionPoolWithInitWhenNeed<T> : LoadBalancedConnectionPool<T> where T : IDisposable
    {
        public LoadBalancedConnectionPoolWithInitWhenNeed(ConnectionPoolConfig config, IConnectionFactory<T> connectionFactory,
            ILogger<LoadBalancedConnectionPoolWithInitWhenNeed<T>> logger, ICustomLoadBalancer<T> customLoadBalancer)
            : base(config, connectionFactory, logger, customLoadBalancer) { }

        protected override void CheckValidationState()
        {
            if (!IsResourceAvailable)
            {
                Pool[0] = ConnectionFactory.Create();
                return;
            }

            for (int i = 0; i < Pool.Length; i++)
                if (Pool[i] != null)
                    Pool[i] = ConnectionFactory.RenewIfNotInValidState(Pool[i]);
        }

        protected override void InitPool()
        {
            Pool[0] = ConnectionFactory.Create();
        }
    }
}