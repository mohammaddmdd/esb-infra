using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Customers.Commands
{
    public class CreateCustomerCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(100,ErrorMessage = "MaxLength")]
        [Display(Name = "Name")]
        public string Name { get; set; }
        public bool IsEnabled { get; set; }
    }
}