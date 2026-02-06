using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record BusinessRuleModel
    {
        public BusinessRuleModel()
        {
            BusinessRuleItems = new List<BusinessRuleItemModel>();
            MediatorSteps = new List<BusinessRuleTemplateMediatorModel>();
        }
        public Guid TemplateId { get; set; }
        public DateTime InsertDate { get; set; }
        public string Title { get; set; }
        public string GeneralError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public string SpecialError { get; set; }
        public RuleTemplateType RuleType { get; set; }
        public List<BusinessRuleItemModel> BusinessRuleItems { get; set; }
        public List<BusinessRuleTemplateMediatorModel> MediatorSteps { get; set; }
        public BusinessRuleOutputTypeModel BusinessRuleOutput { get; set; }

        public static BusinessRuleModel Set(BusinessRuleMap dbModel)
        {
            if (dbModel == null)
                return null;

            //var generalError= string.IsNullOrEmpty(dbModel.GeneralError) ? dbModel.BusinessRule.GeneralError: dbModel.GeneralError;
            //var errorStatusCode= dbModel.ErrorStatusCode ?? dbModel.BusinessRule.ErrorStatusCode;

            var generalError = dbModel.BusinessRule.GeneralError;
            var errorStatusCode = dbModel.BusinessRule.ErrorStatusCode;

            return new BusinessRuleModel
            {
                InsertDate = dbModel.InsertDate,
                TemplateId = dbModel.BusinessRule.BusinessRuleTemplateId,
                Title = dbModel.Title,
                GeneralError = generalError,
                ErrorStatusCode = errorStatusCode,
                SpecialError = dbModel.BusinessRule.SpecialError,
                RuleType = dbModel.BusinessRule.BusinessRuleTemplate.RuleType,
                BusinessRuleItems = dbModel.BusinessRule.BusinessRuleItems.Where(s => s.IsActive).Select(s => BusinessRuleItemModel.Set(s, generalError, errorStatusCode)).ToList(),
                MediatorSteps = dbModel.BusinessRule.BusinessRuleTemplate.BusinessRuleTemplateMediators.Select(BusinessRuleTemplateMediatorModel.Set).ToList(),
                BusinessRuleOutput = BusinessRuleOutputTypeModel.Set(dbModel.BusinessRule.BusinessRuleOutputTypes.FirstOrDefault())
            };
        }
    }
}
