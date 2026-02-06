using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Safteh.FinalizePublishRequest.Init.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SignedPdf { get; set; }

        [Description("شناسه کلاینت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }

        [Description("شناسه مرجع پراخت فیش مالیاتی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:11)=>1194")]
        public long PaymentId { get; set; }

        [Description("شناسه یکتای 30 رقمی پرداخت مالیاتی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestId { get; set; }

        [Description("شناسه مرجع پراخت فیش مالیاتی")]
        public string DataToBeDisplayed { get; set; }
    }
}
