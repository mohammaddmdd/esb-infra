using System;


namespace ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Models
{
    public class ModuleApiAppSettingDTO
    {
        public Guid AppSettingId { get; set; }
        public int ModuleApiId { get; set; }

        public AppSettingDTO AppSetting { get; set; }

    }
}