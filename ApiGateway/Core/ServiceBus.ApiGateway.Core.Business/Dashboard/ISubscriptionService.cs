using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface ISubscriptionService
    {
        Task<List<Subscription>> GetSubscriptionListAsync(int? clientId);
        Task<Subscription> GetSubscriptionByIdAsync(int subscriptionId);
        Task<List<SubscriptionEndpoint>> GetSubscriptionEndpointListAsync(int subscriptionId);
        Task<Subscription> UpdateSubscriptionAsync(int subscriptionId, bool isActive);
        Task<bool> BulkUpdateEnabledAsync(IEnumerable<int> ids, bool enabled, CancellationToken cancellationToken = default);
        Task<List<SubscriptionApi>> GetSubscriptionApiListAsync(int subscriptionId);
        Task<Subscription> CreateSubscriptionAsync(int moduleId, int clientId, bool isActive);
        Task UpdateSubscriptionApisAsync(int subscriptionId, List<SubscriptionApiAddModel> addSubscriptionApis, List<SubscriptionApiUpdateModel> updateSubscriptionApis);
        Task UpdateSubscriptionEndpointsAsync(int subscriptionId, List<SubscriptionEndpointAddModel> addSubscriptionEndpoints, List<SubscriptionEndpointUpdateModel> updateSubscriptionEndpoints);
        Task DeleteSubscriptionAsync(int subscriptionId);
        Task<List<SubscriptionIpLimitation>> GetSubscriptionIpLimitationListAsync(int subscriptionId);
        Task UpdateSubscriptionIpLimitation(int subscriptionId, List<SubscriptionIpLimitationAddModel> addedIpLimitations, List<SubscriptionIpLimitationUpdateModel> modifiedIpLimidations, List<int> deletedIpLimitationIds);
        Task UpdateSubscriptionGroupRulesAsync(int subscriptionId, List<SubscriptionApiRuleUpdateModel> subscriptionApiRuleUpdateModels, bool isOverride);
        Task RemoveCashByEndpointId(int endpointId);
        Task DeleteSubscriptionEndPointAsync(int subscriptionEndPointId);
        Task RemoveCashEndpointByModuleId(int moduleId);
    }
}