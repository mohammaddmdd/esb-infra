namespace Infrastructures.ConnectionPools
{
    public interface ICustomLoadBalancer<T>
    {
        T Get(T[] pool, object creationLockObj, int poolMaxSize);
    }

    public class NullObjectCustomLoadBalancer<T> : ICustomLoadBalancer<T>
    {
        public T Get(T[] pool, object creationLockObj, int poolMaxSize)
        {
            return default;
        }
    }

}