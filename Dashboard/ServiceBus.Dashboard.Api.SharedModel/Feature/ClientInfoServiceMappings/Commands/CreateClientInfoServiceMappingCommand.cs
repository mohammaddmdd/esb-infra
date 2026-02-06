using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ClientInfoServiceMappings.Commands
{
    public class CreateClientInfoServiceMappingCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(50, ErrorMessage = "MaxLength")]
        [Display(Name = "EsbApiId")]
        public string EsbApiId { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(50, ErrorMessage = "MaxLength")]
        [Display(Name = "ClientInfoServiceId")]
        public string ClientInfoServiceId { get; set; }
    }
}