using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Reverse.IssueDocByTrxCode
{
    class RequestModel
    {
        [Description("شماره تراکنش")]
        [JsonProperty(Required = Required.Always,PropertyName = "transactionNumber")]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionNumber { get; set; }
    }
}
