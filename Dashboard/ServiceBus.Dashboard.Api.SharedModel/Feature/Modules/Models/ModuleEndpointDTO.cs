using ServiceBus.ApiGateway.Core.Business.Enums;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models
{

    public class ModuleEndpointDTO
    {
        public int Id { get; set; }
        [Required]
        public string Url { get; set; }
        [Required]
        public ModuleEndpointSSLPolicy SSLPolicy { get; set; }
        public bool HasCertificate { get; set; } = false;
    }
}