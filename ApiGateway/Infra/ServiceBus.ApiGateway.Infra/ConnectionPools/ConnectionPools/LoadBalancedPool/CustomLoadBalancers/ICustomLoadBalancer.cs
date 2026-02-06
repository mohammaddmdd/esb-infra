namespace ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool.CustomLoadBalancers
{
    public interface ICustomLoadBalancer<T>
    {
        T Get(T[] pool, object creationLockObj, int poolMaxSize);
    }

}