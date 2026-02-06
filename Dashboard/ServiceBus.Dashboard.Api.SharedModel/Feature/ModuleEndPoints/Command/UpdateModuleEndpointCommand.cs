using ServiceBus.ApiGateway.Core.Business.Enums;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleEndPoints.Command
{
    public class UpdateModuleEndpointCommand 
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(200, ErrorMessage = "MaxLength")]
        [Display(Name = "Url")]
        public string Url { get; set; }

        [EnumDataType(typeof(ModuleEndpointSSLPolicy), ErrorMessage = "ModuleEndpointSSLPolicyIsNotValid")]
        public ModuleEndpointSSLPolicy SSLPolicy { get; set; }
        public bool IsCertificateDeleted { get; set; } = false;
    }
}