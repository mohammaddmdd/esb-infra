using System;
using System.Collections.Generic;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.InfraAppSettings.Command
{
    public class InfraAppSettingsRequest
    {
        public List<string> AppNames { get; set; }
        public string Version { get; set; }
        public string Environment { get; set; }
    }

    public class InfraAppSettingsSingleRequest
    {
        public string AppName { get; set; }
        public string Node { get; set; }
    }

    public class InfraAppSettingsResponse
    {
        public string AppName { get; set; }
        public Dictionary<string, object> KeyValues { get; set; }
    }

    public class InfraAppSettingsComapre
    {
        public string AppName { get; set; }
        public string Version { get; set; }
        public string Environment { get; set; }
    }

    public class InfraAppSettingsUpdateComapre
    {
        public Guid InfraAppSettingId { get; set; }
        public string Environment { get; set; }
        public string NodeKey { get; set; }
        public string Value { get; set; }
    }
}
