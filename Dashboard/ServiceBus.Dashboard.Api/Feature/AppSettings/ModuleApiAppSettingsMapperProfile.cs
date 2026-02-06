using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Models;

namespace ServiceBus.Dashboard.Api.Feature.AppSettings
{
    public class ModuleApiAppSettingsMapperProfile : Profile
    {
        public ModuleApiAppSettingsMapperProfile()
        {
            CreateMap<ModuleApiAppSetting, ModuleApiAppSettingDTO>()
                .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
                .ForMember(dest => dest.AppSettingId, opt => opt.MapFrom(src => src.AppSettingId))
                .ForMember(dest => dest.AppSetting, opt => opt.MapFrom(src => src.AppSetting));



            CreateMap<CreateModuleApiAppSettingCommand, ModuleApiAppSetting>()
                .ForMember(dest => dest.AppSettingId, opt => opt.MapFrom(src => src.AppSettingId))
                .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId));
        }

    }
}