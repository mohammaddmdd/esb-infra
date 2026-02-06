using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Models
{
    public class ModuleApiPropDto: ModuleApiPropCreateDto
    {
        public Guid Id { get; set; }

        public static ModuleApiPropDto Set(ModuleApiProp model)
        {
            if (model == null) return null;

            return new ModuleApiPropDto
            {
                Description = model.Description,
                Id = model.Id,
                Name = model.Name,
                DefaultValue = model.DefaultValue,
            };
        }
    }

    public class ModuleApiPropCreateDto
    {
        [Required(ErrorMessage ="نام متغیر الزامی است")]
        public string Name { get; set; }
        public string Description { get; set; }
        public string DefaultValue { get; set; }

        public void Validate()
        {
            if(string.IsNullOrEmpty(Name))
                throw new EntityNotFoundException("مقادیر به صورت صحیح وارد نشده است", typeof(ModuleApiProp), Name);
        }
    }
}
