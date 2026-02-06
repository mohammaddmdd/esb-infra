using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ClientInfoServiceMappings.Commands
{
    public class UpdateClientInfoServiceMappingCommand
    {
        public int Id { get; set; }
        [Display(Name = "EsbApiId")]
        [Required(ErrorMessage = "وارد کردن کد سرویس اجباری است")]
        [StringLength(50, ErrorMessage = "MaxLength")]
        public string EsbApiId { get; set; }
        [Display(Name = "ClientInfoServiceId")]
        [Required(ErrorMessage = "وارد کردن کد کلاینت اینفو اجباری است")]
        [StringLength(50, ErrorMessage = "MaxLength")]
        public string ClientInfoServiceId { get; set; }
    }
}