using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Auth.Commands
{
    public class DecodeCommand
    {
        [Required(ErrorMessage = "EncodedPasswordIsRequired")]
        [Display(Name = "EncodedPassword")]
        public string EncodedPassword { get; set; }


        [Required(ErrorMessage = "KeyIsRequied")]
        [Display(Name = "Key")]
        public string Key { get; set; }
    }
}
