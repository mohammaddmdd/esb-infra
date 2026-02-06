using ServiceBus.ApiGateway.Core.Business.Enums;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Command
{
    public class CreateAppSettingCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(100, ErrorMessage = "MaxLength")]
        [Display(Name = "Key")]
        public string Key { get; set; }

        //[Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "Value")]
        public string Value { get; set; }

        [StringLength(500, ErrorMessage = "MaxLength")]
        [Display(Name = "Group")]
        public string Group { get; set; }

        [StringLength(500, ErrorMessage = "MaxLength")]
        [Display(Name = "Description")]
        public string Description { get; set; }
        public bool IsEncrypted { get; set; }
        public ConfigType ConfigType { get; set; }
    }
}