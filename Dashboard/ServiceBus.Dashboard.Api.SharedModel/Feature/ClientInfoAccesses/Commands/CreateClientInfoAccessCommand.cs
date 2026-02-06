using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ClientInfoAccesses.Commands
{
    public class CreateClientInfoAccessCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(100, ErrorMessage = "MaxLength")]
        [Display(Name = "UserName")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(50, ErrorMessage = "MaxLength")]
        [Display(Name = "IP")]
        public string Ip { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(15, ErrorMessage = "MaxLength")]
        [Display(Name = "GateType")]
        public string GateType { get; set; }
        //[Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(4000, ErrorMessage = "MaxLength")]
        [Display(Name = "Access")]
        public string Access { get; set; }

        public DateTime? IpActiveFrom { get; set; }
        public DateTime? IpActiveTo { get; set; }
    }
}