using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ModuleApiAppSettingSmalModel
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public bool IsEncrypted { get; set; }
        public static ModuleApiAppSettingSmalModel Set(ModuleApiAppSetting model)
        {
            return new ModuleApiAppSettingSmalModel
            {
                Key = model.AppSetting.Key,
                Value = model.AppSetting.Value,
                IsEncrypted = model.AppSetting.IsEncrypted
            };
        }
    }
}

