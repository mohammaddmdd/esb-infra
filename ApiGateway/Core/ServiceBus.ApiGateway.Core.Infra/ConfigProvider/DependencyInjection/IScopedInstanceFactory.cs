namespace ServiceBus.ApiGateway.Core.Infra.ConfigProvider.DependencyInjection
{
    public interface IScopedInstanceFactory
    {
        TScopedlifescycleInstance Create<TScopedlifescycleInstance>() where TScopedlifescycleInstance : class;
    }
}
