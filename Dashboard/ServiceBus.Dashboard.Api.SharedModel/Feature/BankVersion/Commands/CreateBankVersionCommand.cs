using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BankVersion.Commands
{
    public class CreateBankVersionCommand
    {
        [Required(ErrorMessage = "ورژن اجباری است")]
        [Display(Name = "Using_Version")]
        public string Using_Version { get; set; }

        [Required(ErrorMessage = "نام بانک اجباری است")]
        [Display(Name = "Bank_Name")]
        public string Bank_Name { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

    }
}
