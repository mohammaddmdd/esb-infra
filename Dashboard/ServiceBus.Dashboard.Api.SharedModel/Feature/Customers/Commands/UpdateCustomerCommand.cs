using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Customers.Commands
{
    public class UpdateCustomerCommand
    {
        public int CustomerId { get; set; }
        [Display(Name ="Name")]
        [Required(ErrorMessage = "وارد کردن نام اجباری است")]
        [StringLength(100, ErrorMessage = "MaxLength")]
        public string Name { get; set; }
        public bool IsEnabled { get; set; }
    }
}