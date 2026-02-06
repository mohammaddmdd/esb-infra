using AutoMapper;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.InfraAppSettings.Models;

namespace ServiceBus.Dashboard.Api.Feature.InfraAppsettings
{
	public class InfraAppSettingsMapperProfile : Profile
    {
		public InfraAppSettingsMapperProfile()
		{
            CreateMap<InfraAppSetting, InfraAppSettingDto>()
              .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
              .ForMember(dest => dest.Path, opt => opt.MapFrom(src => src.Path))
              .ForMember(dest => dest.Default_Value, opt => opt.MapFrom(src => src.Default_Value))
              .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
              .ForMember(dest => dest.IsEncrypted, opt => opt.MapFrom(src => src.IsEncrypted))
              .ForMember(dest => dest.App_Name, opt => opt.MapFrom(src => src.App_Name))
              .ForMember(dest => dest.InsertDate, opt => opt.MapFrom(src => src.InsertDate))
              .ForMember(dest => dest.Using_Version, opt => opt.MapFrom(src => src.Using_Version.ToFileVersion()));

            CreateMap<InfraAppSettingCreateDto, InfraAppSetting>()
              .ForMember(dest => dest.Path, opt => opt.MapFrom(src => src.Path))
              .ForMember(dest => dest.Default_Value, opt => opt.MapFrom(src => src.Default_Value))
              .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
              .ForMember(dest => dest.IsEncrypted, opt => opt.MapFrom(src => src.IsEncrypted))
              .ForMember(dest => dest.App_Name, opt => opt.MapFrom(src => src.App_Name))
              .ForMember(dest => dest.Using_Version, opt => opt.MapFrom(src => long.Parse(src.Using_Version)));

            CreateMap<InfraAppSettingValueDto, InfraAppSettingValue>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Bank_Name, opt => opt.MapFrom(src => src.Bank_Name))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
                .ForMember(dest => dest.Node_Key, opt => opt.MapFrom(src => src.Node_Key))
                //.ForMember(dest => dest.UsingVersion, opt => opt.MapFrom(src => int.Parse(src.UsingVersion)))
                .ForPath(dest => dest.InfraAppSetting.App_Name, opt => opt.MapFrom(src => src.App_Name))
                .ForPath(dest => dest.InfraAppSetting.Path, opt => opt.MapFrom(src => src.Path))
                .ForPath(dest => dest.InfraAppSetting.IsEncrypted, opt => opt.MapFrom(src => src.IsEncrypted))
                .ForPath(dest => dest.IsEnabled, opt => opt.MapFrom(src => src.IsEnabled));

            CreateMap<InfraAppSettingValue, InfraAppSettingValueDto>()
                 .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                 .ForMember(dest => dest.Bank_Name, opt => opt.MapFrom(src => src.Bank_Name))
                 .ForMember(dest => dest.IsEnabled, opt => opt.MapFrom(src => src.IsEnabled))
                 .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
                 .ForMember(dest => dest.Node_Key, opt => opt.MapFrom(src => src.Node_Key))
                 //.ForMember(dest => dest.UsingVersion, opt => opt.MapFrom(src => src.UsingVersion.ToFileVersion()))
                 .ForMember(dest => dest.Path, opt => opt.MapFrom(src => src.InfraAppSetting.Path))
                 .ForMember(dest => dest.App_Name, opt => opt.MapFrom(src => src.InfraAppSetting.App_Name))
                 .ForMember(dest => dest.IsEncrypted, opt => opt.MapFrom(src => src.InfraAppSetting.IsEncrypted));

            CreateMap<InfraAppSettingValueUserModel, InfraAppSettingValueUserDto>()
                .ForMember(dest => dest.InfraAppSettingValueId, opt => opt.MapFrom(src => src.InfraAppSettingValueId))
                .ForMember(dest => dest.Bank_Name, opt => opt.MapFrom(src => src.Bank_Name))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value))
                .ForMember(dest => dest.Node_Key, opt => opt.MapFrom(src => src.Node_Key))
                .ForMember(dest => dest.Version, opt => opt.MapFrom(src => src.Version.ToFileVersion()))
                .ForMember(dest => dest.Path, opt => opt.MapFrom(src => src.Path))
                .ForMember(dest => dest.App_Name, opt => opt.MapFrom(src => src.App_Name))
                .ForMember(dest => dest.InsertDate, opt => opt.MapFrom(src => src.InsertDate))
                .ForMember(dest => dest.IsEncrypted, opt => opt.MapFrom(src => src.IsEncrypted))
                .ForMember(dest => dest.IsEnabled, opt => opt.MapFrom(src => src.IsEnabled));
        }
	}
}