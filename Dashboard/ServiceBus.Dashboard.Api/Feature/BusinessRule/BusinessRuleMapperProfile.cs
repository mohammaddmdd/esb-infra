using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Models;

namespace ServiceBus.Dashboard.Api.Feature.BusinessRule
{
    public class BusinessRuleMapperProfile : Profile
    {
        public BusinessRuleMapperProfile()
        {

            #region BusinessRule

            CreateMap<ApiGateway.Core.Business.Entities.BusinessRule, BusinessRuleBaseDTO>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.BrtId, opt => opt.MapFrom(src => src.BusinessRuleTemplateId))
                .ForMember(dest => dest.BrtRuleTypeText, opt => opt.MapFrom(src => src.BusinessRuleTemplate.RuleType.ToString()))
                .ForMember(dest => dest.BrtRuleTypeText_V2, opt => opt.MapFrom(src => src.BusinessRuleTemplate.RuleType))
                .ForMember(dest => dest.BrtTitle, opt => opt.MapFrom(src => src.BusinessRuleTemplate.Title))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.GeneralError, opt => opt.MapFrom(src => src.GeneralError))
                .ForMember(dest => dest.SpecialError, opt => opt.MapFrom(src => src.SpecialError))
                .ForMember(dest => dest.ErrorStatusCode, opt => opt.MapFrom(src => src.ErrorStatusCode));

