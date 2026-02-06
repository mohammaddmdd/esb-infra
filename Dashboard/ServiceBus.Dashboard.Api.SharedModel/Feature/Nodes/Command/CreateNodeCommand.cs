using ServiceBus.ApiGateway.Core.Business.Enums;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Nodes.Command
{
    public class CreateNodeCommand
    {
        [Required(ErrorMessage = "وارد کردن آی پی اجباری است")]
        [StringLength(100, ErrorMessage = "حداقل تعداد کاراکتر 100 میباشد")]
        public string Ip { get; set; }

        [Required(ErrorMessage = "وارد کردن نام سیستم اجباری است")]
        [StringLength(500, ErrorMessage = "حداقل تعداد کاراکتر 500 میباشد")]
        public string MachineName { get; set; }

    }
}