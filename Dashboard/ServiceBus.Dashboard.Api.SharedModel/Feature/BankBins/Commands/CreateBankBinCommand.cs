using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BankBins.Commands
{
    public class CreateBankBinCommand
    {
        [Range(100000, 999999, ErrorMessage = "پیشوند بانکی (BIN) میبایست 6 رقم باشد")]
        [Required(ErrorMessage = "پیشوند بانکی (BIN) اجباری است")]
        [Display(Name = "Bin")]
        public int Bin { get; set; }

        [Required(ErrorMessage = "نام فارسی اجباری است")]
        [Display(Name = "FaName")]
        public string FaName { get; set; }

        [Required(ErrorMessage = "نام لاتین اجباری است")]
        [Display(Name = "EnName")]
        public string EnName { get; set; }

    }
}
