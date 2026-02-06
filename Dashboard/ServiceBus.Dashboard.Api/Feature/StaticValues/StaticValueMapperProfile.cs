using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Models;

namespace ServiceBus.Dashboard.Api.Feature.AppSettings
{
    public class StaticValuesMapperProfile : Profile
    {
        public StaticValuesMapperProfile()
        {
            CreateMap<StaticValue, StaticValueDTO>()
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
                .ForMember(dest => dest.ModuleId, opt => opt.MapFrom(src => src.ModuleId))
                .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
                .ForMember(dest => dest.SubscriptionId, opt => opt.MapFrom(src => src.SubscriptionId));

            CreateMap<CreateStaticValueCommand, StaticValue>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Trim(' ')))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value.Trim(' ')))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
                .ForMember(dest => dest.ModuleId, opt => opt.MapFrom(src => src.ModuleId))
                .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
                .ForMember(dest => dest.SubscriptionId, opt => opt.MapFrom(src => src.SubscriptionId));

        }

    }
}