using Mediator.Dgt.PodNotinou.IssueImmediateInvoice.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.PodNotinou.IssueImmediateInvoice.Models
{
    internal class InputRequest
    {
        /// <summary>
        ///شناسه مشتری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        /// <summary>
        ///نوع شناسه مشتری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// انتخاب از بین تنظیمات فاکتور ایجاد شده در سامانه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long InvoiceSettingId { get; set; }

        /// <summary>
        /// بدنه فاکتور	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public InputInvoiceRequest InvoiceRequest { get; set; }
    }
}