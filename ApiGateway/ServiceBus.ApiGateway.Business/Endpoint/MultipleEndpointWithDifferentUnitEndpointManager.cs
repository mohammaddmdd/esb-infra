using System.Collections.Concurrent;
using System.Linq;
using System;
using ServiceBus.ApiGateway.Core.Business.Endpoint;

namespace ServiceBus.ApiGateway.Business.Endpoint
{
    public class MultipleEndpointWithDifferentUnitEndpointManager : EndpointManager
    {
        private readonly ConcurrentQueue<WeightedModuleEndpointInfo> endpointQueue;

        public MultipleEndpointWithDifferentUnitEndpointManager(ApiManagerKey apiManagerKey, params WeightedModuleEndpointInfo[] moduleEndpoints)
            : base(apiManagerKey)
        {
            int GCD = moduleEndpoints.Select(a => a.Weight).Aggregate(GetGreatestCommonDivisor);
            foreach (WeightedModuleEndpointInfo moduleEndpoint in moduleEndpoints)
            {
                moduleEndpoint.Weight /= GCD;
            }
            endpointQueue = new ConcurrentQueue<WeightedModuleEndpointInfo>(moduleEndpoints);
        }

        private int GetGreatestCommonDivisor(int a, int b)
        {
            if (a == b)
            {
                return a;
            }

            // a is the greater number
            if (a < b)
            {
                int temp = a;
                a = b;
                b = temp;
            }

            for (int i = b; i >= 1; i--)
            {
                if (a % i == 0 && b % i == 0)
                {
                    return i;
                }
            }

            return 1;
        }

        public override ModuleEndpointInfo GetEndpointUrl()
        {
            WeightedModuleEndpointInfo moduleEndpoint;
            if (endpointQueue.TryPeek(out moduleEndpoint))
            {
                moduleEndpoint.Use();
                if (!moduleEndpoint.UseThisEndpointAgain())
                {
                    if (endpointQueue.TryDequeue(out moduleEndpoint))
                    {
                        endpointQueue.Enqueue(moduleEndpoint);
                    }
                    else
                    {
                        throw new Exception();
                        // throw ServiceBusServerException.NoApiEndpoint(ApiManagerKey.SubscriptionId, ApiManagerKey.EndpointClientType);
                    }
                }
                return moduleEndpoint;
            }
            else
            {
                //throw ServiceBusServerException.NoApiEndpoint(ApiManagerKey.SubscriptionId, ApiManagerKey.EndpointClientType);
                throw new Exception();
            }
        }
    }
}