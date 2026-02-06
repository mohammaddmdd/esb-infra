using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Models;

namespace ServiceBus.Dashboard.UI.Shared.Partials.Features.Module.Api.Setting
{
    public class ApiAppSettingUIDTO
    {
        public Guid AppSettingId { get; set; }
        public int ModuleApiId { get; set; }

        public Guid AS_Guid { get; set; }
        public string AS_Key { get; set; }
        public string AS_Value { get; set; }
        public string AS_Group { get; set; }
        public string AS_Description { get; set; }
        public bool AS_IsEncrypted { get; set; }
        public ConfigType AS_ConfigType { get; set; }

        public static List<ApiAppSettingUIDTO> Build(List<ModuleApiAppSettingDTO> dtos)
        {
            return dtos.Select(m => new ApiAppSettingUIDTO
            {
                AppSettingId = m.AppSettingId,
                ModuleApiId = m.ModuleApiId,
                AS_ConfigType = m.AppSetting.ConfigType,
                AS_Description = m.AppSetting.Description,
                AS_Group = m.AppSetting.Group,
                AS_Guid = m.AppSetting.Guid,
                AS_IsEncrypted = m.AppSetting.IsEncrypted,
                AS_Key = m.AppSetting.Key,
                AS_Value = m.AppSetting.Value
            }).ToList();
        }
    }
}

    
