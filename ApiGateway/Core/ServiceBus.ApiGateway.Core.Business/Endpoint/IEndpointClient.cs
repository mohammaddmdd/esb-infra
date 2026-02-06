using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Endpoint
{
    public interface IEndpointClient
    {
        Task<EndpointClientResponse> SendAsync<T>(T input);
        int ModuleEndPointId { get; }
    }
}