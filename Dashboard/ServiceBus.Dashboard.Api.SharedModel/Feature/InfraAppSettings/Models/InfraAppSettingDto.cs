using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.InfraAppSettings.Models
{
    public class InfraAppSettingDto : InfraAppSettingCreateDto
	{
		public Guid Id { get; set; }
        public DateTime? InsertDate { get; set; }

        public static InfraAppSettingDto Set(InfraAppSettingDto model)
		{
			if (model == null) return null;

			return new InfraAppSettingDto
			{
				Description = model.Description,
				Id = model.Id,
				Path = model.Path,
				Default_Value = model.Default_Value,
				IsEncrypted = model.IsEncrypted,
				App_Name = model.App_Name
			};
		}
	}

	public class InfraAppSettingCreateDto
	{
		[Required(ErrorMessage = "مسیر الزامی است")]
		public string Path { get; set; }
		public string Description { get; set; }
        public bool IsInputVersion { get; set; }
        public bool IsEncrypted { get; set; }
        public string Default_Value { get; set; }
		[Required(ErrorMessage = "نام برنامه الزامی است")]
		public string App_Name { get; set; }
        public string Using_Version { get; set; }
        public bool EnableDefault_Value { get; set; }
    }
}
