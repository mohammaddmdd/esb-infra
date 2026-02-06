using System.ComponentModel.DataAnnotations;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.EndPoints.Command
{
    public class CreateEndpointCommand
    {
        [Required(ErrorMessage = "نام اجباری است")]
        [StringLength(500, ErrorMessage = "حداکثر طول")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "آدرس اجباری است")]
        [StringLength(1000, ErrorMessage = "حداکثر طول")]
        [Display(Name = "Address")]
        public string Address { get; set; }

        [Display(Name = "CommunicationType")]
        public CommunicationType CommunicationType { get; set; }

        [StringLength(500, ErrorMessage = "حداکثر طول")]
        [Display(Name = "ThumbPrint")]
        public string ThumbPrint { get; set; }

        public bool IncludeCertificate { get; set; }
        public string CertificatePassword { get; set;}
        public string QueueUsername { get; set; }
        public string QueuePassword { get; set; }
    }
}