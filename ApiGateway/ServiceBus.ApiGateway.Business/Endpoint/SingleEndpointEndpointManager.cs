
using ServiceBus.ApiGateway.Core.Business.Endpoint;

namespace ServiceBus.ApiGateway.Business.Endpoint
{
    public class SingleEndpointEndpointManager : EndpointManager
    {
        private readonly ModuleEndpointInfo moduleEndpoint;

        public SingleEndpointEndpointManager(ApiManagerKey apiManagerKey, ModuleEndpointInfo apiEndpoint)
            : base(apiManagerKey)
        {
            this.moduleEndpoint = apiEndpoint;
        }

        public override ModuleEndpointInfo GetEndpointUrl() => moduleEndpoint;
    }
}