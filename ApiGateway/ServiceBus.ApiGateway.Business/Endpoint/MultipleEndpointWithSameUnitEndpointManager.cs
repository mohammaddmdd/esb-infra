using System.Collections.Concurrent;
using ServiceBus.ApiGateway.Core.Business.Endpoint;

namespace ServiceBus.ApiGateway.Business.Endpoint
{
    public class MultipleEndpointWithSameUnitEndpointManager : EndpointManager
    {
        private readonly ConcurrentQueue<ModuleEndpointInfo> endpointQueue;

        public MultipleEndpointWithSameUnitEndpointManager(ApiManagerKey apiManagerKey, params ModuleEndpointInfo[] moduleEndpoints)
            : base(apiManagerKey)
        {
            endpointQueue = new ConcurrentQueue<ModuleEndpointInfo>(moduleEndpoints);
        }

        public override ModuleEndpointInfo GetEndpointUrl()
        {
            ModuleEndpointInfo moduleEndpoint;
            if (endpointQueue.TryDequeue(out moduleEndpoint))
            {
                endpointQueue.Enqueue(moduleEndpoint);
            }
            else
            {
                // throw ServiceBusServerException.NoApiEndpoint(ApiManagerKey.SubscriptionId, ApiManagerKey.EndpointClientType);
            }

            return moduleEndpoint;
        }
    }
}