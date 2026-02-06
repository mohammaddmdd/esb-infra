using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ClientInfoAccesses.Commands
{
    public class UpdateClientInfoAccessCommand
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن مقدار اجباری است")]
        [StringLength(100, ErrorMessage = "حداکثر طول")]
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "وارد کردن مقدار اجباری است")]
        [StringLength(50, ErrorMessage = "حداکثر طول")]
        [Display(Name = "IP")]
        public string Ip { get; set; }
        [Required(ErrorMessage = "وارد کردن مقدار اجباری است")]
        [StringLength(15, ErrorMessage = "حداکثر طول")]
        [Display(Name = "نوع درگاه")]
        public string GateType { get; set; }
        [Required(ErrorMessage = "وارد کردن مقدار اجباری است")]
        [StringLength(4000, ErrorMessage = "حداکثر طول")]
        [Display(Name = "دسترسی")]
        public string Access { get; set; }
    }

    public class UpdateClientInfoAccessV2Command
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن مقدار اجباری است")]
        [StringLength(100, ErrorMessage = "حداکثر طول")]
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }


        [Required(ErrorMessage = "وارد کردن مقدار اجباری است")]
        [StringLength(50, ErrorMessage = "حداکثر طول")]
        [Display(Name = "IP")]
        public string Ip { get; set; }


        [Required(ErrorMessage = "وارد کردن مقدار اجباری است")]
        [StringLength(15, ErrorMessage = "حداکثر طول")]
        [Display(Name = "نوع درگاه")]
        public string GateType { get; set; }


        [Required(ErrorMessage = "وارد کردن مقدار اجباری است")]
        [Display(Name = "دسترسی")]
        public string Access { get; set; }
    }
}