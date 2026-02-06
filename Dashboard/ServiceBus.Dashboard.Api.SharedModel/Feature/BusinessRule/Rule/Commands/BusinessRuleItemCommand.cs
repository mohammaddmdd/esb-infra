using System;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Commands
{
    public class BusinessRuleItemCommand
    {
        public Guid Guid { get; set; }
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "شناسه الزامیست")]
        public Guid BusinessRuleId { get; set; }
        public Guid? BrtPropId { get; set; }
        public Guid? BrtPropOperatorId { get; set; }
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "انتخاب محل ورودی الزامیست")]
        public InputPlace InputPlace { get; set; }
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "انتخاب ورودی الزامیست")]
        public string InputSelectorString { get; set; }
        public string GeneralError { get; set; }
        public string SpecificError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public string ErrorContentType { get; set; }
        public string ExpectedValue { get; set; }
        public string DeletePath { get; set; }
        public bool IsMandetory { get; set; }
        public bool IsActive { get; set; }
    }
}
