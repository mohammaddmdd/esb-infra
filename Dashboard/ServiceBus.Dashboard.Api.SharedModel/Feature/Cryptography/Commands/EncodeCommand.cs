using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Auth.Commands
{
    public class EncodeCommand
    {
        [Required(ErrorMessage = "PlainPasswordIsRequired")]
        [Display(Name = "PlainPassword")]
        public string PlainPassword { get; set; }


        [Required(ErrorMessage = "KeyIsRequied")]
        [Display(Name = "Key")]
        public string Key { get; set; }
    }
}
