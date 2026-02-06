using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Command
{
    public class CreateStaticValueCommand
    {
        [Required(ErrorMessage = "وارد کردن نام مقدار ثابت اجباری است")]
        [StringLength(100, ErrorMessage = "حداکثر تعداد کاراکتر 100 میباشد")]
        [MinLength(1, ErrorMessage = "حداقل تعداد کاراکتر 1 میباشد")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Display(Name = "Value")]
        public string Value { get; set; }

        [StringLength(500, ErrorMessage = "حداکثر تعداد کاراکتر 500 میباشد")]
        [Display(Name = "Description")]
        public string Description { get; set; }
        [Display(Name = "ClientId")]
        public int? ClientId { get; set; }
        [Display(Name = "ModuleId")]
        public int? ModuleId { get; set; }
        [Display(Name = "ModuleApiId")]
        public int? ModuleApiId { get; set; }
        [Display(Name = "SubscriptionId")]
        public int? SubscriptionId { get; set; }

    }
}