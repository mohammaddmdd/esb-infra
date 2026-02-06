using ServiceBus.ApiGateway.Core.Business.Enums;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command
{
    public class CreateModuleCommand 
    {
        [Required(ErrorMessage = "نام اجباری است")]
        [StringLength(100, ErrorMessage = "MaxLength")]
        [Display(Name = "Name")]
        public string Name { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(200, ErrorMessage = "MaxLength")]
        [Display(Name = "ModuleSection")]
        public string ModuleSection { get; set; }
        [EnumDataType(typeof(ModuleType), ErrorMessage = "ModuleTypeIsNotValid")]
        public ModuleType ModuleType { get; set; }
        public bool IsEnabled { get; set; }
        //[EnumDataType(typeof(AuthenticationSchema), ErrorMessage = "AuthenticationSchemaIsNotValid")]
        [Required(ErrorMessage = "ValueIsRequied")]
        public string AuthenticationSchema { get; set; }
        //[RequireSoapTargetNamespace(ErrorMessage = "ValueIsRequied")]
        [StringLength(50, ErrorMessage = "MaxLength")]
        [Display(Name = "SoapTargetNamespace")]
        public string SoapTargetNamespace { get; set; }
        public ESBConnectionType ESBConnectionType { get; set; }

		public bool BufferBigSizeReq { get; set; }
	}
}