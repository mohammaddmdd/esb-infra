namespace ServiceBus.ApiGateway.Core.Infra.Configuration.Core.Interfaces
{
    public interface IOptions<TOptions> where TOptions : class, new()
    {
        TOptions Value { get; }
    }
}
