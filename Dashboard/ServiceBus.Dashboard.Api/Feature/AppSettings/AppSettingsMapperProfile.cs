using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Models;

namespace ServiceBus.Dashboard.Api.Feature.AppSettings
{
    public class AppSettingsMapperProfile : Profile
    {
        public AppSettingsMapperProfile()
        {
            CreateMap<AppSetting, AppSettingDTO>()
                .ForMember(dest => dest.Guid, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Key, opt => opt.MapFrom(src => src.Key))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
                .ForMember(dest => dest.Group, opt => opt.MapFrom(src => src.Group))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.ConfigType, opt => opt.MapFrom(src => src.ConfigType))
                .ForMember(dest => dest.IsEncrypted, opt => opt.MapFrom(src => src.IsEncrypted));

            CreateMap<CreateAppSettingCommand, AppSetting>()
                .ForMember(dest => dest.Key, opt => opt.MapFrom(src => src.Key))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value.Trim(' ')))
                .ForMember(dest => dest.Group, opt => opt.MapFrom(src => src.Group))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.ConfigType, opt => opt.MapFrom(src => src.ConfigType))
                .ForMember(dest => dest.IsEncrypted, opt => opt.MapFrom(src => src.IsEncrypted));
        }

    }
}