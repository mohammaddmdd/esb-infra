using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Clients.Commands
{
    public class ClientAccountCommand
    {
        [Display(Name = "ClientId")]
        [Required(ErrorMessage = "وارد کردن کد کلاینت اجباری است")]
        public int ClientId { get; set; }

        [Display(Name = "AccountNo")]
        [Required(ErrorMessage = "وارد کردن شماره حساب اجباری است")]
        [StringLength(30, ErrorMessage = "MaxLength")]
        public string AccountNo { get; set; }
    }
}
