using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command
{
    public class CreateModuleEndpointCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(200, ErrorMessage = "MaxLength")]
        [Display(Name = "Url")]
        public string Url { get; set; }
        [EnumDataType(typeof(ModuleEndpointSSLPolicy), ErrorMessage = "ModuleEndpointSSLPolicyIsNotValid")]
        public ModuleEndpointSSLPolicy SSLPolicy { get; set; }

    }
}
