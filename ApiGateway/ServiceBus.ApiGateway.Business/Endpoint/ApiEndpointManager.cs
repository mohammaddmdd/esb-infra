using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Endpoint;

namespace ServiceBus.ApiGateway.Business.Endpoint
{
    public class ModuleEndpointManager : IModuleEndpointManager
    {
        //private readonly ConcurrentDictionary<ApiManagerKey, EndpointManager> appEndpoints;

        //private readonly ConcurrentDictionary<int, string> apiIdApiClient;

        //private readonly ServiceBusContext context;

        //public ApiEndpointManager(List<ClientApp> apps)
        //{
        //apiIdApiClient = new ConcurrentDictionary<int, string>();
        //appEndpoints = new ConcurrentDictionary<ApiManagerKey, EndpointManager>();
        //foreach (ClientApp app in apps)
        //{
        //    foreach (Core.Business.Entities.Subscription subscription in app.Subscriptions)
        //    {
        //        apiIdApiClient.TryAdd(subscription.Api.Id, subscription.Api.ApiEndpointType.ToString());
        //        ApiManagerKey apiManagerKey = new ApiManagerKey(subscription.Id, subscription.Api.ApiEndpointType.ToString());

        //        List<SubscriptionEndpoint> subscriptionEndpoints = subscription
        //            .SubscriptionEndpoints
        //            .Where(s => s.IsActive)
        //            .OrderBy(o => o.Order)
        //            .ToList();

        //        if (subscriptionEndpoints.Count == 0)
        //        {

        //        }
        //        else if (subscriptionEndpoints.Count == 1)
        //        {
        //            SingleEndpointEndpointManager endpointManager = new SingleEndpointEndpointManager(apiManagerKey, new ApiEndpointInfo
        //            {
        //                ApiEndpointId = subscriptionEndpoints[0].ApiEndpoint.Id,
        //                Url = subscriptionEndpoints[0].ApiEndpoint.Url
        //            });

        //            appEndpoints.TryAdd(apiManagerKey, endpointManager);
        //        }
        //        else if (subscriptionEndpoints.All(s => s.Weight == subscriptionEndpoints[0].Weight))
        //        {
        //            ApiEndpointInfo[] endpoints = subscription
        //                .SubscriptionEndpoints
        //                .Select(s => new ApiEndpointInfo
        //                {
        //                    Url = s.ApiEndpoint.Url,
        //                    ApiEndpointId = s.ApiEndpoint.Id
        //                })
        //                .ToArray();
        //            MultipleEndpointWithSameUnitEndpointManager endpointManager = new MultipleEndpointWithSameUnitEndpointManager(apiManagerKey, endpoints);
        //            appEndpoints.TryAdd(apiManagerKey, endpointManager);
        //        }
        //        else
        //        {
        //            WeightedApiEndpointInfo[] endpoints = subscription
        //                .SubscriptionEndpoints
        //                .Select(s => new WeightedApiEndpointInfo(s.Weight, s.ApiEndpoint.Url, s.ApiEndpoint.Id))
        //                .ToArray();
        //            MultipleEndpointWithDifferentUnitEndpointManager endpointManager = new MultipleEndpointWithDifferentUnitEndpointManager(apiManagerKey, endpoints);
        //            appEndpoints.TryAdd(apiManagerKey, endpointManager);
        //        }
        //    }
        //}
        // }

        public ModuleEndpointInfo GetModuleEndpoint(int subscriptionId, string endpointClientType)
        {
            //EndpointManager endpointManager;
            //if (appEndpoints.TryGetValue(new ApiManagerKey(subscriptionId, endpointClientType), out endpointManager))
            //{
            //    return endpointManager.GetEndpointUrl();
            //}
            //else
            //{
            //    throw ServiceBusServerException.NoApiEndpoint(subscriptionId, endpointClientType);
            //}
            return null;
        }
    }
}