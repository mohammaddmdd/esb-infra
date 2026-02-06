using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class AppSetting 
    {
        public AppSetting()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();

            ModuleApiAppSettings = new List<ModuleApiAppSetting>();
        }
        public Guid Id { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public string Group { get; set; }
        public bool IsEncrypted { get; set; }
        public ConfigType ConfigType { get; set; }

        public virtual List<ModuleApiAppSetting> ModuleApiAppSettings { get; set; }
    }
}
