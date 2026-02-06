using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Commands
{
    public class BusinessRuleCommand
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "عنوان قانون الزامیست")]
        [MaxLength(200,ErrorMessage = "طول رشته عنوان بیش از حد مجاز است")]
        public string Title { get; set; }
        [Required(ErrorMessage = "انتخاب قالب الزامیست")]
        public Guid BrtId { get; set; }
        [Required(ErrorMessage = "انتخاب فعال و غیر فعال بودن قانون الزامیست")]
        public bool IsActive { get; set; }
        public string GeneralError { get; set; }
        public int ErrorStatusCode { get; set; }
        public string ErrorContentType { get; set; }
    }
}
