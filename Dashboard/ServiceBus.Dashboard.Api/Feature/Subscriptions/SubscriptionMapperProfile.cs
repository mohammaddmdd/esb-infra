using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApis.Model;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model;

namespace ServiceBus.Dashboard.Api.Feature.Subscriptions
{
    public class SubscriptionMapperProfile : Profile
    {
        public SubscriptionMapperProfile()
        {
            CreateMap<Subscription, SubscriptionDTO>()
                .ForMember(dest => dest.SubscriptionId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
                .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.Client.Name))
                .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.Client.CustomerId))
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Client.Customer.Name))
                .ForMember(dest => dest.ModuleId, opt => opt.MapFrom(src => src.ModuleId))
                .ForMember(dest => dest.ModuleName, opt => opt.MapFrom(src => src.Module.Name))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

            CreateMap<SubscriptionApi, SubscriptionApiDTO>()
                .ForMember(dest => dest.Port, opt => opt.MapFrom(src => src.Port))
                .ForMember(dest => dest.SubscriptionId, opt => opt.MapFrom(src => src.SubscriptionId))
                .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
                .ForMember(dest => dest.SubscriptionApiId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.IsRequestEncryptionMandatory, opt => opt.MapFrom(src => src.IsRequestEncryptionMandatory))
                .ForMember(dest => dest.IsResponseEncryptionMandatory, opt => opt.MapFrom(src => src.IsResponseEncryptionMandatory))
                .ForMember(dest => dest.IsResponseSignMandatory, opt => opt.MapFrom(src => src.IsResponseSignMandatory))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));


            CreateMap<SubscriptionApiAddDTO, SubscriptionApiAddModel>()
                .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
                .ForMember(dest => dest.IsRequestEncryptionMandatory, opt => opt.MapFrom(src => src.IsRequestEncryptionMandatory))
                .ForMember(dest => dest.IsResponseEncryptionMandatory, opt => opt.MapFrom(src => src.IsResponseEncryptionMandatory))
                .ForMember(dest => dest.IsResponseSignMandatory, opt => opt.MapFrom(src => src.IsResponseSignMandatory))
                .ForMember(dest => dest.Port, opt => opt.MapFrom(src => src.Port));

            CreateMap<SubscriptionApiUpdateDTO, SubscriptionApiUpdateModel>()
                .ForMember(dest => dest.SubscriptionApiId, opt => opt.MapFrom(src => src.SubscriptionApiId))
                .ForMember(dest => dest.IsRequestEncryptionMandatory, opt => opt.MapFrom(src => src.IsRequestEncryptionMandatory))
                .ForMember(dest => dest.IsResponseEncryptionMandatory, opt => opt.MapFrom(src => src.IsResponseEncryptionMandatory))
                .ForMember(dest => dest.IsResponseSignMandatory, opt => opt.MapFrom(src => src.IsResponseSignMandatory))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.Port, opt => opt.MapFrom(src => src.Port));

            CreateMap<SubscriptionEndpoint, SubscriptionEndpointDTO>()
                .ForMember(dest => dest.SubscriptionEndpointId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Order, opt => opt.MapFrom(src => src.Order))
                .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.Weight))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive));

            CreateMap<SubscriptionEndpointAddDTO, SubscriptionEndpointAddModel>()
                .ForMember(dest => dest.ModuleEndpointId, opt => opt.MapFrom(src => src.ModuleEndpointId))
                .ForMember(dest => dest.Order, opt => opt.MapFrom(src => src.Order))
                .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.Weight));

            CreateMap<SubscriptionEndpointUpdateDTO, SubscriptionEndpointUpdateModel>()
                .ForMember(dest => dest.SubscriptionEndpointId, opt => opt.MapFrom(src => src.SubscriptionEndpointId))
                .ForMember(dest => dest.Order, opt => opt.MapFrom(src => src.Order))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.Weight));

            CreateMap<SubscriptionIpLimitation, SubscriptionIpLimitationDTO>()
                .ForMember(dest => dest.SubscriptionIpLimitationId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.FromIpAddress, opt => opt.MapFrom(src => src.FromIpAddress))
                .ForMember(dest => dest.ToIpAddress, opt => opt.MapFrom(src => src.ToIpAddress));

            CreateMap<SubscriptionIpLimitationAddDTO, SubscriptionIpLimitationAddModel>()
                .ForMember(dest => dest.FromIpAddress, opt => opt.MapFrom(src => src.FromIpAddress))
                .ForMember(dest => dest.ToIpAddress, opt => opt.MapFrom(src => src.ToIpAddress));

            CreateMap<SubscriptionIpLimitationUpdateDTO, SubscriptionIpLimitationUpdateModel>()
                .ForMember(dest => dest.SubscriptionIpLimitationId, opt => opt.MapFrom(src => src.SubscriptionIpLimitationId))
                .ForMember(dest => dest.FromIpAddress, opt => opt.MapFrom(src => src.FromIpAddress))
                .ForMember(dest => dest.ToIpAddress, opt => opt.MapFrom(src => src.ToIpAddress));

            CreateMap<SubscriptionApiMasterInfoModel, SubscriptionApiMasterInfoDTO>()
                .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
                .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.ClientName))
                .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.CustomerId))
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.CustomerName))
                .ForMember(dest => dest.ModuleId, opt => opt.MapFrom(src => src.ModuleId))
                .ForMember(dest => dest.ModuleName, opt => opt.MapFrom(src => src.ModuleName))
                .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
                .ForMember(dest => dest.ModuleApiName, opt => opt.MapFrom(src => src.ModuleApiName))
                .ForMember(dest => dest.ModuleApiPath, opt => opt.MapFrom(src => src.ModuleApiPath));
        }
    }
}