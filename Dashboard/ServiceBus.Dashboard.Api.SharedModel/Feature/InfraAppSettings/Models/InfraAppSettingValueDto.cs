using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.InfraAppSettings.Models
{
    public class InfraAppSettingValueDto : InfraAppSettingValueCreateDto
	{
		public Guid Id { get; set; }
        public string App_Name { get; set; }
        public string Path { get; set; }
        public DateTime InsertDate { get; set; }
        public bool IsEncrypted { get; set; }

        public static InfraAppSettingValueDto Set(InfraAppSettingValueDto model)
		{
			if (model == null) return null;

			return new InfraAppSettingValueDto
			{
				Bank_Name = model.Bank_Name,
				Id = model.Id,
				Value = model.Value,
				App_Name = model.App_Name,
				Path = model.Path,
				Node_Key = model.Node_Key,
				IsEncrypted = model.IsEncrypted,
                IsEnabled = model.IsEnabled
            };
		}
	}

	public class InfraAppSettingValueCreateDto
	{
		[Required(ErrorMessage = "نام بانک الزامی است")]
		public string Bank_Name { get; set; }
        public string Value { get; set; }
		public Guid? InfraAppSettingId { get; set; }
        public string Node_Key { get; set; }
        public bool EnableValue { get; set; }
        public bool IsEnabled { get; set; }
    }

    public class InfraAppSettingsDto
	{
        public List<InfraAppSettingValueDto> InfraAppSettingValues { get; set; }
        public InfraAppSettingDto InfraAppSetting { get; set; }
    }


    public class InfraAppSettingValueUserDto
    {
        public string Bank_Name { get; set; }
        public string Value { get; set; }
        public Guid InfraAppSettingValueId { get; set; }
        public string Node_Key { get; set; }
        public string App_Name { get; set; }
        public string Path { get; set; }
        public DateTime InsertDate { get; set; }
        public bool IsEncrypted { get; set; }
        public string Version { get; set; }
        public bool IsEnabled { get; set; }

    }

    public class InfraAppSettingNodeDto
    {
        public string Node_Key { get; set; }
    }
}
