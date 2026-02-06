using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Api.SharedModel.Models;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Models
{
    public class BusinessRuleDTO
    {
        public Guid Guid { get; set; }
        public string Title { get; set; }
        public string RuleType { get; set; }
        public string TemplateTitle { get; set; }
        public bool IsActive { get; set; }
        public IEnumerable<AssemblyBasicInfoModel> Inputs { get; set; }
        public IEnumerable<AssemblyBasicInfoModel> OutPuts { get; set; }
        public IEnumerable<AssemblyBasicInfoModel> ClientEntity { get; set; }
        public RuleTemplateType RuleTemplateType { get; set; }
    }
    public class BusinessRuleServiceDTO : BusinessRuleDTO
    {
        public IEnumerable<BusinessRuleTemplatePropServiceModel> Props { get; set; }
    }

    public class BusinessRuleInternalDTO : BusinessRuleDTO
    {
        public IEnumerable<BusinessRuleTemplatePropTypeInternalModel> PropTypes { get; set; }
        public IEnumerable<BusinessRuleItemDtoInternalModel> Items { get; set; }
    }

    public class BusinessRuleTemplatePropServiceModel
    {
        public Guid Guid { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string TypeTitle { get; set; }
        public string TypeName { get; set; }
        public BusinessRuleItemDtoServieModel Item { get; set; }
    }

    public class BusinessRuleTemplatePropTypeInternalModel
    {
        public string TypeTitle { get; set; }
        public string TypeName { get; set; }
        public IEnumerable<BusinessRuleTemplatePropTypeOperatorModel> Operators { get; set; }
    }


    public class BusinessRuleTemplatePropTypeOperatorModel
    {
        public Guid Guid { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string InputType { get; set; }
    }

    public class BusinessRuleItemTemplatePropTypeOperatorModel : BusinessRuleTemplatePropTypeOperatorModel
    {
        public string TypeTitle { get; set; }
        public string TypeName { get; set; }
    }

    public class BusinessRuleItemDtoModel
    {
        public Guid? Guid { get; set; }
        public InputPlace InputPlace { get; set; }
        public string InputSelectorString { get; set; }
        public string GeneralError { get; set; }
        public string SpecificError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public string ErrorContentType { get; set; }
        public string DeletePath { get; set; }
        public bool IsMandetory { get; set; }
        public bool IsActive { get; set; }
    }

    public class BusinessRuleItemDtoServieModel : BusinessRuleItemDtoModel
    {
        public Guid? BrtPropId { get; set; }
    }

    public class BusinessRuleItemDtoInternalModel : BusinessRuleItemDtoModel
    {
        public Guid? BrtPropOperatorId { get; set; }
        public string ExpectedValue { get; set; }
        public BusinessRuleItemTemplatePropTypeOperatorModel Operator { get; set; }
    }
}
