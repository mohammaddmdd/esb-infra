using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class BusinessRule
    {
        public BusinessRule()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();

            BusinessRuleItems = new List<BusinessRuleItem>();
            BusinessRuleMaps = new List<BusinessRuleMap>();
            BusinessRuleOutputTypes = new CustomList<BusinessRuleOutputType>();
        }

        public Guid Id { get; set; }

        public string Title { get; set; }
        public Guid BusinessRuleTemplateId { get; set; }
        public bool IsActive { get; set; }
        public string GeneralError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public string SpecialError { get; set; }
        public BusinessRuleTemplate BusinessRuleTemplate { get; set; }
        public List<BusinessRuleItem> BusinessRuleItems { get; set; }
        public List<BusinessRuleMap> BusinessRuleMaps { get; set; }
        public List<BusinessRuleOutputType> BusinessRuleOutputTypes { get; set; }
    }
}
