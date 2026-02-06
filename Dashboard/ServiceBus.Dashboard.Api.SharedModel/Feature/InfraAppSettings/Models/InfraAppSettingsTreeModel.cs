using System;
using System.Collections.Generic;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.InfraAppSettings.Models
{
    public class InfraAppSettingsModel
    {
        public string App_Name { get; set; }
        public List<InfraAppSettingsTreeModel> InfraAppSettingsTreeModels { get; set; } = new List<InfraAppSettingsTreeModel>();
    }

    public class InfraAppSettingsTreeModel
    {
        public Guid? Id { get; set; }
        public string Path { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string Using_Version { get; set; }
        public List<InfraAppSettingsTreeModel>? Childs { get; set; } = new();
    }
}
