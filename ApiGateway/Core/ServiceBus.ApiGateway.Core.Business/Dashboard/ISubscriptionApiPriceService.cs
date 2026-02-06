using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface ISubscriptionApiPriceService
    {
        Task<List<SubscriptionApiPrice>> GetSubscriptionApiPricesAsync(int? subscriptionApiId);

        Task<SubscriptionApiPrice> GetSubscriptionApiPriceByIdAsync(int subscriptionApiPriceId);

        Task DeleteSubscriptionApiPriceAsync(int subscriptionApiPriceId);

        Task<SubscriptionApiPrice> CreateSubscriptionApiPriceAsync(SubscriptionApiPriceAddModel  subscriptionApiPriceAddModel);

        Task<SubscriptionApiPrice> UpdateSubscriptionApiPrice(int subscriptionApiPriceId, SubscriptionApiPriceUpdateModel subscriptionApiPriceUpdateModel);
    }
}
