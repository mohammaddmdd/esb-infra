using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command
{
    public class WsdlUrlCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "WsdlUrl")]
        public string Url { get; set; }
    }
}
