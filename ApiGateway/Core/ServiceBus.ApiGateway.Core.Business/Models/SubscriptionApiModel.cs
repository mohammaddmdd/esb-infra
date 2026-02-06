using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record SubscriptionApiModel
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
        public int ModuleApiId { get; set; }
        public List<SubscriptionApiRuleModel> SubscriptionApiRules { get; set; }
        public bool IsResponseSignMandatory { get; set; }
        public bool IsRequestEncryptionMandatory { get; set; }
        public bool IsResponseEncryptionMandatory { get; set; }
        public int? Port { get; set; }
        public List<EndPointModel> EndPoints { get; set; }
        public List<BusinessRuleModel> BusinessRules { get; set; }

        public static SubscriptionApiModel Set(SubscriptionApi subScriptionApiDbModel, ModuleModel moduleModel, List<int> endPointIds)
        {
            if (subScriptionApiDbModel == null)
                return null;

            return new SubscriptionApiModel
            {
                Id = subScriptionApiDbModel.Id,
                IsActive = subScriptionApiDbModel.IsActive,
                ModuleApiId = subScriptionApiDbModel.ModuleApiId,
                SubscriptionApiRules = subScriptionApiDbModel.SubscriptionApiRules.Select(SubscriptionApiRuleModel.Set).ToList(),
                IsResponseSignMandatory = subScriptionApiDbModel.IsResponseSignMandatory,
                IsRequestEncryptionMandatory = subScriptionApiDbModel.IsRequestEncryptionMandatory,
                IsResponseEncryptionMandatory = subScriptionApiDbModel.IsResponseEncryptionMandatory,
                Port = subScriptionApiDbModel.Port,
                EndPoints = endPointIds.Select(endPointId => EndPointModel.Set(moduleModel, subScriptionApiDbModel.ModuleApi, endPointId)).ToList(),
                BusinessRules = subScriptionApiDbModel.BusinessRuleMaps.Where(w => w.IsActive && w.BusinessRule.IsActive).Select(BusinessRuleModel.Set).ToList()
            };
        }
    }
}
