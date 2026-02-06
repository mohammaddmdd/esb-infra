using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command
{
    public class SwaggrUrlCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "SwaggerUrl")]
        public string Url { get; set; }
    }
}
