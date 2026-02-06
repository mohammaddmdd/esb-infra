using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record BusinessRuleItemModel
    {
        public BusinessRuleItemModel()
        {
            ExpectedValues=new List<string>();
        }
        public InputPlace InputPlace { get; set; }
        public string InputSelectorString { get; set; }
        public string SpecificError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public List<string> ExpectedValues { get; set; }
        public Guid? PropId { get; set; }
        public string PropName { get; set; }
        public string PropTypeName { get; set; }
        public Guid? OperatorId { get; set; }
        public string OperatorName { get; set; }
        public string OperatorTypeName { get; set; }
        public BusinessRuleTemplateInputType? OperatorInputType { get; set; }
        public string DeletePath { get; set; }
        public bool IsMandetory { get; set; }
        public bool IsActive { get; set; }
        public static BusinessRuleItemModel Set(BusinessRuleItem dbModel, string generalError, int? errorStatusCode)
        {
            if (dbModel == null)
                return null;
            return new BusinessRuleItemModel
            {
                InputPlace = dbModel.InputPlace,
                InputSelectorString = dbModel.InputSelectorString,
                SpecificError = string.IsNullOrEmpty(dbModel.SpecificError) ? generalError : dbModel.SpecificError,
                ErrorStatusCode = dbModel.ErrorStatusCode ?? errorStatusCode,
                ExpectedValues = dbModel.ExpectedValue?.SplitString(",").ToList(),
                PropId = dbModel.BrtPropId,
                PropName = dbModel.BusinessRuleTemplateProp?.PropName,
                PropTypeName=dbModel.BusinessRuleTemplateProp?.BusinessRuleTemplatePropType?.Name,
                OperatorId = dbModel.BrtPropOperatorId,
                OperatorName = dbModel.BusinessRuleTemplatePropOperator?.Name,
                OperatorTypeName = dbModel.BusinessRuleTemplatePropOperator?.BusinessRuleTemplatePropType?.Name,
                OperatorInputType = dbModel.BusinessRuleTemplatePropOperator?.InputType,
                DeletePath = dbModel.DeletePath,
                IsMandetory = dbModel.IsMandetory,
                IsActive = dbModel.IsActive
            };
        }
    }
}
