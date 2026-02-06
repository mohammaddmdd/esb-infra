using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class InfarAppSettingsModel
    {
        public JObject InfraAppSettings { get; set; }
    }

    public class InfraAppSettingsBackup
    {
        public string Path { get; set; }
        public object Value { get; set; }
        public long Version { get; set; }
    }

    public class UpdateInfraAppSetting
    {
        public string App_Name { get; set; }
        public string Node_Key { get; set; }
        public Dictionary<string, object> KeyValues { get; set; }
    }


    public class InfraAppSettingsVersion
    {
        public string Path { get; set; }
        public object Value { get; set; }
        public long Version { get; set; }
        public Guid Id { get; set; }

    }

    public class InfraAppSettingValueUserModel
    {
        public string Bank_Name { get; set; }
        public string Value { get; set; }
        public Guid? InfraAppSettingValueId { get; set; }
        public string Node_Key { get; set; }
        public string App_Name { get; set; }
        public string Path { get; set; }
        public DateTime? InsertDate { get; set; }
        public bool IsEncrypted { get; set; }
        public long Version { get; set; }
        public bool IsEnabled { get; set; }

    }

	public class InfraAppSettingForZookeeper
	{
		public string App_Name { get; set; }
		public string Path { get; set; }
		public string Default_Value { get; set; }
		public string Bank_Name { get; set; }
		public string Node_Key { get; set; }
		public string Value { get; set; }
	}

}
