using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ModuleApiAppSetting 
    {
        public ModuleApiAppSetting()
        {
        }
        public Guid AppSettingId { get; set; }
        public int ModuleApiId { get; set; }

        public AppSetting AppSetting { get; set; }
        public ModuleApi ModuleApi { get; set; }
    }
}