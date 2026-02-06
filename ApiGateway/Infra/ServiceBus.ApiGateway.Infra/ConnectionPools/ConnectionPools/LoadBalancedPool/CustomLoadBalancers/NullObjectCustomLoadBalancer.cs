using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers;

namespace ServiceBus.ApiGateway.Business.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers
{
    public class NullObjectCustomLoadBalancer<T> : ICustomLoadBalancer<T>
    {
        public T Get(T[] pool, object creationLockObj, int poolMaxSize)
        {
            return default;
        }
    }

}