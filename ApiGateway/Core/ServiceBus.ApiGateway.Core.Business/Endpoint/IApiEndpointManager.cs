using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Core.Business.Endpoint
{
    public interface IModuleEndpointManager
    {
        ModuleEndpointInfo GetModuleEndpoint(int subscriptionId, string endpointClientType);
    }
}