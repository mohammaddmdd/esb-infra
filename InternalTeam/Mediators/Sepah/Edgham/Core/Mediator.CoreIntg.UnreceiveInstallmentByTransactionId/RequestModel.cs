using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.CoreIntg.UnreceiveInstallmentByTransactionId
{
    public class RequestModel
    {
        [Description("شماره قرارداد/ شماره تسهیلات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string FileNumber { get; set; }

        [Description("شناسه تراکنش")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string TransactionId { get; set; }
    }
}
