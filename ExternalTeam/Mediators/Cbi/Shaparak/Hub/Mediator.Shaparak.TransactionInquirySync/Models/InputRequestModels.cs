using System.ComponentModel;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Shaparak.TransactionInquirySync.Models
{
    public class InputRequest
    {
        [Description("شناسه تراکنش")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }
    }

    public class PayOrderRequest
    {
        public long Amount { get; set; }
    }
}
