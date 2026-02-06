using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Commands
{
    public class WsBusinessRuleMapCommand 

    {
        public string ModuleName { get; set; }
        public string ApiName { get; set; }

        [Required(ErrorMessage = "عنوان قانون الزامیست")]
        [MaxLength(50, ErrorMessage = "طول رشته عنوان بیش از حد مجاز است")]
        public string Title { get; set; }
        [Required(ErrorMessage = "انتخاب قالب الزامیست")]
        public Guid TemplateId { get; set; }
        [Required(ErrorMessage = "انتخاب فعال و غیر فعال بودن قانون الزامیست")]
        public bool IsActive { get; set; }
        public string GeneralError { get; set; }
        public int ErrorStatusCode { get; set; }
        public string SpecialError { get; set; }
    }
}
