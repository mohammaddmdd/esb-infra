using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Infra.Handlers.Interface
{
    public interface ILimitationHandler
    {
        Task<bool> IsValidRequest(RequestResponseModel requestResponse,SubscriptionModel subscription);
        bool IsIpInRange(string fromIpAddress, string toIpAddress, string clientIp);
    }
}
