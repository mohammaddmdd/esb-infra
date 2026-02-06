using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface ISubscriptionApiService
    {
        Task<List<SubscriptionApiRule>> GetSubscriptionApiRulesAsync(int subscriptionApiId);
        Task UpdateSubscriptionApiRulesAsync(int subscriptionApiId, List<SubscriptionApiRuleUpdateModel> subscriptionApiRuleUpdateModels);
        Task SubscriptionApiRulesByDefault(int clientId, List<string> clientInfoServiceIdList);
        Task<SubscriptionApi> GetSubscriptionApiAsync(int subscriptionApiId);
        Task<SubscriptionApiMasterInfoModel> GetSubscriptionApiMasterInfoAsync(int subscriptionApiId);
        Task<List<SubscriptionApiModel>> GetSubscriptionApisAsync(int? subscriptionId);
        Task<SubscriptionApi> GetSubscriptionApiById(int subscriptionApiId);
        Task<bool> ClearSubscriptionApiCacheById(int subApiId);
    }
}