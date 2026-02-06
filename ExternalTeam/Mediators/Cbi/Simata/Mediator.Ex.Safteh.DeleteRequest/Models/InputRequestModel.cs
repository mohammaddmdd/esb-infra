using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Safteh.DeleteRequest.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [Description("نوع عملیات حذف درخواست")]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OperationType { get; set; }

        [Description("شناسه درخواست متناسب با نوع عملیات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [Description("رشته پی دی اف امضا شده سفته توسط بانک عامل")]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SignedPdf { get; set; }       
    }
}
