namespace ServiceBus.ApiGateway.Core.Business.ConnectionPools
{
    public interface IConnectionPool<T>
    {
        T Get();
        void Return(T conection);

    }
}