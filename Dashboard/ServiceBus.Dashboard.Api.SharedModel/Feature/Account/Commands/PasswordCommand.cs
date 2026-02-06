using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Customers.Commands
{
    public class PasswordCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(100,ErrorMessage = "MaxLength")]
        public string Password { get; set; }

    }
}