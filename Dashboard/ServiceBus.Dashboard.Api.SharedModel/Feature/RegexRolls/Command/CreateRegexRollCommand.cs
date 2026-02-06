using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Api.SharedModel.CustomValidations;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.RegexRolls.Command
{
    public class CreateRegexRollCommand
    {
        [Required(ErrorMessage = "نام عبارت اجباری است")]
        [StringLength(500, ErrorMessage = "حداکثر طول")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "مقدار عبارت اجباری است")]
        [StringLength(5000, ErrorMessage = "حداکثر طول")]
        [Display(Name = "Pattern")]
        public string Pattern { get; set; }

        [StringLength(4000, ErrorMessage = "حداکثر طول")]
        [Display(Name = "توضیحات")]
        public string Description { get; set; }

    }
}