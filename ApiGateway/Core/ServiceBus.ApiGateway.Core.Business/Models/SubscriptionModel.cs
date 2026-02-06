using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record SubscriptionModel : BaseRedisInputModel
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }

        public List<SubscriptionIpLimitationModel> SubscriptionIpLimitations { get; set; }
        public List<SubscriptionApiModel> SubscriptionApis { get; set; }
        public SubscriptionApiModel RequestSubscriptionApi { get; set; }
        public List<StaticValueModel> StaticValues { get; set; } = new List<StaticValueModel>();

        public static SubscriptionModel Set(Subscription subscriptionDbModel, ModuleModel moduleModel)
        {
            if (subscriptionDbModel == null || moduleModel == null)
                return null;

            var endPointIds = subscriptionDbModel.SubscriptionEndpoints.Where(w => w.IsActive).Select(s => s.ModuleEndPointId).ToList();

            if (endPointIds == null || !endPointIds.Any())
                throw ServiceBusServerException.NoModuleEndpoint(subscriptionDbModel.Id, moduleModel.Id);

            return new SubscriptionModel
            {
                Id = subscriptionDbModel.Id,
                IsActive = subscriptionDbModel.IsActive,
                SubscriptionIpLimitations = subscriptionDbModel.SubscriptionIpLimitations.Select(SubscriptionIpLimitationModel.Set).ToList(),
                SubscriptionApis = subscriptionDbModel.SubscriptionApis.Select(s => SubscriptionApiModel.Set(s, moduleModel, endPointIds)).ToList(),
                StaticValues = subscriptionDbModel.StaticValues.Select(StaticValueModel.Set).ToList()
            };
        }
    }
}
