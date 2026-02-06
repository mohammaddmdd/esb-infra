using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Command
{
    public class CreateModuleApiStepClientCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        public Guid ModuleApiStepId { get; set; }

        [Required(ErrorMessage = "انتخاب کلاینت اجباری است")]
        [Range(1, int.MaxValue)]
        public int ClientId { get; set; }

    }
}