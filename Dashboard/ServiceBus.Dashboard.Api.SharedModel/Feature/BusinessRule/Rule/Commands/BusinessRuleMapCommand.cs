using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Commands
{
    public class BusinessRuleMapCommand
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "عنوان قانون الزامیست")]
        [MaxLength(50, ErrorMessage = "طول رشته عنوان بیش از حد مجاز است")]
        public string Title { get; set; }
        public int? ApiId { get; set; }
        public int? SubApiId { get; set; }
        [Required(ErrorMessage = "انتخاب قالب الزامیست")]
        public Guid BrtId { get; set; }
        [Required(ErrorMessage = "انتخاب فعال و غیر فعال بودن قانون الزامیست")]
        public bool IsActive { get; set; }
        public string GeneralError { get; set; }
        public int ErrorStatusCode { get; set; }
        public string SpecialError { get; set; }
        public Guid BrId { get; set; }
        public bool IsOriginal { get; set; }
        public bool WebServiceAccess { get; set; }
        public bool IsBadInsertRequest()
        {
            return (ApiId == null || ApiId == 0) && (SubApiId == null || SubApiId == 0);
        }

        public bool IsBadUpdateRequest()
        {
            return (ApiId == null && SubApiId == null) || Id == Guid.Empty;
        }
    }
}
