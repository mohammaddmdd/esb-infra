using ServiceBus.ApiGateway.Core.Business.Enums;
using System;


namespace ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Models
{
    public class AppSettingDTO
    {
        public Guid Guid { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string Group { get; set; }
        public string Description { get; set; }
        public bool IsEncrypted { get; set; }
        public ConfigType ConfigType { get; set; }

    }
}