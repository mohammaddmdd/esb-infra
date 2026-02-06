using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Throttle;

namespace ServiceBus.ApiGateway.Business.Throttle
{
    public class IncrementThrottleHandler : IIncrementThrottleHandler
    {
        private readonly ISubscriptionThrottleService _subscriptionThrottleService;
        
        public IncrementThrottleHandler(ISubscriptionThrottleService subscriptionThrottleService)
        {
            this._subscriptionThrottleService = subscriptionThrottleService;
        }
        public async Task HandleAsync(RequestResponseModel requestResponse)
        {
            await _subscriptionThrottleService.IncrementAsync(requestResponse.SubscriptionApi);
        }
    }
}
