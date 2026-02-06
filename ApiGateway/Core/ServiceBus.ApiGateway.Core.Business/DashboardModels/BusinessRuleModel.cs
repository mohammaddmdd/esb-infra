using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class BaseBusinessRuleModel
    {
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public Guid BusinessRuleTemplateId { get; set; }
        public string GeneralError { get; set; }
        public int ErrorStatusCode { get; set; }
        public string SpecialError { get; set; }
    }

    public class BusinessRuleInsertModel: BaseBusinessRuleModel
    {
       
    }

    public class BusinessRuleUpdateModel:BaseBusinessRuleModel
    {
        public Guid Id { get; set; }
    }
}
