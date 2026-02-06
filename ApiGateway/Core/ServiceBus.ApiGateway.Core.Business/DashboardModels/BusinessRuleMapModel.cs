using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class BaseBusinessRuleMapModel
    {
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public int? ModuleApiId { get; set; }
        public int? SubscriptionApiId { get; set; }
        public string GeneralError { get; set; }
        public int ErrorStatusCode { get; set; }
        public string SpecialError { get; set; }
        public Guid BusinessRuleId { get; set; }
        public bool IsOriginal { get; set; }
        public bool WebServiceAccess { get; set; }
    }

    public class BusinessRuleMapInsertModel: BaseBusinessRuleMapModel
    {

    }
    public class BusinessRuleMapUpdateModel : BaseBusinessRuleMapModel
    {
        public Guid Id { get; set; }
    }
}
