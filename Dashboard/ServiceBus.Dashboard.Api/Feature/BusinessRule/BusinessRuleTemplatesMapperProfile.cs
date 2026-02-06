using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.BusinessRuleTemplates.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.BusinessRuleTemplates.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Commands;
using ServiceBus.Dashboard.Feature.BusinessRule.BusinessRuleTemplates.Models;

namespace ServiceBus.Dashboard.Api.Feature.BusinessRule
{
    public class BusinessRuleTemplatesMapperProfile : Profile
    {
        public BusinessRuleTemplatesMapperProfile()
        {
            CreateMap<RuleTemplateType, RuleTemplateTypeDTO>();
            CreateMap<RuleTemplateTypeDTO, RuleTemplateType>();

            #region BusinessRuleTemplate
            CreateMap<BusinessRuleTemplate, BusinessRuleTemplateDTO>();

            CreateMap<BusinessRuleTemplateCommand, BusinessRuleTemplateModel>();

            CreateMap<BusinessRuleTemplateModel, BusinessRuleTemplateDTO>();

            CreateMap<BusinessRuleTemplateDTO, BusinessRuleTemplate>();

            CreateMap<BusinessRuleTemplateCommand, BusinessRuleTemplate>();

            #endregion

            #region BusinessRuleTemplateProp
            CreateMap<BusinessRuleTemplateProp, BrtPropDTO>()
                .ForMember(dest => dest.PropType, opt => opt.MapFrom(src => src.BusinessRuleTemplatePropType));

            CreateMap<BrtPropCommand, BrtPropModel>();

            CreateMap<BrtPropModel, BrtPropDTO>();

            CreateMap<BrtPropDTO, BusinessRuleTemplateProp>()
                .ForMember(dest => dest.BusinessRuleTemplatePropType, opt => opt.MapFrom(src => src.PropType));

            CreateMap<BrtPropCommand, BusinessRuleTemplateProp>();

            CreateMap<BusinessRuleTemplatePropTypeDTO, BusinessRuleTemplatePropType>();

            CreateMap<BusinessRuleTemplatePropType, BusinessRuleTemplatePropTypeDTO>();

            #endregion

            #region BusinessRuleTemplateMediator

            CreateMap<BusinessRuleTemplateMediator, BrtMediatorDTO>();

            CreateMap<BrtMediatorCommand, BrtMediatorModel>();

            CreateMap<BrtMediatorModel, BrtMediatorDTO>();

            CreateMap<BrtMediatorDTO, BusinessRuleTemplateMediator>();

            CreateMap<BrtMediatorCommand, BusinessRuleTemplateMediator>();


            #endregion

            #region BusinessRuleTemplatePropType
            CreateMap<BusinessRuleTemplatePropType, BrtPropTypeDTO>();

            CreateMap<BrtPropTypeCommand, BrtPropTypeModel>();

            CreateMap<BrtPropTypeModel, BrtPropTypeDTO>();

            CreateMap<BrtPropTypeDTO, BusinessRuleTemplatePropType>();

            CreateMap<BrtPropTypeCommand, BusinessRuleTemplatePropType>();

            #endregion

            #region BusinessRuleTemplatePropTypeMap
            CreateMap<BusinessRuleTemplatePropTypeMap, BrtPropTypeMapDTO>()
                .ForMember(dest => dest.PropTypeId, opt => opt.MapFrom(src => src.BrtptId))
                .ForMember(dest => dest.PropType, opt => opt.MapFrom(src => src.BusinessRuleTemplatePropType))
                .ReverseMap()
                .ForMember(dest => dest.BrtptId, opt => opt.MapFrom(src => src.PropTypeId))
                .ForMember(dest => dest.BusinessRuleTemplatePropType, opt => opt.MapFrom(src => src.PropType));


            CreateMap<BrtPropTypeMapCommand, BrtPropTypeMapModel>();

            CreateMap<BrtPropTypeMapModel, BrtPropTypeMapDTO>();

            CreateMap<BrtPropTypeMapCommand, BusinessRuleTemplatePropTypeMap>();

            #endregion

            #region BusinessRuleTemplatePropOperator
            CreateMap<BusinessRuleTemplatePropOperator, BrtPropOperatorDTO>()
                .ForMember(dest => dest.PropType, opt => opt.MapFrom(src => src.BusinessRuleTemplatePropType))
                .ForMember(dest => dest.PropTypeName, opt => opt.MapFrom(src => src.BusinessRuleTemplatePropType.Name));

            CreateMap<BrtPropOperatorCommand, BrtPropOperatorModel>();

            CreateMap<BrtPropModel, BrtPropDTO>();

            CreateMap<BrtPropOperatorDTO, BusinessRuleTemplatePropOperator>()
                .ForMember(dest => dest.BusinessRuleTemplatePropType, opt => opt.MapFrom(src => src.PropType));

            CreateMap<BrtPropOperatorCommand, BusinessRuleTemplatePropOperator>();

            #endregion

            #region BusinessRuleOutput

            CreateMap<BusinessRuleOutputCommand, BusinessRuleOutputModel>();

            #endregion
        }
    }
}