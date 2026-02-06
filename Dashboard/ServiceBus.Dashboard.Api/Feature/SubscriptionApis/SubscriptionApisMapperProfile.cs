using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApis.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApis.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.SubscriptionApis
{
    public class SubscriptionApisMapperProfile : Profile
    {
        public SubscriptionApisMapperProfile()
        {
            CreateMap<SubscriptionApiRule, SubscriptionApiRuleDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CallsCount, opt => opt.MapFrom(src => src.CallsCount))
                .ForMember(dest => dest.PeriodType, opt => opt.MapFrom(src => src.PeriodType));

            CreateMap<UpdateSubscriptionApiRuleCommand, SubscriptionApiRuleUpdateModel>()
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
               .ForMember(dest => dest.CallsCount, opt => opt.MapFrom(src => src.CallsCount))
               .ForMember(dest => dest.PeriodType, opt => opt.MapFrom(src => src.PeriodType))
               .ForMember(dest => dest.EntityStatus, opt => opt.MapFrom(src => src.EntityStatus));

            CreateMap<SubscriptionApiRuleUpdateModel, SubscriptionApiRule>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.CallsCount, opt => opt.MapFrom(src => src.CallsCount))
            .ForMember(dest => dest.PeriodType, opt => opt.MapFrom(src => src.PeriodType));

            CreateMap<SubscriptionApiModel, SubscriptionApiModuleInfoDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IsEnabled, opt => opt.MapFrom(src => src.IsEnabled))
                .ForMember(dest => dest.MethodType, opt => opt.MapFrom(src => src.MethodType))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.OperationId, opt => opt.MapFrom(src => src.OperationId))
                .ForMember(dest => dest.Path, opt => opt.MapFrom(src => src.Path));
        }
    }
}