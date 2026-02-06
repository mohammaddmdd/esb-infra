using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record ModuleApiAppSettingModel
    {
        public string Key { get; set; }
        public string Value { get; set; }        
        public bool IsEncrypted { get; set; }

        public static ModuleApiAppSettingModel Set(AppSetting model)
        {
            if(model == null) return null;

            return new ModuleApiAppSettingModel
            {
                Key = model.Key,
                Value = model.Value,                
                IsEncrypted = model.IsEncrypted
            };
        }
    }
}
