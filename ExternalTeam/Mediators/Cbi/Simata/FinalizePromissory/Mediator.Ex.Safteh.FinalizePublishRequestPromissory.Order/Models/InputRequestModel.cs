using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Order.Models
{
    public class InputRequest
    {
        [Description("شناسه یکتای 30 رقمی پرداخت مالیاتی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestId { get; set; }

        [Description("رشته PDF امضا شده سفته")]
        public string SignedPdf { get; set; }

        [Description("شناسه مرجع پراخت فیش مالیاتی")]
        public long PaymentId { get; set; }

        [Description("شناسه کلاینت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }
        public string TransactionId { get; set; }
    }
}
