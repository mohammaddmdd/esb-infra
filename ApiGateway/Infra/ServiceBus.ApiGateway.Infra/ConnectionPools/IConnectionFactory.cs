namespace ServiceBus.ApiGateway.Infra.ConnectionPools
{
    public interface IConnectionFactory<T>
    {
        T Create();
        T RenewIfNotInValidState(T polledConnection);
    }
}