            CreateMap<BusinessRuleCommand, BusinessRuleInsertModel>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.BusinessRuleTemplateId, opt => opt.MapFrom(src => src.BrtId))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.GeneralError, opt => opt.MapFrom(src => src.GeneralError))
                .ForMember(dest => dest.SpecialError, opt => opt.MapFrom(src => src.ErrorContentType))
                .ForMember(dest => dest.ErrorStatusCode, opt => opt.MapFrom(src => src.ErrorStatusCode));

            CreateMap<BusinessRuleCommand, BusinessRuleUpdateModel>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.BusinessRuleTemplateId, opt => opt.MapFrom(src => src.BrtId))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.GeneralError, opt => opt.MapFrom(src => src.GeneralError))
                .ForMember(dest => dest.SpecialError, opt => opt.MapFrom(src => src.ErrorContentType))
                .ForMember(dest => dest.ErrorStatusCode, opt => opt.MapFrom(src => src.ErrorStatusCode));

            #endregion

            #region BusinessRuleItem

            CreateMap<BusinessRuleItemCommand, BusinessRuleItemModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Guid));

            #endregion

            #region BusinessRuleServiceItem

            CreateMap<ApiGateway.Core.Business.Entities.BusinessRule, BusinessRuleServiceDTO>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.RuleType, opt => opt.MapFrom(src => src.BusinessRuleTemplate.RuleType.ToString()))
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.TemplateTitle, opt => opt.MapFrom(src => src.BusinessRuleTemplate.Title))
                .ForMember(dest => dest.Props, opt => opt.MapFrom(src => src.BusinessRuleTemplate.BusinessRuleTemplateProps))
                ;

            CreateMap<ApiGateway.Core.Business.Entities.BusinessRuleTemplateProp, BusinessRuleTemplatePropServiceModel>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.PropTitle))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.PropName))
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.BusinessRuleTemplatePropType.Name))
                .ForMember(dest => dest.TypeTitle, opt => opt.MapFrom(src => src.BusinessRuleTemplatePropType.Title))
                .ForMember(dest => dest.Item, opt => opt.MapFrom(src => src.BusinessRuleItems.FirstOrDefault()))
                ;

            CreateMap<ApiGateway.Core.Business.Entities.BusinessRuleItem, BusinessRuleItemDtoServieModel>()
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id));


            #endregion

            #region BusinessRuleInternalItem

            CreateMap<ApiGateway.Core.Business.Entities.BusinessRule, BusinessRuleInternalDTO>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.RuleType, opt => opt.MapFrom(src => src.BusinessRuleTemplate.RuleType.ToString()))
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.TemplateTitle, opt => opt.MapFrom(src => src.BusinessRuleTemplate.Title))
                .ForMember(dest => dest.PropTypes, opt => opt.MapFrom(src => src.BusinessRuleTemplate.BusinessRuleTemplatePropTypeMaps))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.BusinessRuleItems))
                ;

            CreateMap<ApiGateway.Core.Business.Entities.BusinessRuleTemplatePropTypeMap, BusinessRuleTemplatePropTypeInternalModel>()
                .ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.BusinessRuleTemplatePropType.Name))
                .ForMember(dest => dest.TypeTitle, opt => opt.MapFrom(src => src.BusinessRuleTemplatePropType.Title))
                .ForMember(dest => dest.Operators, opt => opt.MapFrom(src => src.BusinessRuleTemplatePropType.BusinessRuleTemplatePropOperators))
                ;

            CreateMap<ApiGateway.Core.Business.Entities.BusinessRuleTemplatePropOperator, BusinessRuleTemplatePropTypeOperatorModel>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.InputType, opt => opt.MapFrom(src => src.InputType.ToString()))
                ;

            CreateMap<ApiGateway.Core.Business.Entities.BusinessRuleTemplatePropOperator, BusinessRuleItemTemplatePropTypeOperatorModel>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.InputType, opt => opt.MapFrom(src => src.InputType.ToString()))
                .ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.BusinessRuleTemplatePropType.Name))
                .ForMember(dest => dest.TypeTitle, opt => opt.MapFrom(src => src.BusinessRuleTemplatePropType.Title))
                ;
            CreateMap<ApiGateway.Core.Business.Entities.BusinessRuleItem, BusinessRuleItemDtoInternalModel>()
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Operator, opt => opt.MapFrom(src => src.BusinessRuleTemplatePropOperator))
                ;


            #endregion

            #region BusinessRuleMap


            CreateMap<BusinessRuleByMapId, BusinessRuleBaseDTO>()
                .ForMember(dest => dest.BrmId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.BusinessRule.Title))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BusinessRule.Id))
                .ForMember(dest => dest.BrtId, opt => opt.MapFrom(src => src.BusinessRule.BusinessRuleTemplateId))
                .ForMember(dest => dest.BrtRuleTypeText, opt => opt.MapFrom(src => src.BusinessRule.BusinessRuleTemplate.RuleType.ToString()))
                .ForMember(dest => dest.BrtRuleTypeText_V2, opt => opt.MapFrom(src => src.BusinessRule.BusinessRuleTemplate.RuleType))
                .ForMember(dest => dest.BrtTitle, opt => opt.MapFrom(src => src.BusinessRule.BusinessRuleTemplate.Title))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.BusinessRule.IsActive))
                .ForMember(dest => dest.GeneralError, opt => opt.MapFrom(src => src.BusinessRule.GeneralError))
                .ForMember(dest => dest.SpecialError, opt => opt.MapFrom(src => src.BusinessRule.SpecialError))
                .ForMember(dest => dest.ErrorStatusCode, opt => opt.MapFrom(src => src.BusinessRule.ErrorStatusCode))
                .ForMember(dest => dest.WebServiceAccess, opt => opt.MapFrom((src, dest)  => { return src.BusinessRule.BusinessRuleMaps != null ? src.BusinessRule.BusinessRuleMaps.FirstOrDefault()?.WebServiceAccess : false; }));


            CreateMap<ApiGateway.Core.Business.Entities.BusinessRuleMap, BusinessRuleMapDto>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.BrtId, opt => opt.MapFrom(src => src.BusinessRule.BusinessRuleTemplateId))
                .ForMember(dest => dest.BrId, opt => opt.MapFrom(src => src.BusinessRuleId))
                .ForMember(dest => dest.BrtRuleTypeText, opt => opt.MapFrom(src => src.BusinessRule.BusinessRuleTemplate.RuleType.ToString()))
                .ForMember(dest => dest.BrtTitle, opt => opt.MapFrom(src => src.BusinessRule.BusinessRuleTemplate.Title))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.GeneralError, opt => opt.MapFrom(src => src.GeneralError))
                .ForMember(dest => dest.ErrorContentType, opt => opt.MapFrom(src => src.SpecialError))
                .ForMember(dest => dest.ErrorStatusCode, opt => opt.MapFrom(src => src.ErrorStatusCode))
                .ForMember(dest => dest.IsOriginal, opt => opt.MapFrom(src => src.IsOriginal))
                .ForMember(dest => dest.ApiId, opt => opt.MapFrom(src => src.ModuleApiId))
                .ForMember(dest => dest.SubApiId, opt => opt.MapFrom(src => src.SubscriptionApiId))
                .ForMember(dest => dest.ModuleId, opt => opt.MapFrom((src, dest) => { return src.ModuleApi != null ? src.ModuleApi?.ModuleId : src.SubscriptionApi?.ModuleApi?.ModuleId; }))
                .ForMember(dest => dest.SubscriptionId, opt => opt.MapFrom((src, dest) => { return src.SubscriptionApi != null ? src.SubscriptionApi?.SubscriptionId : 0; }))
                .ForMember(dest => dest.ModuleName, opt => opt.MapFrom((src, dest) => { return src.ModuleApi != null ? src.ModuleApi?.Module?.Name : src.SubscriptionApi?.ModuleApi?.Module?.Name; }))
                .ForMember(dest => dest.ApiName, opt => opt.MapFrom((src, dest) => { return src.ModuleApi != null ? src.ModuleApi?.ApiName : src.SubscriptionApi?.ModuleApi?.ApiName; }))
                .ForMember(dest => dest.ApiUrl, opt => opt.MapFrom((src, dest) => { return src.ModuleApi != null ? src.ModuleApi.ApiUrl : src.SubscriptionApi?.ModuleApi?.ApiUrl; }))
                .ForMember(dest => dest.ProductionId, opt => opt.MapFrom((src, dest) => { return src.ModuleApi != null ? src.ModuleApi?.OperationId : src.SubscriptionApi?.ModuleApi?.OperationId; }))
                .ForMember(dest => dest.ClientName, opt => opt.MapFrom((src, dest) => { return src.SubscriptionApi != null ? src.SubscriptionApi?.Subscription?.Client?.Name : ""; }))
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom((src, dest) => { return src.SubscriptionApi != null ? src.SubscriptionApi?.Subscription?.Client?.Customer?.Name : ""; }))
                .ForMember(dest => dest.WebServiceAccess, opt => opt.MapFrom(src => src.WebServiceAccess))
                ;


            CreateMap<BusinessRuleMapCommand, BusinessRuleMapInsertModel>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.SubscriptionApiId, opt => opt.MapFrom(src => src.SubApiId))
                .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ApiId))
                .ForMember(dest => dest.BusinessRuleId, opt => opt.MapFrom(src => src.BrId))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.GeneralError, opt => opt.MapFrom(src => src.GeneralError))
                .ForMember(dest => dest.SpecialError, opt => opt.MapFrom(src => src.SpecialError))
                .ForMember(dest => dest.ErrorStatusCode, opt => opt.MapFrom(src => src.ErrorStatusCode))
                .ForMember(dest => dest.IsOriginal, opt => opt.MapFrom(src => src.IsOriginal))
                .ForMember(dest => dest.WebServiceAccess, opt => opt.MapFrom(src => src.WebServiceAccess))
                ;

            CreateMap<BusinessRuleMapCommand, BusinessRuleMapUpdateModel>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.BusinessRuleId, opt => opt.MapFrom(src => src.BrId))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ApiId))
                .ForMember(dest => dest.SubscriptionApiId, opt => opt.MapFrom(src => src.SubApiId))
                .ForMember(dest => dest.GeneralError, opt => opt.MapFrom(src => src.GeneralError))
                .ForMember(dest => dest.SpecialError, opt => opt.MapFrom(src => src.SpecialError))
                .ForMember(dest => dest.ErrorStatusCode, opt => opt.MapFrom(src => src.ErrorStatusCode))
                .ForMember(dest => dest.IsOriginal, opt => opt.MapFrom(src => src.IsOriginal))
                .ForMember(dest => dest.WebServiceAccess, opt => opt.MapFrom(src => src.WebServiceAccess))
                ;

            CreateMap<BusinessRuleMapCommand, BusinessRuleInsertModel>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.BusinessRuleTemplateId, opt => opt.MapFrom(src => src.BrtId))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.GeneralError, opt => opt.MapFrom(src => src.GeneralError))
                .ForMember(dest => dest.SpecialError, opt => opt.MapFrom(src => src.SpecialError))
                .ForMember(dest => dest.ErrorStatusCode, opt => opt.MapFrom(src => src.ErrorStatusCode));

            CreateMap<BusinessRuleMapCommand, BusinessRuleUpdateModel>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.BusinessRuleTemplateId, opt => opt.MapFrom(src => src.BrtId))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.GeneralError, opt => opt.MapFrom(src => src.GeneralError))
                .ForMember(dest => dest.SpecialError, opt => opt.MapFrom(src => src.SpecialError))
                .ForMember(dest => dest.ErrorStatusCode, opt => opt.MapFrom(src => src.ErrorStatusCode));



            #endregion

            #region BusinessRuleOutput

            CreateMap<BusinessRuleOutputType, BusinessRuleOutputDto>();

            #endregion
        }
    }
}
